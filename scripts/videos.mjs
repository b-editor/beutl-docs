import { createHash } from 'node:crypto';
import { spawn, spawnSync } from 'node:child_process';
import { copyFile, mkdir, mkdtemp, readFile, writeFile } from 'node:fs/promises';
import path from 'node:path';
import os from 'node:os';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { parseArgs } from 'node:util';
import { prepareAppXaml } from './screenshots.mjs';

const repoRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const projectRoot = path.join(repoRoot, 'tools/screenshots');
const ffmpeg = process.env.BEUTL_DOCS_FFMPEG ?? 'ffmpeg';
// A custom encoder name (ffmpeg-custom) has no ffprobe sibling to derive, so fall back to PATH
// unless BEUTL_DOCS_FFPROBE names the probe binary explicitly.
const ffprobe = process.env.BEUTL_DOCS_FFPROBE
  ?? (ffmpeg.endsWith('ffmpeg.exe') ? ffmpeg.slice(0, -'ffmpeg.exe'.length) + 'ffprobe.exe'
    : ffmpeg.endsWith('ffmpeg') ? ffmpeg.slice(0, -'ffmpeg'.length) + 'ffprobe'
    : 'ffprobe');
const hash = bytes => createHash('sha256').update(bytes).digest('hex');

function safeRelative(value) {
  return typeof value === 'string' && value.length > 0 && !value.includes('\\')
    && !path.posix.isAbsolute(value) && value.split('/').every(part => part && part !== '.' && part !== '..');
}

export function planVideos(manifest, { locale, scenario } = {}) {
  const ids = new Set();
  const paths = new Set();
  if (!manifest.scenarios?.length || !Object.keys(manifest.locales ?? {}).length)
    throw new Error('The video manifest needs locales and scenarios.');
  for (const item of manifest.scenarios) {
    if (!/^[a-z0-9]+(?:-[a-z0-9]+)*$/.test(item.id) || ids.has(item.id))
      throw new Error(`Invalid or duplicate scenario: ${item.id}`);
    if (!safeRelative(item.path) || !item.path.includes('/_images/') || !item.path.endsWith('.mp4') || paths.has(item.path))
      throw new Error(`Invalid or duplicate video path: ${item.path}`);
    ids.add(item.id);
    paths.add(item.path);
  }
  for (const [name, entry] of Object.entries(manifest.locales)) {
    if (!safeRelative(entry.root) || !/^[a-z]{2}(?:-[A-Z]{2})?$/.test(entry.culture)
      || !/^content\/docs\/[a-z]{2}(?:-[A-Z]{2})?$/.test(entry.root))
      throw new Error(`Invalid locale: ${name}`);
  }
  if (locale && !manifest.locales[locale]) throw new Error(`Unknown locale: ${locale}`);
  if (scenario && !ids.has(scenario)) throw new Error(`Unknown scenario: ${scenario}`);
  return Object.entries(manifest.locales).filter(([name]) => !locale || locale === name)
    .flatMap(([name, entry]) => manifest.scenarios.filter(item => !scenario || scenario === item.id)
      .map(item => ({ id: item.id, locale: name, culture: entry.culture, path: `${entry.root}/${item.path}` })));
}

function probeVideo(file, capturePath) {
  const result = spawnSync(ffprobe, ['-v', 'error', '-select_streams', 'v:0', '-show_entries',
    'stream=codec_name,width,height,r_frame_rate,nb_frames', '-show_entries', 'format=duration',
    '-of', 'json', file], { encoding: 'utf8' });
  if (result.status !== 0) throw new Error(`Invalid rendered MP4: ${capturePath}`);
  let media;
  try {
    media = JSON.parse(result.stdout);
  } catch (cause) {
    throw new Error(`Invalid rendered MP4: ${capturePath}`, { cause });
  }
  const stream = media.streams?.[0];
  const frames = Number(stream?.nb_frames);
  const duration = Number(media.format?.duration);
  if (stream?.codec_name !== 'h264' || !(stream.width > 0) || !(stream.height > 0)
    || stream.width % 2 !== 0 || stream.height % 2 !== 0 || stream.r_frame_rate !== '30/1'
    || !Number.isInteger(frames) || frames <= 0 || !(duration > 0))
    throw new Error(`Unexpected rendered MP4: ${capturePath}`);
  return { width: stream.width, height: stream.height, frames, duration };
}

export async function inspectVideos(videos, root) {
  // Validate every encoded video before replacing any checked-in asset.
  return Promise.all(videos.map(async video => {
    const file = path.join(root, video.path);
    const bytes = await readFile(file);
    if (bytes.length < 8 || bytes.toString('ascii', 4, 8) !== 'ftyp')
      throw new Error(`Invalid rendered MP4: ${video.path}`);
    return { ...video, bytes, sha256: hash(bytes), ...probeVideo(file, video.path) };
  }));
}

export async function publishVideos(videos, renderedRoot, destinationRoot, mode) {
  const rendered = await inspectVideos(videos, renderedRoot);
  const changed = [];
  for (const video of rendered) {
    const destination = path.join(destinationRoot, video.path);
    const current = await readFile(destination).catch(error => {
      if (error.code === 'ENOENT') return null;
      throw error;
    });
    if (current && current.equals(video.bytes)) continue;
    changed.push(video.path);
    if (mode === 'update') {
      await mkdir(path.dirname(destination), { recursive: true });
      await copyFile(path.join(renderedRoot, video.path), destination);
    }
  }
  return { rendered, changed };
}

function run(command, args, options = {}) {
  return new Promise((resolve, reject) => {
    const child = spawn(command, args, { cwd: repoRoot, stdio: 'inherit', ...options });
    child.on('error', reject);
    child.on('exit', (code, signal) => code === 0 ? resolve() : reject(new Error(`${command} failed (${signal ?? code}).`)));
  });
}

function git(source, args) {
  const result = spawnSync('git', ['-C', source, ...args], { encoding: 'utf8' });
  if (result.status !== 0) throw new Error('The desktop source must be a Git checkout.');
  return result.stdout.trim();
}

async function main(args) {
  const { values, positionals } = parseArgs({ args, allowPositionals: true, options: {
    'beutl-source': { type: 'string' }, locale: { type: 'string' }, scenario: { type: 'string' },
    output: { type: 'string' }, help: { type: 'boolean' }
  } });
  const [mode] = positionals;
  if (values.help) {
    console.log('node scripts/videos.mjs <list|render|update|check> [--beutl-source ../beutl] [--locale en|ja] [--scenario ID] [--output DIR]');
    return;
  }
  if (positionals.length !== 1 || !['list', 'render', 'update', 'check'].includes(mode))
    throw new Error('Specify list, render, update, or check. Use --help for options.');
  if (values.output && mode !== 'render') throw new Error('--output is only supported with render.');
  const manifest = JSON.parse(await readFile(path.join(repoRoot, 'videos/manifest.json'), 'utf8'));
  const videos = planVideos(manifest, values);
  if (mode === 'list') {
    for (const video of videos) console.log(`${video.locale}/${video.id} -> ${video.path}`);
    return;
  }

  const source = path.resolve(values['beutl-source'] ?? process.env.BEUTL_SOURCE ?? path.join(repoRoot, '../beutl'));
  const sourceCommit = git(source, ['rev-parse', 'HEAD']);
  const sourceDirty = git(source, ['status', '--porcelain']).length > 0;
  const xaml = prepareAppXaml(await readFile(path.join(source, 'src/Beutl/App.axaml'), 'utf8'));
  await mkdir(path.join(projectRoot, '.generated'), { recursive: true });
  await writeFile(path.join(projectRoot, '.generated/ScreenshotApp.axaml'), xaml);

  const cache = path.join(repoRoot, '.cache/videos');
  await mkdir(cache, { recursive: true });
  const runRoot = await mkdtemp(path.join(cache, 'run-'));
  // The workflows share one build. On a computer, each script keeps its own, because both can run at the same time.
  const buildRoot = path.resolve(process.env.DESKTOP_BUILD ?? path.join(cache, 'build'));
  // Set when DESKTOP_BUILD already holds a build of this desktop: only the tool itself is compiled then.
  const built = process.env.DESKTOP_BUILT === 'true' ? ['-p:BuildProjectReferences=false'] : [];
  const env = { ...process.env, DOTNET_CLI_TELEMETRY_OPTOUT: '1',
    DOTNET_CLI_HOME: path.join(cache, 'dotnet-home'), NUGET_HTTP_CACHE_PATH: path.join(cache, 'nuget-http'),
    NUGET_PACKAGES: process.env.NUGET_PACKAGES ?? path.join(os.homedir(), '.nuget/packages'),
    MSBUILDDISABLENODEREUSE: '1' };
  delete env.DISPLAY;
  delete env.WAYLAND_DISPLAY;
  const sdk = spawnSync('dotnet', ['--version'], { cwd: source, env, encoding: 'utf8' });
  if (sdk.status !== 0) throw new Error('Install the .NET SDK required by the desktop global.json.');
  const ffmpegVersion = spawnSync(ffmpeg, ['-version'], { encoding: 'utf8' });
  if (ffmpegVersion.status !== 0) throw new Error('Install FFmpeg (the encoder and ffprobe are required).');
  await run('dotnet', ['build', path.join(projectRoot, 'Beutl.Docs.Screenshots.csproj'),
    '-c', 'Release', '--artifacts-path', buildRoot, `-p:BeutlSource=${source}`, '-p:NuGetAudit=false',
    ...built, '-m:1', '--disable-build-servers', '--nologo', '-v', 'minimal'], { env, cwd: source });
  const renderer = path.join(buildRoot, 'bin/Beutl.Docs.Screenshots/release/Beutl.Docs.Screenshots.dll');
  // A fresh process for each culture prevents static localized strings and singleton settings leaking.
  for (const locale of new Set(videos.map(video => video.locale))) {
    const selected = videos.filter(video => video.locale === locale);
    const request = path.join(runRoot, `${locale}.json`);
    await writeFile(request, JSON.stringify({ culture: selected[0].culture, captures: [],
      videos: selected.map(video => ({ id: video.id, output: path.join(runRoot, video.path) })) }));
    await run('dotnet', [renderer, request], { env, timeout: 1_200_000 });
  }
  const rendered = await inspectVideos(videos, runRoot);
  const profile = { platform: process.platform, architecture: process.arch, dotnetSdk: sdk.stdout.trim(),
    ffmpeg: ffmpegVersion.stdout.split('\n')[0], theme: 'beutl.dark.border', scale: 1, frameRate: 30 };
  const report = {
    desktop: { repository: 'https://github.com/b-editor/beutl', commit: sourceCommit, dirty: sourceDirty },
    profile,
    // Each video carries the profile it was recorded under, so a partial update on another machine
    // does not rewrite the conditions of the videos it did not touch (byte equality depends on them).
    videos: rendered.map(({ bytes, ...video }) => ({ ...video, profile,
      desktopCommit: sourceCommit, desktopDirty: sourceDirty }))
  };
  await writeFile(path.join(runRoot, 'generated.json'), `${JSON.stringify(report, null, 2)}\n`);
  console.log(`Recorded ${videos.length} videos from desktop ${sourceCommit}${sourceDirty ? ' (with local changes)' : ''}.`);
  console.log(`Preview and report: ${runRoot}`);
  if (mode === 'render') {
    if (values.output) {
      const destination = path.resolve(values.output);
      // Artifacts retain current-docs paths so they can be reviewed and copied back as a group.
      await publishVideos(videos, runRoot, destination, 'update');
      await copyFile(path.join(runRoot, 'generated.json'), path.join(destination, 'generated.json'));
      console.log(`Artifact: ${destination}`);
    }
    return;
  }
  const { changed } = await publishVideos(videos, runRoot, repoRoot, mode);
  for (const file of changed) console.log(`${mode === 'update' ? 'Updated' : 'Stale'}: ${file}`);
  console.log(`${changed.length} of ${videos.length} videos ${mode === 'update' ? 'updated' : 'differ'}.`);
  if (mode === 'update') {
    // Merge provenance for partial updates instead of losing records for other scenarios/locales.
    const reportPath = path.join(repoRoot, 'videos/generated.json');
    const previous = JSON.parse(await readFile(reportPath, 'utf8').catch(error => {
      if (error.code === 'ENOENT') return '{"videos":[]}';
      throw error;
    }));
    const updated = new Set(videos.map(video => video.path));
    const provenance = { ...report, videos: [
      // Records written before per-video profiles keep the top-level profile they were generated with.
      ...previous.videos.filter(video => !updated.has(video.path))
        .map(video => ({ ...video, profile: video.profile ?? previous.profile })),
      ...report.videos
    ].sort((left, right) => left.path.localeCompare(right.path)) };
    await writeFile(reportPath, `${JSON.stringify(provenance, null, 2)}\n`);
  }
  if (mode === 'check' && changed.length) process.exitCode = 1;
}

if (process.argv[1] && import.meta.url === pathToFileURL(path.resolve(process.argv[1])).href) {
  main(process.argv.slice(2)).catch(error => {
    console.error(error.message);
    process.exitCode = 1;
  });
}

export type RendererPhase = 'loading' | 'downloading' | 'booting' | 'starting' | 'rendering' | 'ready';

export type RendererStatus = {
  phase: RendererPhase;
  percent?: number;
  ms?: number;
  message?: string;
};

export type PreviewFrame = {
  width: number;
  height: number;
  pixels: Uint8Array;
};

type PendingRequest = {
  resolve: (frame: PreviewFrame) => void;
  reject: (error: Error) => void;
};

type UnkernelFsFile = {
  read(offset: number, length: number): Promise<Uint8Array>;
  getattr(): Promise<{ type: 'file'; mode: number; size: number }>;
};

type UnkernelSubprocess = {
  stdin: WritableStream<Uint8Array | string>;
  stdout: ReadableStream<Uint8Array>;
  stderr: ReadableStream<Uint8Array>;
  close(): Promise<void>;
  kill(signal?: string): void;
};

type UnkernelKernel = {
  spawn(
    file: string,
    args: string[],
    options: { pty: false; user?: string; env?: Record<string, string> },
  ): Promise<UnkernelSubprocess>;
  stop?(): Promise<unknown>;
  mount?(path: string, fs: unknown, options?: Record<string, unknown>): Promise<unknown>;
};

type UnkernelModule = {
  createKernel(options: Record<string, unknown>): Promise<UnkernelKernel>;
  checkSupport(): Promise<{ ok?: boolean; problems?: string[] }> | { ok?: boolean; problems?: string[] };
  MemoryFs?: new (tree?: unknown) => unknown;
};

const ASSET_BASE = '/preview';
const WIDTH = 480;
const HEIGHT = 270;

function decodeBase64Utf8(value: string): string {
  try {
    const binary = atob(value);
    const bytes = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);
    return new TextDecoder().decode(bytes);
  } catch {
    return value;
  }
}

function indexOfNewline(bytes: Uint8Array): number {
  for (let i = 0; i < bytes.length; i++) {
    if (bytes[i] === 10) return i;
  }
  return -1;
}

function concatBytes(a: Uint8Array, b: Uint8Array): Uint8Array {
  if (a.length === 0) return b.slice();
  const out = new Uint8Array(a.length + b.length);
  out.set(a, 0);
  out.set(b, a.length);
  return out;
}

class AppFileSystem {
  private readonly files: Record<string, { bytes: Uint8Array; mode: number }>;

  constructor(files: Record<string, { bytes: Uint8Array; mode: number }>) {
    this.files = files;
  }

  async getattr(path: string) {
    const normalized = path === '' ? '/' : path;
    if (normalized === '/') {
      return { type: 'dir' as const, mode: 0o755, size: 0 };
    }
    const file = this.files[normalized];
    if (!file) {
      const error = new Error(`No such file: ${path}`) as Error & { code?: string };
      error.code = 'ENOENT';
      throw error;
    }
    return { type: 'file' as const, mode: file.mode, size: file.bytes.length };
  }

  async readdir(path: string) {
    if (path !== '/' && path !== '') {
      const error = new Error(`Not a directory: ${path}`) as Error & { code?: string };
      error.code = 'ENOTDIR';
      throw error;
    }
    return Object.keys(this.files).map((fullPath) => ({
      name: fullPath.slice(1),
      type: 'file' as const,
    }));
  }

  async open(path: string, flags: { read: boolean; write: boolean }): Promise<UnkernelFsFile> {
    const file = this.files[path];
    if (!file) {
      const error = new Error(`No such file: ${path}`) as Error & { code?: string };
      error.code = 'ENOENT';
      throw error;
    }
    if (flags.write) {
      const error = new Error('Read-only file system') as Error & { code?: string };
      error.code = 'EROFS';
      throw error;
    }
    return {
      async read(offset: number, length: number) {
        if (offset >= file.bytes.length) return new Uint8Array(0);
        const end = Math.min(file.bytes.length, offset + length);
        return file.bytes.slice(offset, end);
      },
      async getattr() {
        return { type: 'file' as const, mode: file.mode, size: file.bytes.length };
      },
    };
  }
}

class ReadOnlyMemoryDisk {
  readonly size: number;
  readonly readOnly = true;
  readonly flags = 1;
  readonly blockSize = 4096;
  private readonly bytes: Uint8Array;

  constructor(bytes: Uint8Array) {
    this.bytes = bytes;
    // Block devices are addressed in whole 512-byte sectors; a trailing partial sector reads as zeroes.
    this.size = Math.ceil(bytes.length / 512) * 512;
  }

  read(offset: number, views: Uint8Array[]): void {
    let position = offset;
    for (const view of views) {
      const available = Math.max(0, Math.min(view.length, this.size - position));
      if (available > 0) {
        view.set(this.bytes.subarray(position, position + available), 0);
      }
      if (available < view.length) {
        view.fill(0, available);
      }
      position += view.length;
    }
  }

  write(): never {
    throw new Error('The preview disk is read-only.');
  }
}

async function fetchBytes(
  url: string,
  options: { gzip?: boolean; onStart?: (length: number) => void; onBytes?: (count: number) => void } = {},
): Promise<Uint8Array> {
  const response = await fetch(url);
  if (!response.ok) {
    throw new Error(`${url}: HTTP ${response.status}`);
  }
  const declaredLength = Number(response.headers.get('content-length') ?? 0);
  if (Number.isFinite(declaredLength) && declaredLength > 0) {
    options.onStart?.(declaredLength);
  }

  const chunks: Uint8Array[] = [];
  let total = 0;
  if (response.body) {
    const reader = response.body.getReader();
    for (;;) {
      const { done, value } = await reader.read();
      if (done) break;
      if (!value) continue;
      chunks.push(value);
      total += value.length;
      options.onBytes?.(value.length);
    }
  } else {
    const buffer = new Uint8Array(await response.arrayBuffer());
    chunks.push(buffer);
    total = buffer.length;
    options.onBytes?.(total);
  }

  let bytes: Uint8Array;
  if (chunks.length === 1) {
    bytes = chunks[0];
  } else {
    bytes = new Uint8Array(total);
    let offset = 0;
    for (const chunk of chunks) {
      bytes.set(chunk, offset);
      offset += chunk.length;
    }
  }

  if (options.gzip) {
    const stream = new Blob([bytes as BlobPart]).stream().pipeThrough(new DecompressionStream('gzip'));
    bytes = new Uint8Array(await new Response(stream).arrayBuffer());
  }

  return bytes;
}

/**
 * Boots unkernel in the browser, starts the Beutl effect renderer inside the guest and talks to it
 * over the renderer's stdin/stdout protocol.
 */
export class EffectPreviewRenderer {
  private modulePromise: Promise<UnkernelModule> | null = null;
  private kernel: UnkernelKernel | null = null;
  private process: UnkernelSubprocess | null = null;
  private writer: WritableStreamDefaultWriter<Uint8Array | string> | null = null;
  private reader: ReadableStreamDefaultReader<Uint8Array> | null = null;
  private nextId = 0;
  private readonly pending = new Map<number, PendingRequest>();
  private buffer: Uint8Array = new Uint8Array(0);
  private awaitingFrame: { id: number; bytes: number } | null = null;
  private readyResolve: (() => void) | null = null;
  private readyReject: ((error: Error) => void) | null = null;
  private stderrText = '';
  private disposed = false;
  private ready = false;
  private gpu = false;
  private gpuDevice: GPUDevice | null = null;
  private statusListener: ((status: RendererStatus) => void) | null = null;
  private usingWebGpu = false;
  private webgpuHealthy = false;
  private backendGeneration = 0;
  private backendFailed: Error | null = null;
  private image: string | null = null;
  private appliedImage: string | null = null;
  private imageSync: Promise<void> = Promise.resolve();
  private readyWaiters: Array<{ resolve: () => void; reject: (error: Error) => void }> = [];
  private scene = 'default';
  private time = 0;
  private frameRate = 24;
  private exitReason: Error | null = null;

  async start(
    onStatus: (status: RendererStatus) => void,
    options?: { gpu?: boolean; scene?: string; time?: number; frameRate?: number },
  ): Promise<void> {
    this.statusListener = onStatus;
    this.webgpuHealthy = false;
    this.backendFailed = null;
    try {
      await this.boot(onStatus, options, true);
    } catch (error) {
      const failure = error instanceof Error ? error : new Error(String(error));
      this.backendFailed = failure;
      this.rejectReadyWaiters(failure);
      throw error;
    }
  }

  private async boot(
    onStatus: (status: RendererStatus) => void,
    options: { gpu?: boolean; scene?: string; time?: number; frameRate?: number } | undefined,
    allowWebGpu: boolean,
  ): Promise<void> {
    const generation = ++this.backendGeneration;
    this.gpu = options?.gpu === true;
    this.scene = options?.scene ?? 'default';
    this.time = options?.time ?? 0;
    this.frameRate = options?.frameRate ?? 24;
    this.usingWebGpu = false;
    this.ready = false;
    this.readyResolve = null;
    this.readyReject = null;
    this.buffer = new Uint8Array(0);
    this.awaitingFrame = null;
    this.stderrText = '';
    this.exitReason = null;
    onStatus({ phase: 'loading' });
    const module = await this.loadModule();
    const support = await module.checkSupport();
    if (support && support.ok === false) {
      const reason = support.problems?.join(', ') || 'unsupported browser';
      const error = new Error(reason) as Error & { code?: string };
      error.code = 'UNSUPPORTED';
      throw error;
    }

    // GPU effects use unkernel's Vulkan-on-WebGPU renderer (kwvk) when the browser has
    // WebGPU; browsers without it fall back to SwiftShader (CPU Vulkan) in the guest.
    let webgpu: { adapter: GPUAdapter; device: GPUDevice } | null = null;
    if (this.gpu && allowWebGpu) {
      webgpu = await this.requestWebGpu();
      if (this.disposed) {
        webgpu?.device.destroy?.();
        return;
      }
      if (webgpu) this.gpuDevice = webgpu.device;
    }
    const useWebGpu = webgpu !== null;
    this.usingWebGpu = useWebGpu;

    // Download the guest-side renderer and its shared libraries in parallel.
    let loaded = 0;
    let total = 0;

    onStatus({ phase: 'downloading', percent: 0 });
    const reportProgress = () => {
      const percent = total > 0 ? Math.min(99, Math.floor((loaded / total) * 100)) : 0;
      onStatus({ phase: 'downloading', percent });
    };

    const rendererInfoResponse = await fetch(`${ASSET_BASE}/renderer.json`);
    if (!rendererInfoResponse.ok) {
      throw new Error(`${ASSET_BASE}/renderer.json: HTTP ${rendererInfoResponse.status}`);
    }
    const rendererInfo = (await rendererInfoResponse.json()) as {
      size?: number;
      parts?: { name: string; size: number }[];
    };
    if (!Array.isArray(rendererInfo.parts) || rendererInfo.parts.length === 0) {
      throw new Error('The renderer manifest lists no parts.');
    }
    const rendererSize = rendererInfo.parts.reduce((sum, part) => sum + part.size, 0);
    total += rendererSize;
    reportProgress();

    const fetcher = (name: string, gzip = false) =>
      fetchBytes(`${ASSET_BASE}/${name}`, {
        gzip,
        onStart: (length) => {
          total += length;
          reportProgress();
        },
        onBytes: (count) => {
          loaded += count;
          reportProgress();
        },
      });

    const rendererBytesPromise = (async () => {
      const partBytes = await Promise.all(
        rendererInfo.parts!.map((part) =>
          fetchBytes(`${ASSET_BASE}/${part.name}`, {
            onBytes: (count) => {
              loaded += count;
              reportProgress();
            },
          }),
        ),
      );
      const merged = new Uint8Array(rendererSize);
      let offset = 0;
      for (let index = 0; index < partBytes.length; index++) {
        const expected = rendererInfo.parts![index].size;
        if (partBytes[index].length !== expected) {
          throw new Error(`Renderer part ${rendererInfo.parts![index].name} could not be read.`);
        }
        merged.set(partBytes[index], offset);
        offset += partBytes[index].length;
      }
      return merged;
    })();
    const skiaBytesPromise = fetcher('libSkiaSharp.so.gz', true);
    const harfbuzzBytesPromise = fetcher('libHarfBuzzSharp.so.gz', true);
    const rootfsBytesPromise = fetcher('rootfs.erofs');
    const fontBytesPromise = this.scene === 'text'
      ? fetcher('fonts/Roboto-Regular.ttf')
      : Promise.resolve(null);
    const gpuAssetsPromise = this.gpu
      ? (useWebGpu
          ? Promise.all([
              fetcher('libvulkan.so.gz', true),
              fetcher('libshaderc_shared.so.gz', true),
              fetcher('kwvk-naga.wasm.gz', true),
            ])
          : Promise.all([
              fetcher('libvulkan.so.gz', true),
              fetcher('libshaderc_shared.so.gz', true),
              fetcher('libvk_swiftshader.so.gz', true),
              fetcher('vk_swiftshader_icd.json'),
            ]))
      : Promise.resolve(null);

    const [rendererBytes, skiaBytes, harfbuzzBytes, rootfsBytes, fontBytes, gpuAssets] = await Promise.all([
      rendererBytesPromise,
      skiaBytesPromise,
      harfbuzzBytesPromise,
      rootfsBytesPromise,
      fontBytesPromise,
      gpuAssetsPromise,
    ]);
    if (this.disposed) return;

    onStatus({ phase: 'booting' });
    const files: Record<string, { bytes: Uint8Array; mode: number }> = {
      '/renderer': { bytes: rendererBytes, mode: 0o755 },
      '/libSkiaSharp.so': { bytes: skiaBytes, mode: 0o644 },
      '/libHarfBuzzSharp.so': { bytes: harfbuzzBytes, mode: 0o644 },
    };
    if (fontBytes) {
      files['/Roboto-Regular.ttf'] = { bytes: fontBytes, mode: 0o644 };
    }
    let shaderWasm: Uint8Array | null = null;
    if (gpuAssets) {
      const [vulkanBytes, shadercBytes, thirdBytes, icdBytes] = gpuAssets;
      files['/libvulkan.so'] = { bytes: vulkanBytes, mode: 0o644 };
      files['/libshaderc_shared.so'] = { bytes: shadercBytes, mode: 0o644 };
      if (useWebGpu) {
        if (!thirdBytes) throw new Error('The WebGPU shader translator could not be read.');
        shaderWasm = thirdBytes;
      } else {
        if (!thirdBytes || !icdBytes) throw new Error('The SwiftShader assets could not be read.');
        files['/libvk_swiftshader.so'] = { bytes: thirdBytes, mode: 0o644 };
        files['/vk_swiftshader_icd.json'] = { bytes: icdBytes, mode: 0o644 };
      }
    }
    const appFs = new AppFileSystem(files);
    const kernelOptions: Record<string, unknown> = {
      distro: new ReadOnlyMemoryDisk(rootfsBytes),
      log: () => {},
      mounts: {
        '/mnt/app': { fs: appFs, readOnly: true, requestTimeout: 120_000 },
      },
    };
    if (webgpu && shaderWasm) {
      kernelOptions.vk = {
        adapter: webgpu.adapter,
        device: webgpu.device,
        shaderWasm,
      };
    }
    try {
      const kernel = await module.createKernel(kernelOptions);
      if (this.disposed) {
        await kernel.stop?.().catch(() => {});
        return;
      }
      this.kernel = kernel;

      onStatus({ phase: 'starting' });
      const proc = await kernel.spawn('/mnt/app/renderer', [], {
        pty: false,
        user: 'root',
        env: this.gpu && !useWebGpu
          ? {
              HOME: '/root',
              TMPDIR: '/tmp',
              VK_DRIVER_FILES: '/mnt/app/vk_swiftshader_icd.json',
            }
          : { HOME: '/root', TMPDIR: '/tmp' },
      });
      if (this.disposed) {
        await proc.close().catch(() => {});
        return;
      }
      this.process = proc;
      this.writer = proc.stdin.getWriter();

      const readyPromise = new Promise<void>((resolve, reject) => {
        this.readyResolve = resolve;
        this.readyReject = reject;
      });
      void this.readStdout(proc, generation);
      void this.readStderr(proc, generation);

      await Promise.race([
        readyPromise,
        new Promise<never>((_, reject) => {
          setTimeout(() => reject(new Error('The guest renderer did not finish starting.')), 60_000);
        }),
      ]);
      if (!this.ready) {
        throw this.exitReason ?? new Error('The guest renderer stopped before it was ready.');
      }
      this.backendFailed = null;
      this.resolveReadyWaiters();
    } catch (error) {
      if (useWebGpu && !this.disposed && generation === this.backendGeneration) {
        // A WebGPU device alone does not guarantee that the host renderer can boot; retry with SwiftShader.
        await this.resetBackend();
        if (this.disposed) return;
        await this.boot(onStatus, options, false);
        return;
      }
      throw error;
    }
  }

  /** Replaces the artwork with an image encoded as base64 PNG, or restores the built-in sample with null. */
  async setImage(base64Png: string | null): Promise<void> {
    this.image = base64Png;
    await this.syncImageToBackend();
  }

  private syncImageToBackend(): Promise<void> {
    const run = this.imageSync.then(async () => {
      for (;;) {
        await this.waitUntilReady();
        const target = this.image;
        if (this.appliedImage === target) return;
        if (!this.ready || !this.writer) {
          throw this.exitReason ?? new Error('The preview renderer is not running.');
        }
        const id = ++this.nextId;
        const promise = new Promise<PreviewFrame>((resolve, reject) => {
          this.pending.set(id, { resolve, reject });
        });
        try {
          await this.writer.write(`${JSON.stringify({ id, image: target })}\n`);
          await promise;
          this.appliedImage = target;
          return;
        } catch (error) {
          if ((error as { code?: string } | null)?.code === 'RESTARTING' && !this.disposed) continue;
          throw error;
        } finally {
          this.pending.delete(id);
        }
      }
    });
    this.imageSync = run.catch(() => {});
    return run;
  }

  private waitUntilReady(): Promise<void> {
    if (this.disposed) return Promise.reject(new Error('The preview renderer was stopped.'));
    if (this.ready) return Promise.resolve();
    if (this.backendFailed) return Promise.reject(this.backendFailed);
    return new Promise((resolve, reject) => {
      this.readyWaiters.push({ resolve, reject });
    });
  }

  private resolveReadyWaiters(): void {
    const waiters = this.readyWaiters;
    this.readyWaiters = [];
    for (const waiter of waiters) waiter.resolve();
  }

  private rejectReadyWaiters(error: Error): void {
    const waiters = this.readyWaiters;
    this.readyWaiters = [];
    for (const waiter of waiters) waiter.reject(error);
  }

  async render(effect: string, params: Record<string, unknown>, onStatus?: (status: RendererStatus) => void): Promise<PreviewFrame> {
    try {
      const frame = await this.renderOnce(effect, params, onStatus);
      if (this.usingWebGpu) this.webgpuHealthy = true;
      return frame;
    } catch (error) {
      if (this.gpu && this.usingWebGpu && !this.webgpuHealthy && !this.disposed && this.statusListener) {
        // The WebGPU host renderer loads on the first Vulkan call; if that frame fails, restart on SwiftShader.
        const listener = this.statusListener;
        await this.resetBackend();
        if (this.disposed) throw error;
        try {
          await this.boot(listener, { gpu: this.gpu, scene: this.scene, time: this.time, frameRate: this.frameRate }, false);
        } catch (fallbackError) {
          const failure = fallbackError instanceof Error ? fallbackError : new Error(String(fallbackError));
          this.backendFailed = failure;
          this.rejectReadyWaiters(failure);
          throw fallbackError;
        }
        await this.syncImageToBackend();
        return await this.renderOnce(effect, params, onStatus);
      }
      throw error;
    }
  }

  private async renderOnce(
    effect: string,
    params: Record<string, unknown>,
    onStatus?: (status: RendererStatus) => void,
  ): Promise<PreviewFrame> {
    if (!this.ready || !this.writer) {
      throw this.exitReason ?? new Error('The preview renderer is not running.');
    }
    const id = ++this.nextId;
    const startedAt = performance.now();
    onStatus?.({ phase: 'rendering' });
    const promise = new Promise<PreviewFrame>((resolve, reject) => {
      this.pending.set(id, { resolve, reject });
    });
    try {
      await this.writer.write(`${JSON.stringify({ id, effect, params, gpu: this.gpu, scene: this.scene, time: this.time, frameRate: this.frameRate })}\n`);
      const frame = await promise;
      onStatus?.({ phase: 'ready', ms: Math.round(performance.now() - startedAt) });
      return frame;
    } catch (error) {
      const willFallback = this.gpu && this.usingWebGpu && !this.webgpuHealthy && !this.disposed && this.statusListener !== null;
      if (!willFallback) onStatus?.({ phase: 'ready', ms: Math.round(performance.now() - startedAt) });
      throw error;
    } finally {
      this.pending.delete(id);
    }
  }

  dispose(): void {
    if (this.disposed) return;
    this.disposed = true;
    this.ready = false;
    const closedError = new Error('The preview renderer was stopped.');
    this.failAll(closedError);
    this.readyReject?.(closedError);
    this.readyReject = null;
    this.readyResolve = null;
    this.statusListener = null;
    this.rejectReadyWaiters(closedError);
    void this.resetBackend();
  }

  private async resetBackend(): Promise<void> {
    this.backendGeneration++;
    this.ready = false;
    this.readyResolve = null;
    this.readyReject = null;
    this.awaitingFrame = null;
    this.buffer = new Uint8Array(0);
    this.stderrText = '';
    this.exitReason = null;
    this.backendFailed = null;
    const restarting = new Error('The preview renderer is restarting.') as Error & { code?: string };
    restarting.code = 'RESTARTING';
    this.failAll(restarting);
    const proc = this.process;
    this.process = null;
    const kernel = this.kernel;
    this.kernel = null;
    const writer = this.writer;
    this.writer = null;
    const reader = this.reader;
    this.reader = null;
    const device = this.gpuDevice;
    this.gpuDevice = null;
    this.usingWebGpu = false;
    this.appliedImage = null;
    try {
      reader?.cancel?.().catch(() => {});
    } catch {
      // ignore
    }
    try {
      await proc?.close().catch(() => {});
    } catch {
      // ignore
    }
    try {
      writer?.releaseLock?.();
    } catch {
      // ignore
    }
    try {
      await kernel?.stop?.().catch(() => {});
    } catch {
      // ignore
    }
    try {
      device?.destroy?.();
    } catch {
      // ignore
    }
  }

  private async requestWebGpu(): Promise<{ adapter: GPUAdapter; device: GPUDevice } | null> {
    try {
      const gpu = navigator.gpu;
      if (!gpu || typeof gpu.requestAdapter !== 'function') return null;
      const adapter = await gpu.requestAdapter({ powerPreference: 'high-performance' });
      if (!adapter) return null;
      // Same device request as unkernel's VkHost: every adapter feature and its best limits.
      const requiredLimits: Record<string, number> = {};
      const limits = adapter.limits as unknown as Record<string, unknown>;
      for (const key in limits) {
        const value = limits[key];
        if (typeof value === 'number') requiredLimits[key] = value;
      }
      const device = await adapter.requestDevice({
        requiredFeatures: [...adapter.features] as GPUFeatureName[],
        requiredLimits,
      });
      return device ? { adapter, device } : null;
    } catch {
      return null;
    }
  }

  private loadModule(): Promise<UnkernelModule> {
    if (!this.modulePromise) {
      const dynamicImport = new Function('url', 'return import(url)') as (url: string) => Promise<UnkernelModule>;
      this.modulePromise = dynamicImport(`${ASSET_BASE}/unkernel/web.mjs`);
    }
    return this.modulePromise;
  }

  private failAll(error: Error): void {
    for (const [, pending] of this.pending) pending.reject(error);
    this.pending.clear();
  }

  private async readStderr(proc: UnkernelSubprocess, generation: number): Promise<void> {
    const decoder = new TextDecoder();
    const reader = proc.stderr.getReader();
    try {
      for (;;) {
        const { done, value } = await reader.read();
        if (done) break;
        if (!value) continue;
        if (generation !== this.backendGeneration) return;
        this.stderrText = (this.stderrText + decoder.decode(value, { stream: true })).slice(-4000);
      }
    } catch {
      // The process ended; stdout reader will report it.
    }
  }

  private async readStdout(proc: UnkernelSubprocess, generation: number): Promise<void> {
    const decoder = new TextDecoder();
    const reader = proc.stdout.getReader();
    if (generation === this.backendGeneration) this.reader = reader;
    try {
      for (;;) {
        const { done, value } = await reader.read();
        if (done) break;
        if (!value || value.length === 0) continue;
        if (generation !== this.backendGeneration) return;
        this.buffer = concatBytes(this.buffer, value);
        this.processBuffer();
      }
      if (generation !== this.backendGeneration) return;
      const error = new Error(
        this.stderrText.trim() || 'The renderer process ended unexpectedly.',
      );
      this.exitReason = error;
      this.ready = false;
      this.backendFailed = error;
      this.readyReject?.(error);
      this.rejectReadyWaiters(error);
      this.failAll(error);
    } catch (error) {
      if (generation !== this.backendGeneration) return;
      const failure = error instanceof Error ? error : new Error(String(error));
      this.exitReason = failure;
      this.ready = false;
      this.backendFailed = failure;
      this.readyReject?.(failure);
      this.rejectReadyWaiters(failure);
      this.failAll(failure);
    } finally {
      reader.releaseLock?.();
      if (this.reader === reader) this.reader = null;
    }
  }

  private processBuffer(): void {
    const decoder = new TextDecoder();
    for (;;) {
      if (this.awaitingFrame) {
        const { id, bytes } = this.awaitingFrame;
        if (this.buffer.length < bytes) return;
        const pixels = this.buffer.slice(0, bytes);
        this.buffer = this.buffer.subarray(bytes);
        this.awaitingFrame = null;
        const pending = this.pending.get(id);
        this.pending.delete(id);
        pending?.resolve({ width: WIDTH, height: HEIGHT, pixels });
        continue;
      }

      const newline = indexOfNewline(this.buffer);
      if (newline < 0) return;
      const line = decoder.decode(this.buffer.subarray(0, newline));
      this.buffer = this.buffer.subarray(newline + 1);

      if (line === 'READY') {
        this.ready = true;
        this.readyResolve?.();
        this.readyResolve = null;
        this.readyReject = null;
        continue;
      }
      if (line.startsWith('OK ')) {
        const parts = line.split(' ');
        const id = Number(parts[1]);
        const width = Number(parts[2]);
        const height = Number(parts[3]);
        const bytes = Number(parts[4]);
        if (width === 0 && height === 0 && bytes === 0) {
          const pending = this.pending.get(id);
          this.pending.delete(id);
          pending?.resolve({ width: 0, height: 0, pixels: new Uint8Array(0) });
          continue;
        }
        if (width !== WIDTH || height !== HEIGHT) {
          const pending = this.pending.get(id);
          this.pending.delete(id);
          pending?.reject(new Error(`Unexpected frame size ${width}x${height}.`));
          this.awaitingFrame = { id, bytes };
        } else {
          this.awaitingFrame = { id, bytes };
        }
        continue;
      }
      if (line.startsWith('ERR ')) {
        const parts = line.split(' ');
        const id = Number(parts[1]);
        const message = decodeBase64Utf8(parts[2] ?? '');
        const pending = this.pending.get(id);
        this.pending.delete(id);
        pending?.reject(new Error(message || 'The renderer reported an error.'));
      }
    }
  }
}

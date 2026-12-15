'use client';

import { useCallback, useEffect, useId, useRef, useState } from 'react';
import {
  buildParams,
  defaultValue,
  effectPreviews,
  previewText,
  type EffectPreviewParam,
  type EffectPreviewSpec,
} from '@/lib/effect-previews';
import {
  EffectPreviewRenderer,
  type PreviewFrame,
  type RendererPhase,
  type RendererStatus,
} from '@/lib/effect-preview-runtime';

type Props = {
  slug: string;
  lang?: string;
};

type Mode = 'idle' | 'starting' | 'live' | 'unsupported' | 'error';

function formatText(template: string, values: Record<string, string | number>): string {
  return template.replace(/\{(\w+)\}/g, (match, key: string) =>
    key in values ? String(values[key]) : match,
  );
}

function formatTime(ms: number): string {
  return ms >= 1000 ? `${(ms / 1000).toFixed(1)} s` : `${ms} ms`;
}

function initialValues(spec: EffectPreviewSpec): Record<string, unknown> {
  const values: Record<string, unknown> = {};
  for (const param of spec.params) {
    values[param.property] = defaultValue(param);
  }
  return values;
}

function isTuple(value: unknown): value is [number, number] {
  return Array.isArray(value) && value.length === 2;
}

function decimalsFor(step: number): number {
  if (step >= 1) return 0;
  if (step >= 0.1) return 1;
  return 2;
}

function formatNumber(value: number, step: number, unit?: string): string {
  const text = value.toFixed(decimalsFor(step));
  return unit ? `${text}${unit === '°' ? '' : ' '}${unit}` : text;
}

function inputColor(value: string): string {
  const six = value.slice(-6);
  return /^[0-9a-f]{6}$/i.test(six) ? `#${six}` : '#000000';
}

function replaceColorRgb(value: string, rgb: string): string {
  const normalized = rgb.replace(/^#/, '').toUpperCase();
  const alpha = /^#[0-9a-f]{8}$/i.test(value) ? value.slice(1, 3).toUpperCase() : 'FF';
  return `#${alpha}${normalized}`;
}

const MAX_IMAGE_BYTES = 25 * 1024 * 1024;

async function encodeImageForPreview(file: File): Promise<string> {
  const bitmap = await createImageBitmap(file);
  try {
    const width = 480;
    const height = 270;
    const margin = 12;
    const scale = Math.min((width - margin * 2) / bitmap.width, (height - margin * 2) / bitmap.height);
    const drawWidth = Math.max(1, Math.round(bitmap.width * scale));
    const drawHeight = Math.max(1, Math.round(bitmap.height * scale));
    const canvas = document.createElement('canvas');
    canvas.width = width;
    canvas.height = height;
    const context = canvas.getContext('2d');
    if (!context) throw new Error('2D canvas is unavailable.');
    context.clearRect(0, 0, width, height);
    context.imageSmoothingEnabled = true;
    context.imageSmoothingQuality = 'high';
    context.drawImage(
      bitmap,
      Math.round((width - drawWidth) / 2),
      Math.round((height - drawHeight) / 2),
      drawWidth,
      drawHeight,
    );
    const blob = await new Promise<Blob>((resolve, reject) => {
      canvas.toBlob((result) => {
        if (result) resolve(result);
        else reject(new Error('The image could not be encoded.'));
      }, 'image/png');
    });
    const bytes = new Uint8Array(await blob.arrayBuffer());
    let binary = '';
    const chunk = 0x8000;
    for (let offset = 0; offset < bytes.length; offset += chunk) {
      binary += String.fromCharCode(...bytes.subarray(offset, offset + chunk));
    }
    return btoa(binary);
  } finally {
    bitmap.close();
  }
}

export function EffectPreview({ slug, lang = 'en' }: Props) {
  const spec = effectPreviews[slug];
  if (!spec) return null;
  return <EffectPreviewWidget key={slug} slug={slug} spec={spec} lang={lang} />;
}

function EffectPreviewWidget({
  slug,
  spec,
  lang,
}: {
  slug: string;
  spec: EffectPreviewSpec;
  lang: string;
}) {
  const text = previewText(lang);
  const idPrefix = useId();
  const [values, setValues] = useState<Record<string, unknown>>(() => initialValues(spec));
  const [mode, setMode] = useState<Mode>('idle');
  const [status, setStatus] = useState<RendererStatus>({ phase: 'loading' });
  const [hasFrame, setHasFrame] = useState(false);
  const [errorMessage, setErrorMessage] = useState('');
  const [posterFailed, setPosterFailed] = useState(false);
  const [customImage, setCustomImage] = useState<{ base64: string; name: string } | null>(null);
  const [imageError, setImageError] = useState('');
  const [imageBusy, setImageBusy] = useState(false);
  const [dragActive, setDragActive] = useState(false);

  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const customImageRef = useRef<{ base64: string; name: string } | null>(null);
  const rendererRef = useRef<EffectPreviewRenderer | null>(null);
  const mountedRef = useRef(true);
  const disposedRef = useRef(false);
  const readyRef = useRef(false);
  const startedRef = useRef(false);
  const busyRef = useRef(false);
  const queuedRef = useRef(false);
  const imageChoiceRef = useRef(0);
  const imagePendingRef = useRef<{ base64: string | null } | null>(null);
  const imageLoopSeqRef = useRef(0);
  const imageLoopActiveRef = useRef(0);
  const valuesRef = useRef(values);
  const runIdRef = useRef(0);

  const specRef = useRef(spec);
  specRef.current = spec;

  const updateStatus = useCallback((next: RendererStatus) => {
    if (!mountedRef.current) return;
    if (next.phase === 'rendering' || next.phase === 'ready') {
      setStatus((previous) => ({
        phase: next.phase,
        ms: next.ms ?? (next.phase === 'ready' ? previous.ms : undefined),
      }));
      return;
    }
    setStatus(next);
  }, []);

  const paintFrame = useCallback((frame: PreviewFrame) => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const context = canvas.getContext('2d');
    if (!context) return;
    const pixels = new Uint8ClampedArray(frame.width * frame.height * 4);
    pixels.set(frame.pixels);
    context.putImageData(new ImageData(pixels, frame.width, frame.height), 0, 0);
  }, []);

  const scheduleRender = useCallback(() => {
    if (!readyRef.current || disposedRef.current) return;
    if (busyRef.current) {
      queuedRef.current = true;
      return;
    }
    busyRef.current = true;
    const run = async () => {
      try {
        do {
          queuedRef.current = false;
          const renderer = rendererRef.current;
          if (!renderer) break;
          const currentSpec = specRef.current;
          const params = buildParams(currentSpec, valuesRef.current);
          const frame = await renderer.render(currentSpec.effect, params, updateStatus);
          if (!mountedRef.current || rendererRef.current !== renderer) return;
          paintFrame(frame);
          setHasFrame(true);
          setErrorMessage('');
        } while (queuedRef.current && mountedRef.current && !disposedRef.current);
      } catch (error) {
        if (!mountedRef.current) return;
        const message = error instanceof Error ? error.message : String(error);
        setErrorMessage(message);
        updateStatus({ phase: 'ready' });
      } finally {
        busyRef.current = false;
        if (queuedRef.current && readyRef.current && !disposedRef.current) {
          queuedRef.current = false;
          scheduleRender();
        }
      }
    };
    void run();
  }, [paintFrame, updateStatus]);

  useEffect(() => {
    valuesRef.current = values;
    if (readyRef.current) scheduleRender();
  }, [values, scheduleRender]);

  useEffect(() => {
    mountedRef.current = true;
    return () => {
      mountedRef.current = false;
      disposedRef.current = true;
      startedRef.current = false;
      readyRef.current = false;
      imageLoopActiveRef.current = 0;
      imagePendingRef.current = null;
      rendererRef.current?.dispose();
      rendererRef.current = null;
    };
  }, []);

  const flushImageQueue = async () => {
    if (imageLoopActiveRef.current !== 0) return;
    const renderer = rendererRef.current;
    if (!startedRef.current || !renderer || disposedRef.current) return;
    if (!imagePendingRef.current) {
      if (readyRef.current) scheduleRender();
      return;
    }
    const token = ++imageLoopSeqRef.current;
    imageLoopActiveRef.current = token;
    if (mountedRef.current) setImageBusy(true);
    try {
      while (imagePendingRef.current) {
        const request = imagePendingRef.current;
        imagePendingRef.current = null;
        if (!startedRef.current || disposedRef.current || rendererRef.current !== renderer) return;
        readyRef.current = false;
        await renderer.setImage(request.base64);
        if (!mountedRef.current || !startedRef.current || disposedRef.current || rendererRef.current !== renderer) return;
      }
      readyRef.current = true;
      if (mountedRef.current) setImageError('');
      scheduleRender();
    } catch (error) {
      if (!mountedRef.current || !startedRef.current || disposedRef.current || rendererRef.current !== renderer) return;
      readyRef.current = true;
      imagePendingRef.current = null;
      const message = error instanceof Error ? error.message : String(error);
      setImageError(formatText(text.imageError, { message }));
      scheduleRender();
    } finally {
      if (imageLoopActiveRef.current === token) {
        imageLoopActiveRef.current = 0;
        if (mountedRef.current) setImageBusy(false);
      }
    }
  };

  const syncImage = (base64: string | null) => {
    imagePendingRef.current = { base64 };
    if (imageLoopActiveRef.current !== 0) return;
    if (!startedRef.current || !rendererRef.current || disposedRef.current) return;
    void flushImageQueue();
  };

  const handleImageFile = async (file: File | null | undefined) => {
    if (!file) return;
    const choice = ++imageChoiceRef.current;
    setImageError('');
    try {
      if (!file.type.startsWith('image/')) {
        throw new Error('Unsupported image type.');
      }
      if (file.size > MAX_IMAGE_BYTES) {
        throw new Error(text.imageTooLarge);
      }
      const base64 = await encodeImageForPreview(file);
      if (!mountedRef.current || imageChoiceRef.current !== choice) return;
      const payload = { base64, name: file.name || 'image' };
      customImageRef.current = payload;
      setCustomImage(payload);
      setPosterFailed(false);
      syncImage(payload.base64);
    } catch (error) {
      if (!mountedRef.current || imageChoiceRef.current !== choice) return;
      const message = error instanceof Error ? error.message : String(error);
      setImageError(formatText(text.imageError, { message }));
    }
  };

  const resetImage = () => {
    imageChoiceRef.current += 1;
    setImageError('');
    customImageRef.current = null;
    setCustomImage(null);
    setPosterFailed(false);
    syncImage(null);
  };

  const start = async () => {
    if (mode === 'starting') return;
    const runId = ++runIdRef.current;
    rendererRef.current?.dispose();
    const renderer = new EffectPreviewRenderer();
    rendererRef.current = renderer;
    startedRef.current = false;
    readyRef.current = false;
    busyRef.current = false;
    queuedRef.current = false;
    disposedRef.current = false;
    imageLoopActiveRef.current = 0;
    imagePendingRef.current = null;
    if (mountedRef.current) setImageBusy(false);
    setMode('starting');
    setErrorMessage('');
    setStatus({ phase: 'loading' });

    try {
      await renderer.start(
        (next) => {
          if (runIdRef.current !== runId) return;
          updateStatus(next);
        },
        { gpu: spec.gpu === true, scene: spec.scene, time: spec.time, frameRate: spec.frameRate },
      );
      if (!mountedRef.current || runIdRef.current !== runId) {
        renderer.dispose();
        return;
      }
      setMode('live');
      setStatus({ phase: 'rendering' });
      startedRef.current = true;
      readyRef.current = true;
      if (customImageRef.current) {
        imagePendingRef.current = { base64: customImageRef.current.base64 };
        void flushImageQueue();
      } else {
        scheduleRender();
      }
    } catch (error) {
      renderer.dispose();
      if (rendererRef.current === renderer) rendererRef.current = null;
      if (rendererRef.current === renderer || rendererRef.current === null) {
        startedRef.current = false;
        readyRef.current = false;
        imageLoopActiveRef.current = 0;
        imagePendingRef.current = null;
        if (mountedRef.current) setImageBusy(false);
      }
      if (!mountedRef.current || runIdRef.current !== runId) return;
      const maybeCode = (error as { code?: string } | null)?.code;
      const message = error instanceof Error ? error.message : String(error);
      setErrorMessage(message);
      setMode(maybeCode === 'UNSUPPORTED' ? 'unsupported' : 'error');
    }
  };

  const reset = () => {
    setValues(initialValues(spec));
  };

  const allowImage = spec.scene !== 'text';
  const posterSrc = customImage
    ? `data:image/png;base64,${customImage.base64}`
    : `/preview/posters/${slug}.png`;
  const busy = status.phase === 'rendering' || status.phase === 'downloading' || status.phase === 'booting' || status.phase === 'starting' || status.phase === 'loading';

  return (
    <figure className="not-prose my-6 overflow-hidden rounded-xl border border-fd-border bg-fd-card shadow-sm">
      <div className="flex items-center gap-2 border-b border-fd-border px-4 py-2.5">
        <span className="inline-block size-2 rounded-full bg-fd-primary" aria-hidden="true" />
        <span className="text-sm font-semibold text-fd-card-foreground">{text.title}</span>
      </div>

      <div className="p-3">
        {allowImage && (
          <div className="mb-2 flex flex-wrap items-center justify-between gap-2">
            <div className="flex flex-wrap items-center gap-2">
              <button
                type="button"
                onClick={() => fileInputRef.current?.click()}
                className="cursor-pointer rounded-md border border-fd-border bg-fd-background px-2.5 py-1 text-xs font-medium text-fd-foreground transition hover:bg-fd-accent hover:text-fd-accent-foreground"
              >
                {text.chooseImage}
              </button>
              {customImage && (
                <button
                  type="button"
                  onClick={resetImage}
                  className="cursor-pointer rounded-md border border-fd-border px-2.5 py-1 text-xs font-medium text-fd-muted-foreground transition hover:bg-fd-accent hover:text-fd-accent-foreground"
                >
                  {text.useSample}
                </button>
              )}
              <input
                ref={fileInputRef}
                type="file"
                accept="image/*"
                className="hidden"
                onChange={(event) => {
                  const file = event.currentTarget.files?.[0];
                  event.currentTarget.value = '';
                  void handleImageFile(file);
                }}
              />
              {imageBusy && (
                <span className="inline-flex items-center gap-1.5 text-xs text-fd-muted-foreground">
                  <span className="inline-block size-3 animate-spin rounded-full border-2 border-fd-border border-t-fd-primary" aria-hidden="true" />
                  {text.applyingImage}
                </span>
              )}
            </div>
            {customImage && (
              <span
                className="max-w-full truncate text-[11px] text-fd-muted-foreground"
                title={customImage.name}
              >
                {customImage.name}
              </span>
            )}
          </div>
        )}
        {allowImage && imageError && <p className="mb-2 text-xs text-red-400">{imageError}</p>}
        <div
          className="relative aspect-video w-full overflow-hidden rounded-lg border border-fd-border bg-black"
          onDragOver={(event) => {
            if (event.dataTransfer.types.includes('Files')) {
              event.preventDefault();
              if (allowImage) setDragActive(true);
            }
          }}
          onDragLeave={(event) => {
            if (!event.currentTarget.contains(event.relatedTarget as Node | null)) setDragActive(false);
          }}
          onDrop={(event) => {
            event.preventDefault();
            setDragActive(false);
            if (allowImage) void handleImageFile(event.dataTransfer.files?.[0]);
          }}
        >
          {!posterFailed && (
            // eslint-disable-next-line @next/next/no-img-element
            <img
              src={posterSrc}
              alt=""
              width={480}
              height={270}
              draggable={false}
              className={`absolute inset-0 h-full w-full object-cover transition-opacity ${hasFrame ? 'opacity-0' : 'opacity-100'} ${mode === 'starting' ? 'opacity-40 blur-[1px]' : ''}`}
              onError={() => setPosterFailed(true)}
            />
          )}
          {posterFailed && !hasFrame && (
            <div className="absolute inset-0 bg-[radial-gradient(circle_at_30%_20%,#1d2a66,#0f122e_55%,#341854)]" />
          )}
          <canvas
            ref={canvasRef}
            width={480}
            height={270}
            aria-label={`${spec.effect} preview`}
            className={`absolute inset-0 h-full w-full ${hasFrame ? 'opacity-100' : 'opacity-0'}`}
          />

          {allowImage && dragActive && (
            <div className="pointer-events-none absolute inset-0 z-10 flex items-center justify-center rounded-lg border-2 border-dashed border-fd-primary bg-black/60 text-sm font-semibold text-white">
              {text.dropImage}
            </div>
          )}

          {mode === 'idle' && (
            <div className="absolute inset-0 flex flex-col items-center justify-center gap-3 bg-black/35 p-4 text-center backdrop-blur-[1px]">
              <button
                type="button"
                onClick={start}
                className="inline-flex cursor-pointer items-center gap-2 rounded-full bg-fd-primary px-5 py-2.5 text-sm font-semibold text-fd-primary-foreground shadow-lg transition hover:brightness-110 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-fd-ring"
              >
                <PlayIcon />
                {text.start}
              </button>
              <p className="max-w-sm text-xs leading-relaxed text-white/85 drop-shadow-sm">
                {spec.gpu ? text.startHintGpu : text.startHint}
              </p>
            </div>
          )}

          {mode === 'starting' && (
            <div className="absolute inset-0 flex flex-col items-center justify-center gap-3 bg-black/45 p-4 text-center text-white">
              <Spinner />
              <StatusLine text={text} status={status} />
              {status.phase === 'downloading' && typeof status.percent === 'number' && (
                <div className="h-1.5 w-48 overflow-hidden rounded-full bg-white/20" aria-hidden="true">
                  <div
                    className="h-full rounded-full bg-fd-primary transition-[width] duration-150"
                    style={{ width: `${Math.max(4, status.percent)}%` }}
                  />
                </div>
              )}
            </div>
          )}

          {mode === 'live' && !hasFrame && (
            <div className="absolute inset-0 flex flex-col items-center justify-center gap-2 bg-black/45 p-4 text-center text-white">
              <Spinner />
              <StatusLine text={text} status={status} />
              {spec.gpu && status.phase === 'rendering' && (
                <p className="max-w-sm text-xs leading-relaxed text-white/80">{text.gpuFirstFrame}</p>
              )}
            </div>
          )}

          {(mode === 'live' || mode === 'starting') && busy && hasFrame && (
            <div className="pointer-events-none absolute right-2 top-2 inline-flex items-center gap-1.5 rounded-full bg-black/55 px-2.5 py-1 text-[11px] font-medium text-white/90 backdrop-blur-sm">
              <Spinner small />
              {text.rendering}
            </div>
          )}

          {(mode === 'unsupported' || mode === 'error') && (
            <div className="absolute inset-0 flex flex-col items-center justify-center gap-3 bg-black/65 p-5 text-center text-white">
              <p className="max-w-md text-sm leading-relaxed">
                {mode === 'unsupported'
                  ? formatText(text.unsupported, { reason: errorMessage })
                  : formatText(text.failed, { message: errorMessage })}
              </p>
              {mode === 'error' && (
                <button
                  type="button"
                  onClick={start}
                  className="cursor-pointer rounded-full border border-white/30 bg-white/10 px-4 py-1.5 text-xs font-semibold text-white transition hover:bg-white/20"
                >
                  {text.start}
                </button>
              )}
            </div>
          )}
        </div>

        {mode === 'live' && (
          <div className="mt-3 space-y-3">
            {spec.params.length > 0 && (
              <div className="grid gap-x-6 gap-y-2.5 sm:grid-cols-2">
                {spec.params.map((param) => (
                  <ParamControl
                    key={param.property}
                    idPrefix={idPrefix}
                    param={param}
                    value={values[param.property] ?? defaultValue(param)}
                    onChange={(next) => {
                      setValues((previous) => ({ ...previous, [param.property]: next }));
                    }}
                  />
                ))}
              </div>
            )}

            <div className="flex flex-wrap items-center justify-between gap-2 border-t border-fd-border pt-2.5">
              <div className="min-w-0 text-xs text-fd-muted-foreground">
                {errorMessage ? (
                  <span>{formatText(text.failed, { message: errorMessage })}</span>
                ) : (
                  <StatusLine text={text} status={status} />
                )}
              </div>
              <div className="flex items-center gap-2">
                {spec.params.length > 0 && (
                  <button
                    type="button"
                    onClick={reset}
                    className="cursor-pointer rounded-md border border-fd-border px-2.5 py-1 text-xs font-medium text-fd-muted-foreground transition hover:bg-fd-accent hover:text-fd-accent-foreground"
                  >
                    {text.reset}
                  </button>
                )}
              </div>
            </div>
          </div>
        )}
      </div>
    </figure>
  );
}

function StatusLine({ text, status }: { text: ReturnType<typeof previewText>; status: RendererStatus }) {
  switch (status.phase) {
    case 'loading':
      return <span>{text.loading}</span>;
    case 'downloading':
      return (
        <span>{formatText(text.downloading, { percent: Math.min(99, status.percent ?? 0) })}</span>
      );
    case 'booting':
      return <span>{text.booting}</span>;
    case 'starting':
      return <span>{text.starting}</span>;
    case 'rendering':
      return <span>{text.rendering}</span>;
    case 'ready':
      return (
        <span>{formatText(text.ready, { ms: formatTime(status.ms ?? 0) })}</span>
      );
  }
}

function ParamControl({
  idPrefix,
  param,
  value,
  onChange,
}: {
  idPrefix: string;
  param: EffectPreviewParam;
  value: unknown;
  onChange: (next: unknown) => void;
}) {
  const id = `${idPrefix}-${param.property}`;
  const label = param.label;

  if (param.kind === 'number') {
    const current = typeof value === 'number' ? value : param.default;
    return (
      <div className="space-y-1">
        <div className="flex items-baseline justify-between gap-2">
          <label htmlFor={id} className="text-xs font-medium text-fd-foreground">
            {label}
          </label>
          <span className="font-mono text-[11px] text-fd-muted-foreground">
            {formatNumber(current, param.step, param.unit)}
          </span>
        </div>
        <input
          id={id}
          type="range"
          min={param.min}
          max={param.max}
          step={param.step}
          value={current}
          onChange={(event) => onChange(Number(event.currentTarget.value))}
          className="block w-full cursor-pointer accent-[var(--color-fd-primary)]"
        />
      </div>
    );
  }

  if (param.kind === 'vec2' || param.kind === 'relativePoint') {
    const tuple: [number, number] = isTuple(value) ? value : param.default;
    const labels = param.kind === 'relativePoint' ? ['X', 'Y'] : (param.labels ?? ['X', 'Y']);
    const unit = param.kind === 'relativePoint' ? '%' : param.unit;
    return (
      <div className="space-y-1">
        <span className="block text-xs font-medium text-fd-foreground">{label}</span>
        <div className="grid grid-cols-2 gap-3">
          {([0, 1] as const).map((index) => (
            <div key={index} className="space-y-0.5">
              <div className="flex items-baseline justify-between gap-1">
                <label htmlFor={`${id}-${index}`} className="text-[11px] text-fd-muted-foreground">
                  {labels[index]}
                </label>
                <span className="font-mono text-[10px] text-fd-muted-foreground">
                  {formatNumber(tuple[index], param.step, unit)}
                </span>
              </div>
              <input
                id={`${id}-${index}`}
                type="range"
                min={param.min}
                max={param.max}
                step={param.step}
                value={tuple[index]}
                onChange={(event) => {
                  const next: [number, number] = [tuple[0], tuple[1]];
                  next[index] = Number(event.currentTarget.value);
                  onChange(next);
                }}
                className="block w-full cursor-pointer accent-[var(--color-fd-primary)]"
              />
            </div>
          ))}
        </div>
      </div>
    );
  }

  if (param.kind === 'bool') {
    const current = typeof value === 'boolean' ? value : param.default;
    return (
      <label
        htmlFor={id}
        className="flex cursor-pointer items-center justify-between gap-3 self-center rounded-md px-0.5 py-0.5 text-xs font-medium text-fd-foreground"
      >
        {label}
        <input
          id={id}
          type="checkbox"
          checked={current}
          onChange={(event) => onChange(event.currentTarget.checked)}
          className="size-3.5 cursor-pointer accent-[var(--color-fd-primary)]"
        />
      </label>
    );
  }

  if (param.kind === 'enum') {
    const current = typeof value === 'string' ? value : param.default;
    return (
      <div className="space-y-1">
        <label htmlFor={id} className="block text-xs font-medium text-fd-foreground">
          {label}
        </label>
        <select
          id={id}
          value={current}
          onChange={(event) => onChange(event.currentTarget.value)}
          className="block w-full cursor-pointer rounded-md border border-fd-border bg-fd-background px-2 py-1 text-xs text-fd-foreground focus-visible:outline-2 focus-visible:outline-fd-ring"
        >
          {param.options.map((option) => (
            <option key={option.value} value={option.value}>
              {option.label}
            </option>
          ))}
        </select>
      </div>
    );
  }

  const current = typeof value === 'string' ? value : param.default;
  return (
    <label
      htmlFor={id}
      className="flex cursor-pointer items-center justify-between gap-3 self-center text-xs font-medium text-fd-foreground"
    >
      {label}
      <span className="flex items-center gap-2">
        <span className="font-mono text-[10px] text-fd-muted-foreground">{current}</span>
        <input
          id={id}
          type="color"
          value={inputColor(current)}
          onChange={(event) => onChange(replaceColorRgb(current, event.currentTarget.value))}
          className="h-6 w-9 cursor-pointer rounded border border-fd-border bg-transparent p-0"
        />
      </span>
    </label>
  );
}

function Spinner({ small = false }: { small?: boolean }) {
  return (
    <span
      aria-hidden="true"
      className={`inline-block animate-spin rounded-full border-2 border-white/30 border-t-white ${small ? 'size-3' : 'size-5'}`}
    />
  );
}

function PlayIcon() {
  return (
    <svg viewBox="0 0 16 16" fill="currentColor" className="size-3.5" aria-hidden="true">
      <path d="M4 2.5v11a.5.5 0 0 0 .77.42l8.5-5.5a.5.5 0 0 0 0-.84l-8.5-5.5A.5.5 0 0 0 4 2.5Z" />
    </svg>
  );
}

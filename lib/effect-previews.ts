import effectPreviewsData from './effect-previews.json';

export type EffectPreviewParam =
  | {
      kind: 'number';
      label: string;
      property: string;
      min: number;
      max: number;
      step: number;
      default: number;
      unit?: string;
    }
  | {
      kind: 'vec2';
      label: string;
      property: string;
      labels?: [string, string];
      min: number;
      max: number;
      step: number;
      default: [number, number];
      unit?: string;
    }
  | {
      kind: 'relativePoint';
      label: string;
      property: string;
      min: number;
      max: number;
      step: number;
      default: [number, number];
    }
  | { kind: 'bool'; label: string; property: string; default: boolean }
  | {
      kind: 'enum';
      label: string;
      property: string;
      default: string;
      options: { value: string; label: string }[];
    }
  | { kind: 'color'; label: string; property: string; default: string };

export type EffectPreviewSpec = {
  /** CLR type name of the Beutl filter effect. */
  effect: string;
  /** Whether the effect needs Beutl's GPU (Vulkan / SwiftShader) rendering path. */
  gpu?: boolean;
  /** Sample scene used by effects that need multiple parts, moving artwork, or text. */
  scene?: 'default' | 'motion' | 'parts' | 'text';
  /** Sample time in seconds for time-based effects. */
  time?: number;
  /** Sample frame rate for time-based effects. */
  frameRate?: number;
  params: EffectPreviewParam[];
};

export const effectPreviews = effectPreviewsData as unknown as Record<string, EffectPreviewSpec>;

export function defaultValue(param: EffectPreviewParam): unknown {
  if (param.kind === 'vec2' || param.kind === 'relativePoint') return [...param.default];
  return param.default;
}

export function buildParams(spec: EffectPreviewSpec, values: Record<string, unknown>): Record<string, unknown> {
  const params: Record<string, unknown> = {};
  for (const param of spec.params) {
    const value = values[param.property] ?? defaultValue(param);
    if (param.kind === 'relativePoint') {
      const [x, y] = value as [number, number];
      params[param.property] = { x, y, unit: 'percent' };
    } else {
      params[param.property] = value;
    }
  }
  return params;
}

export const effectPreviewText = {
  en: {
    title: 'Interactive preview',
    start: 'Try it live',
    startHint: 'Runs the Beutl renderer in your browser with unkernel.',
    startHintGpu:
      'Runs the Beutl renderer with GPU shaders via SwiftShader in your browser; the first frame takes about 30–40 s.',
    gpuFirstFrame: 'Compiling GPU shaders with SwiftShader…',
    loading: 'Loading the renderer…',
    downloading: 'Downloading the Beutl renderer… {percent}%',
    booting: 'Booting Linux with unkernel…',
    starting: 'Starting the Beutl renderer…',
    rendering: 'Rendering…',
    reset: 'Reset',
    chooseImage: 'Choose image…',
    useSample: 'Use sample',
    dropImage: 'Drop an image here',
    applyingImage: 'Applying image…',
    imageError: 'Could not load the image: {message}',
    imageTooLarge: 'Please choose an image under 25 MB.',
    ready: 'Beutl renderer in your browser · {ms}',
    unsupported: 'This browser cannot run the live preview: {reason}',
    failed: 'The preview could not render: {message}',
  },
  ja: {
    title: 'インタラクティブプレビュー',
    start: '実際に動かす',
    startHint: 'unkernel で Beutl レンダラーをブラウザ内で動かします。',
    startHintGpu:
      'SwiftShader 経由で GPU シェーダーも含めてブラウザ内で実行します（最初のフレームは 30〜40 秒ほどかかります）。',
    gpuFirstFrame: 'SwiftShader で GPU シェーダーをコンパイル中…',
    loading: 'レンダラーを読み込み中…',
    downloading: 'Beutl レンダラーをダウンロード中… {percent}%',
    booting: 'unkernel で Linux を起動中…',
    starting: 'Beutl レンダラーを起動中…',
    rendering: 'レンダリング中…',
    reset: 'リセット',
    chooseImage: '画像を選ぶ…',
    useSample: 'サンプルに戻す',
    dropImage: 'ここに画像をドロップ',
    applyingImage: '画像を適用中…',
    imageError: '画像を読み込めませんでした: {message}',
    imageTooLarge: '25 MB 以下の画像を選んでください。',
    ready: 'ブラウザ内の Beutl レンダラー · {ms}',
    unsupported: 'このブラウザではライブプレビューを実行できません: {reason}',
    failed: 'プレビューの描画に失敗しました: {message}',
  },
} as const;

export type EffectPreviewText = {
  [K in keyof typeof effectPreviewText.en]: string;
};

export function previewText(lang: string): EffectPreviewText {
  return (effectPreviewText as Record<string, EffectPreviewText>)[lang] ?? effectPreviewText.en;
}

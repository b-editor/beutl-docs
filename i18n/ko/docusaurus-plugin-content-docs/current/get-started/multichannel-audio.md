---
title: 멀티채널 오디오
description: 모노, 스테레오, 5.1, 7.1로 믹싱하고, 패너로 소리의 위치를 정하고, 소스 채널을 할당하고, 서라운드 오디오를 내보냅니다.
sidebar_position: 11
---

각 장면은 하나의 스피커 레이아웃으로 믹싱되며, 같은 프로젝트 안의 다른 장면은 서로 다른 레이아웃을 사용할 수 있습니다. 기본값은 스테레오이며, 기본 패너 설정을 사용하는 스테레오 장면은 멀티채널 오디오 지원이 추가되기 전과 똑같이 들립니다.

## 스피커 레이아웃 선택 {/* #choose-the-speaker-layout */}

| 레이아웃 | 채널 | 채널 순서 |
|--------|----------|---------------|
| 모노 | 1 | C |
| 스테레오 | 2 | L, R |
| 5.1채널 서라운드 | 6 | L, R, C, LFE, Ls, Rs |
| 7.1채널 서라운드 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

[프로젝트를 만들](./create-project.md) 때(첫 번째 장면용) 또는 새 장면을 만들 때 **오디오 채널**에서 레이아웃을 선택합니다. 나중에 바꾸려면 [장면 설정](../reference/tool-tabs/scene-settings.md)을 열고 새 **오디오 채널** 옵션을 선택한 뒤 **적용**을 클릭하세요. 변경은 해당 장면에만 적용되고, 재생을 일시 중지하며, 다른 장면 설정 변경과 함께 실행 취소 한 단계로 기록됩니다.

## 패너로 소리 배치하기 {/* #place-a-sound-with-the-panner */}

각 사운드에는 [요소 속성](../reference/tool-tabs/element-property.md) 탭의 오디오 효과 아래에 **패너** 섹션이 있습니다. 섹션을 펼치면 장면의 레이아웃에 맞는 스피커 다이어그램과 끌 수 있는 퍽이 표시됩니다.

- 퍽을 끌면 **팬**과 **앞 / 뒤**가 실행 취소 한 단계로 함께 조정됩니다. 다이어그램을 두 번 클릭하면 둘 다 `0`으로 재설정됩니다.
- 정확한 값, 키프레임, 식은 다이어그램 아래의 숫자 필드를 사용하세요. **팬**이나 **앞 / 뒤**에 식을 설정하면 퍽 끌기가 비활성화됩니다. 키프레임이 있는 경우 끌면 현재 시간 또는 그 이후의 키프레임이 갱신됩니다.

| 속성 | 범위 | 기본값 | 역할 |
|----------|-------|---------|--------------|
| **팬** | `-100` ~ `100` | `0` | 왼쪽/오른쪽 균형을 조절합니다. `0`에서는 양쪽이 같은 크기로 재생되고, `100`에서는 왼쪽이 무음이 됩니다. |
| **앞 / 뒤** | `0` ~ `100` | `0` | 같은 출력을 유지하면서 소리를 앞쪽 스피커에서 서라운드 스피커로 옮깁니다. 7.1에서는 `50`이 사이드 스피커를, `100`이 후방 스피커를 대상으로 합니다. |
| **센터** | `0` ~ `100` | `0` | 전면 이미지의 일부를 센터 스피커로 보냅니다(**팬**이 중앙에서 벗어날수록 줄어듭니다). |
| **LFE** | `0` ~ `100` | `0` | 사운드의 120Hz 저역 통과 신호를 LFE 채널로 보냅니다. |

사용할 수 있는 패너 컨트롤은 장면의 레이아웃과 사운드의 채널 수에 따라 달라집니다. 한 요소에 사운드가 여러 개 있더라도 각 사운드에는 자체 패너가 있습니다.

| 장면 | 사운드 | 사용 가능 |
|---------|------|-----------|
| 모노 | 모두 | 없음(패너가 효과가 없으므로 컨트롤이 비활성화됩니다). |
| 스테레오 | 모두 | **팬** |
| 5.1 또는 7.1 | 채널 1개 또는 2개 | 네 가지 속성 모두 |
| 5.1 또는 7.1 | 채널 3개 이상, 사운드 그룹, 장면 참조 | **팬**만(기존 채널은 원래 스피커 위치를 유지합니다). |

[오디오 효과](../reference/library/audio-effects/index.md)는 패너 뒤에 적용되므로 서라운드 장면에서는 장면의 모든 채널을 처리합니다. 마스터 출력은 샘플을 풀 스케일 안으로 제한하므로 높은 게인이나 100% 딜레이 피드백에서도 0dBFS를 넘지 않습니다.

## 소스 채널 할당 {/* #assign-source-channels */}

기본 제공 디코더는 소스 파일의 모든 채널을 읽고, 패너가 장면의 레이아웃에 매핑할 때까지 그대로 유지합니다. [사운드](../reference/library/sounds/sound.md) 오브젝트에는 접을 수 있는 **채널 할당** 섹션도 있어 특정 소스 채널을 지정해 보낼 수 있습니다. 예를 들어 4채널 카메라 녹음에서 3번과 4번 채널을 스테레오로 추출할 수 있습니다.

1. **형식**을 선택합니다. **자동**(기본값, 소스의 채널을 그대로 유지), **모노**, **스테레오**, **5.1ch**, **7.1ch** 중에서 고릅니다.
2. Beutl이 해당 형식의 기본 매핑을 채웁니다(모노는 채널 1을 사용하고, 스테레오는 채널 1과 2를 사용하며 모노 소스에서는 양쪽에 채널 1을 사용합니다. 5.1과 7.1은 각 스피커를 대응하는 채널에 매핑합니다).
3. 행을 바꿔 다른 소스 채널을 선택하거나 무음으로 두려면 **없음**을 선택합니다. 소스 채널에는 가능한 경우 `3 (Ls)`처럼 스피커 레이블이 함께 표시되고, 그렇지 않으면 숫자만 표시됩니다. 변경할 때마다 실행 취소 한 단계로 기록됩니다.

누락되었거나 읽을 수 없는 소스에서는 **자동**만 선택할 수 있습니다. 각 할당에는 소스의 채널 레이아웃이 저장되므로, 파일을 채널 구성이 다른 파일로 바꾸면 다시 할당하기 전까지 **자동**으로 되돌아갑니다. 저장된 "채널 3"이 엉뚱한 트랙을 조용히 읽는 일을 막기 위해서입니다.

## 재생 {/* #play-it-back */}

모노와 스테레오 장면은 항상 스테레오로 출력됩니다. Windows와 Linux에서는 서라운드 출력의 앞쪽 왼쪽 및 오른쪽 스피커로 재생됩니다.

5.1과 7.1 장면의 재생은 운영체제에 따라 다릅니다.

- **Windows**(XAudio2)와 **Linux**(번들된 OpenAL Soft): 오디오 장치가 장면의 모든 스피커를 지원하면 그대로 출력하고, 지원하지 않으면 Beutl이 장치의 레이아웃으로 다운믹스합니다. 스테레오 장치에서는 스테레오 내보내기와 같은 ITU-R BS.775 다운믹스(센터와 서라운드는 0.7071, LFE는 제외)를 사용해 재생합니다.
- **macOS**: `AVSampleBufferAudioRenderer`를 사용해 서라운드 레이아웃 전체를 macOS에 전달하므로 AirPods에서 공간 음향을 사용할 수 있습니다. 렌더러가 2초 안에 시작되지 않으면 재생은 OpenAL Soft로 대체됩니다.

서라운드 장면에서는 [오디오 비주얼라이저](../reference/tool-tabs/audio-visualizer.md#meter) 탭의 미터 보기에 채널마다 막대가 하나씩 표시되고 BS.1770 멀티채널 라우드니스도 표시됩니다. 타임라인 파형, [오디오 비주얼라이저 드로어블](../reference/library/drawables/audio-visualizers/index.md), [모바일 미리 보기](../reference/tool-tabs/mobile-preview.md)는 스테레오 다운믹스를 사용합니다.

## 내보내기 {/* #export-it */}

[내보내기](../reference/tool-tabs/output.md#audio-channels) 탭의 **채널**에서 내보낼 레이아웃(모노, 스테레오, 5.1채널 서라운드, 7.1채널 서라운드)을 선택합니다. 새 내보내기는 기본적으로 장면의 레이아웃을 사용하며, 다른 레이아웃을 선택하면 재생할 때와 같은 다운믹스가 적용됩니다(예: 5.1 장면을 스테레오로 내보낼 수 있습니다).

일부 인코더와 컨테이너는 지원하는 채널 수를 제한합니다.

| 인코더 | 제한 |
|---------|-------|
| FFmpeg | 7.1 AAC는 `.aac`(ADTS)나 MPEG-TS에 쓸 수 없습니다. MP4, MOV, MKV를 사용하거나 PCM 같은 다른 코덱으로 바꾸세요. |
| AVFoundation | AAC는 1, 2, 6채널을 지원합니다. Apple Lossless는 Beutl과 스피커 순서가 달라 4채널과 8채널(7.1)을 지원하지 않습니다. 지원되지 않는 채널 수에는 Linear PCM이나 FFmpeg 인코더를 사용하세요. |
| Media Foundation | AAC는 1, 2, 6채널을 지원합니다(6채널은 Windows 10 이상이 필요합니다). PCM과 float는 모든 채널 수를 지원합니다. |

내보내기가 이 제한을 넘으면 Beutl은 채널 순서가 뒤섞인 파일을 만드는 대신 오류 메시지와 함께 중지합니다.

## 관련 문서 {/* #related-documents */}

- [프로젝트 만들기](./create-project.md)
- [장면 설정](../reference/tool-tabs/scene-settings.md)
- [내보내기](../reference/tool-tabs/output.md)
- [오디오 비주얼라이저](../reference/tool-tabs/audio-visualizer.md)
- [공통 속성](../reference/library/common-properties.md#sound)

## 출처 {/* #source */}

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)


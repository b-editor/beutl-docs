---
title: 동영상 내보내기
description: Beutl 프로젝트를 동영상 파일로 내보내는 방법
sidebar_position: 7
---

:::note
작성 중
:::

이 페이지에서는 Beutl에서 만든 프로젝트를 동영상 파일로 내보내는 방법을 설명합니다.

1. **보기 > 도구 > 내보내기**를 선택하여 내보내기 탭을 엽니다.
2. 저장할 파일 경로를 선택합니다.
3. 인코더를 선택하고, 필요하면 세부 설정을 조정합니다.
4. **내보내기** 버튼을 클릭하여 내보내기를 시작합니다.

내보내는 동안에도 편집을 계속할 수 있습니다. 내보내기 탭에는 진행률, 경과 시간과 남은 시간, 프레임 수, 출력 크기가 표시되며, 내보내기가 끝날 때까지 **내보내기** 버튼은 **취소**로 바뀝니다. [내보내기](../reference/tool-tabs/output.md#progress)를 참조하세요.

진행 중인 내보내기는 제목 표시줄의 **상태**에도 표시되며 여기서 중지할 수 있습니다. 내보내기 탭이나 장면을 닫아도 내보내기는 계속됩니다. 내보내기가 진행되는 동안 Beutl을 종료하려고 하면 확인 메시지가 표시됩니다. [제목 표시줄에서 내보내기 확인하기](../reference/tool-tabs/output.md#title-bar)를 참조하세요.

장면에 렌더링할 수 없는 3D 콘텐츠가 있는 경우(예: Vulkan을 사용할 수 없거나 3D 장면에 GPU가 지원하는 것보다 큰 버퍼가 필요한 경우), 3D 콘텐츠 없이 프레임을 기록하지 않고 원인을 설명하는 오류와 함께 내보내기가 중지됩니다.

새 인코더 설정은 장면의 프레임 속도, 오디오 샘플 속도, 오디오 채널을 그대로 이어받으므로, 5.1채널과 7.1채널 장면은 기본적으로 [서라운드 채널을 그대로 내보냅니다](./multichannel-audio.md#export-it). FFmpeg는 검색할 수 있는 코덱 선택기와 코덱별 옵션 편집기를 제공하며, Windows에서는 Media Foundation 인코딩도 지원합니다. 전체 옵션과 프리셋은 [내보내기](../reference/tool-tabs/output.md)를 참조하세요.

## 출처 {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (렌더링할 수 없는 3D 콘텐츠)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)


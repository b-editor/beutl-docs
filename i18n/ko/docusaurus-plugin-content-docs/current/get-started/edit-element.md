---
title: 요소 편집
description: '요소에 효과와 변형을 추가하고, 타이밍을 조정하고, 분할하고, 손상된 요소를 복구하는 방법'
sidebar_position: 5
---

이 페이지에서는 타임라인의 요소를 편집하는 방법을 설명합니다. 효과와 변형 추가, 타이밍 조정, 분할, 이름 바꾸기, 누락되었거나 손상된 데이터 복구를 다룹니다.

## 사전 지식 {/* #prerequisite-knowledge */}

이 페이지에서는 **그리기 오브젝트**라는 용어를 사용합니다. 자세한 내용은 [렌더링 처리](../advanced/rendering-process.md)를 참조하세요.

![사각형을 선택한 장면 편집기](./_images/editor-overview.png)

## 효과 추가 {/* #adding-effects */}

먼저 타임라인에서 대상 요소를 선택하면 오른쪽 속성 편집기에 해당 요소의 속성이 표시됩니다.

그리기 오브젝트에 효과를 직접 추가하려면 **필터 효과**의 `+` 버튼을 클릭하고 추가할 효과를 선택합니다.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

라이브러리에서 효과를 **필터 효과**로 끌어다 놓아도 됩니다.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## 변형 {/* #transform */}

변형을 사용하면 오브젝트를 이동, 회전, 확대/축소하거나 왜곡할 수 있습니다.

그리기 오브젝트에 변형을 직접 추가하려면 **변형**의 `+` 버튼을 클릭하고 변형 종류를 선택합니다.

새 오브젝트에는 **이동**, **회전**, **배율** 변형이 처음부터 들어 있어서 위치, 회전, 배율을 바로 조정할 수 있습니다. `+`를 클릭하면 기존 변형을 대체하지 않고 항상 변형을 하나 더 추가합니다. [변형과 효과](../reference/tool-tabs/element-property.md#transforms-and-effects)를 참조하세요.

### 미리 보기에서 변형 편집하기 {/* #editing-transforms-on-the-preview */}

미리 보기의 **이동** 도구가 활성화되어 있고 재생이 멈춘 상태에서는 선택한 오브젝트 주위에 변형 핸들이 표시되어 화면에서 직접 조정할 수 있습니다.

- **중앙**을 끌면 이동합니다(`Translate` 변형을 추가하거나 갱신합니다).
- **모서리 또는 가장자리** 핸들을 끌면 크기를 조정합니다(`Scale` 변형을 추가하거나 갱신합니다).
- 모서리 바로 바깥의 **회전** 핸들을 끌면 회전합니다(`Rotation` 변형을 추가하거나 갱신합니다).

핸들을 끌면 오브젝트에 해당 변형이 없는 경우 알맞은 변형이 자동으로 추가됩니다. 필터 효과 안에 들어 있는 변형은 미리 보기에서 편집할 수 없습니다. 핸들은 [HDR 미리 보기](../settings/preview.md#hdr-preview) 위에도 표시됩니다. macOS 트랙패드에서 `Shift`를 누른 채 회전을 스냅하면 [햅틱 피드백](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback)이 제공됩니다.

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## 참조 대상 선택 {/* #reference-targets */}

기존의 장면, 드로어블, 효과, 변형, 브러시를 참조하는 속성에는 대상 선택기가 표시됩니다. 대상 필드를 클릭하고 목록에서 호환되는 오브젝트를 선택하세요. 변경하지 않고 목록을 닫으려면 필드를 한 번 더 클릭합니다. 장면 참조는 지금 편집 중인 장면을 포함해 프로젝트의 모든 장면을 나열하며, 자기 자신을 표시하는 장면은 [자기 자신의 사본을 하나](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene) 그립니다. 오브젝트 참조는 현재 장면 안의 호환되는 대상을 나열하며, 순환 참조가 생기는 대상은 자동으로 제외됩니다.

필드에는 참조 중인 대상의 이름이 표시됩니다. 참조를 해제하려면 점 세 개 메뉴를 열고 **참조 해제**를 선택합니다. 대상을 선택하면 복사하지 않고 기존 오브젝트에 연결합니다.

## 속성 단위와 시간 필드 {/* #property-units-and-time-fields */}

속성에 단위가 정의되어 있으면 레이블에 백분율은 **(%)**, 각도는 **(°)**, 비율은 **(×)**로 표시됩니다. 이 단위는 노드 포트 편집기에도 표시됩니다(예를 들어 2D 배율은 백분율을, 3D 배율은 비율을 사용합니다).

시간 속성은 `00:00:01.500` 같은 형식의 시간 문자열로 계속 표시되고 입력할 수 있습니다. preview.9부터는 미디어 시간을 내부적으로 정수 플릭 수로 저장하지만, 이 필드에 플릭 수를 입력할 필요는 없습니다.

## 요소 시간 편집 {/* #editing-element-time */}

타임라인에서 요소나 요소의 가장자리를 끌어 시작 시간과 길이를 바꿀 수 있습니다.

끄는 동안 더 가까운 스냅 대상이 없으면 요소는 다른 요소의 가장자리, 재생 위치, 마커, 장면의 시작과 끝, BPM 격자선에 자동으로 스냅됩니다. 레이어 헤더 위쪽의 **스냅** 버튼이나 타임라인 빈 영역의 오른쪽 클릭 메뉴에 있는 **스냅**으로 스냅을 켜고 끌 수 있습니다. 끄는 동안 `Alt`를 누르고 있으면 스냅이 일시적으로 해제되며, 요소 본체를 끌면서 `Alt`를 누르고 있으면 요소가 복제되기도 합니다. [배치, 이동, 크기 조정](../reference/tool-tabs/timeline.md#placing-moving-and-resizing)을 참조하세요.

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## 요소 분할 {/* #splitting-elements */}

요소를 분할하려면 타임라인에서 요소를 마우스 오른쪽 버튼으로 클릭하고 컨텍스트 메뉴에서 분할을 선택하거나, 요소를 선택한 상태에서 `Ctrl + K`(macOS에서는 `Cmd + K`)를 눌러 현재 프레임에서 분할합니다.

![요소 분할](_images/5.edit-element/split-element.webp)

오디오 요소를 무음 구간에서 자동으로 분할하려면 요소를 마우스 오른쪽 버튼으로 클릭하고 **무음 기준 자동 분할…**을 선택합니다. [무음 기준 자동 분할](../reference/tool-tabs/silence-split.md)을 참조하세요.

## 요소 이름 바꾸기 {/* #renaming-elements */}

요소의 오른쪽 클릭 메뉴에서 요소의 이름과 색을 바꿀 수 있습니다.

요소 이름을 빠르게 바꾸려면 `F2`(macOS에서는 `Enter`)를 누르거나 요소 본체를 두 번 클릭합니다. 트랜지션이나 인접한 요소 사이의 공유 경계를 두 번 클릭하면 이름 바꾸기 대신 [트랜지션 작업](../reference/tool-tabs/transition.md)이 실행됩니다.

## 누락된 미디어 다시 연결 {/* #relinking-missing-media */}

소스 파일이 이동되었거나 찾을 수 없는 경우 누락된 미디어 알림에서 **복구 도구 열기**를 클릭하세요. [누락된 미디어 다시 연결](../reference/tool-tabs/missing-media.md) 탭에서 대체 파일을 선택하고, 누락된 다른 파일에 대해 제안된 일치 항목을 확인하고, 수정 사항을 적용할 수 있습니다.

## 손상된 요소 복구 {/* #recovering-damaged-elements */}

요소의 데이터가 손상되었거나 없는 확장 기능이 필요한 경우, 읽을 수 없는 부분은 자리 표시자 요소나 오브젝트로 표시됩니다. Beutl이 인식하지 못한 데이터를 안전하게 보존할 수 있으면 요소는 계속 편집할 수 있고, 자리 표시자에서 지원되는 공통 속성을 포함해 저장할 때 그 데이터도 함께 유지됩니다.

저장하면 불러온 데이터를 잃을 위험이 있는 경우, Beutl은 원본 파일을 보호하기 위해 요소를 읽기 전용으로 만들고 읽을 수 없는 콘텐츠의 제거나 교체만 허용합니다. 없는 확장 기능이나 손상된 파일을 복원한 뒤 프로젝트를 다시 열거나 해당 콘텐츠를 복구하세요. 장면의 나머지 부분은 계속 편집할 수 있습니다.

## 출처 {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (스냅 대상)


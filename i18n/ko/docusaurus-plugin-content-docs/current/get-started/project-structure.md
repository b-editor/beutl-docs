---
title: 프로젝트 구조
description: Beutl 프로젝트에서 생성되는 파일 설명
sidebar_position: 3
---

`MyProject`라는 프로젝트를 만들면 Beutl은 다음과 같은 디렉터리 구조를 만듭니다.

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

프로젝트, 장면, 요소 데이터는 JSON입니다. 미디어와 Git 메타데이터는 각자의 형식을 사용합니다.

## `MyProject.bep` {/* #myprojectbep */}

프로젝트 파일에는 프로젝트에 포함된 장면이 기록됩니다.

## `MyProject.palettes.json` {/* #palettes-file */}

**이 프로젝트에 저장**으로 저장한 프로젝트의 [색상 팔레트](../reference/tool-tabs/element-property.md#picking-colors-and-palettes)는 프로젝트 파일에 들어가지 않고 프로젝트 파일 옆의 이 파일에 보관됩니다. 프로젝트 파일에는 프로젝트가 렌더링하는 내용만 담기 때문입니다. Beutl은 이런 팔레트를 처음 저장할 때 이 파일을 만들고, 마지막 팔레트를 삭제하면 파일도 삭제합니다.

## `MyProject.scene` {/* #myprojectscene */}

장면 파일에는 장면의 크기, 프레임 속도, 샘플 속도, [스피커 레이아웃](./multichannel-audio.md), 타이밍, 마스터 볼륨, 그리고 타임라인에 있는 요소가 저장됩니다. 프로젝트의 각 장면은 자체 프레임 속도, 샘플 속도, 스피커 레이아웃을 가집니다.

## `*.belm` {/* #belm */}

각 요소 파일에는 타임라인에서의 위치, 길이, 레이어, 이름, 그리기, 소리, 효과에 대한 설정이 저장됩니다.

## `.beutl` {/* #beutl */}

Beutl은 이곳에 도킹 배치와 편집기 보기 상태 같은 로컬 UI 상태와, 시작 화면에 표시되는 프로젝트의 썸네일(`.beutl/thumbnails`)을 저장합니다.

프로젝트를 닫을 때 Beutl은 선택되어 있던 장면을 `.beutl/view-state/<프로젝트 파일 이름>.config`에 기록하고, 다음에 프로젝트를 열면 그 장면으로 열립니다. 기록이 없거나 프로젝트에 그 장면이 더 이상 없으면 마지막 장면으로 열립니다. 이 기록은 프로젝트를 닫을 때만 쓰이므로, 비정상 종료 후에는 마지막으로 정상 종료했을 때의 장면으로 열립니다.

## Git 파일 {/* #git-files */}

[버전 관리](../reference/tool-tabs/version-control.md)를 사용하면 프로젝트는 표준 Git 저장소를 사용합니다. 프로젝트를 위해 만든 저장소에는 `.git` 디렉터리가 있으며, 기존 저장소 안에 있는 프로젝트는 그 상위 저장소를 사용할 수 있습니다.

`.beutl`의 로컬 UI 상태는 프로젝트 기록에서 제외됩니다. 버전을 기록하고 복원하는 방법은 [버전 관리](../reference/tool-tabs/version-control.md)를 참조하세요.

## Beutl 밖에서 변경된 파일 {/* #changed-on-disk */}

Git, 동기화 도구, AI 에이전트의 자체 도구 같은 다른 프로그램이 프로젝트가 열려 있는 동안 장면 파일이나 요소 파일을 다시 쓸 수 있습니다. Beutl은 프로젝트가 다시 표시될 때와 자동 저장을 포함한 매번 저장하기 전에 이를 확인합니다.

- 프로젝트가 다시 표시될 때 장면에 저장하지 않은 편집이 없으면 Beutl은 파일을 다시 읽고 그 사실을 알립니다. 이 동작은 한 단계로 실행 취소할 수 있습니다.
- 장면에 저장하지 않은 편집이 있거나, 파일을 읽을 수 없거나, 변경이 잠긴 요소에 영향을 주는 경우에는 **디스크에서 변경됨** 경고가 표시되며 **다시 읽기**와 **덮어쓰기**를 선택할 수 있습니다. 다른 변경 사항을 덮어쓰게 될 저장 대신에도 같은 경고가 표시됩니다.

장면 목록을 포함한 프로젝트 파일(`.bep`)은 다시 읽지 않습니다.

## 버전 호환성 {/* #version-compatibility */}

**2.0.0-preview.17 이상에서 저장한 프로젝트를 열려면 2.0.0-preview.17 이상이 필요합니다.** preview.16 이하에서 프로젝트를 열어야 한다면 업그레이드하기 전에 프로젝트 폴더 전체를 백업하세요.

- **preview.20(최소 버전: 2.0.0-preview.17)**: 최소 버전은 바뀌지 않았으므로 preview.20에서 저장한 프로젝트도 preview.17에서 열 수 있습니다. preview.20 이전 버전은 [돌출](../reference/library/3d-objects/extrusion.md)의 **윤곽 소스**를 무시하고 도형과 텍스트만 돌출합니다.
- **preview.18(최소 버전: 2.0.0-preview.17)**: 최소 버전은 바뀌지 않았으므로 preview.17에서도 preview.18에서 저장한 프로젝트를 열 수 있습니다. 다만 [돌출](../reference/library/3d-objects/extrusion.md)의 새 베벨 및 2D 그리기 설정은 무시하며, [자기 자신을 표시하는](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene) 장면은 그릴 수 없습니다.
- **preview.17(최소 버전: 2.0.0-preview.17)**: 프레임 속도, 샘플 속도, 스피커 레이아웃이 프로젝트 수준에서 개별 장면으로 옮겨졌습니다. preview.16 이하는 이 값을 프로젝트 파일에서 읽기 때문에 그대로 두면 모든 장면을 30fps, 44.1kHz, 스테레오로 재생하게 되므로 최소 버전을 올렸습니다. preview.17에서 이전 프로젝트를 열면 자체 설정이 없는 장면은 프로젝트의 값을 이어받으며, 처음 저장할 때 프로젝트 파일의 버전 필드가 갱신됩니다.
- **preview.16(최소 버전: 2.0.0-preview.15)**: 분리된 구성 요소의 식에서 이제 `Value`와 `ValueAtTime`을 참조할 수 있는데, preview.14 이하는 저장할 때 이를 버립니다. [구성 요소 분리](./keyframe.md#separate-components)를 참조하세요.
- **preview.11 – preview.15(최소 버전: 2.0.0-preview.11)**: 결합된 속성 행(예: 이동의 X와 Y)은 이전 버전이 저장할 때 잃어버리게 되는 새 형식으로 식을 저장합니다. 결합된 식을 사용하지 않더라도 프로젝트, 장면, 요소 파일에 필요한 최소 버전이 기록되어 이전 빌드는 열기를 거부합니다. [한 행에 표시되는 값](./keyframe.md#joined-rows)을 참조하세요.
- **preview.10**: [윤곽선](../reference/library/filter-effects/stroke.md) 효과의 그리기 순서가 `Style`에서 펜의 **선 순서**로 옮겨졌습니다. 저장된 `Style` 값은 불러올 때 변환되지만, 이전 버전은 새 설정을 무시하고 콘텐츠 위에 선을 그립니다. **선 순서**는 애니메이션할 수 없으므로 애니메이션이 적용된 `Style` 속성은 기본값으로 불러옵니다.
- **preview.9**: 타임라인과 미디어 시간은 내부적으로 정수 플릭 수로 저장됩니다(이전 시간 문자열은 불러올 때 변환되며 편집기에는 계속 읽기 쉬운 시간이 표시됩니다). preview.9부터 preview.16까지는 프레임 속도와 샘플 속도가 프로젝트 설정으로 저장되었으며, 소수 프레임 속도는 유리수로 보존됩니다.

## 관련 문서 {/* #related-documents */}

- [프로젝트 만들기](./create-project.md)
- [버전 관리](../reference/tool-tabs/version-control.md)
- [손상된 요소 복구](./edit-element.md#recovering-damaged-elements)

## 출처 {/* #source */}

- [`ProjectService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectService.cs)
- [`Project.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Project.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`EditorConstants.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/EditorConstants.cs)
- [`GitCliVersionControlService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/VersionControl/GitCliVersionControlService.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`ProjectViewState.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/ProjectViewState.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ProjectColorPaletteFile.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl.Core/ProjectColorPaletteFile.cs) / [`ProjectColorPaletteHost.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl/Services/ProjectColorPaletteHost.cs) / [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`StrokeEffect.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/FilterEffects/StrokeEffect.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Serialization/FileFormat.cs)
- [`EditViewModel.DiskChanges.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/ViewModels/EditViewModel.DiskChanges.cs)


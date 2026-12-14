---
title: 키프레임
description: Beutl에서 키프레임 애니메이션을 사용하는 방법
sidebar_position: 6
---

Beutl에서는 키프레임과 식을 사용해 오브젝트의 속성에 애니메이션을 적용할 수 있습니다.

이 가이드는 키프레임의 기본 개념을 이미 알고 있다고 가정합니다.

## 준비 {/* #preparation */}

속성에 애니메이션을 사용하려면 다음과 같이 합니다.

1. 애니메이션을 적용할 속성 옆의 ︙(세로 줄임표)를 클릭합니다.
2. **인라인 보기에서 애니메이션 편집** 또는 **애니메이션 편집**을 선택합니다.
3. 애니메이션이 활성화되고 ︙ 아이콘이 ◇(마름모)로 바뀝니다. 언제든 ◇ 아이콘을 마우스 오른쪽 버튼으로 클릭하면 애니메이션 메뉴가 열립니다.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## 키프레임 추가/제거 {/* #addingremoving-keyframes */}

현재 프레임에 키프레임을 추가하려면 ◇ 아이콘을 클릭합니다. 키프레임이 있음을 나타내기 위해 ◆로 바뀝니다. 이징 목록에서 이징을 끌어다 놓아도 키프레임을 추가할 수 있습니다.

◆ 아이콘을 다시 클릭하면 키프레임이 제거됩니다.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## 키프레임으로 이동 {/* #navigating-to-keyframes */}

속성에 애니메이션이 활성화되어 있으면 키프레임 아이콘 옆에 이동 버튼이 나타납니다.

![애니메이션이 활성화된 속성 편집기](_images/6.keyframe/property.png)

`<` 또는 `>`를 클릭하면 이전 또는 다음 키프레임으로 이동합니다.

## 이징 {/* #easing */}

![라이브러리에서 사용할 수 있는 이징 프리셋](../reference/tool-tabs/_images/easings.png)

![스플라인 곡선과 키프레임이 표시된 그래프 편집기](../reference/tool-tabs/_images/graph-editor.png)

**애니메이션 편집** 메뉴에서 애니메이션 편집기를 열어 이징 곡선을 조정할 수 있습니다. 기존 키프레임의 이징을 바꾸려면 이징 목록에서 이징을 그 키프레임으로 끌어다 놓습니다.

기본 이징은 스플라인 이징이며, 초록색 원형 제어점으로 가속과 감속을 세밀하게 조정할 수 있습니다.

이징 목록에는 다음 키프레임까지 값을 일정하게 유지하는 **유지** 이징(단계 보간)도 있습니다. 중간 동작 없이 상태를 즉시 전환하고 싶을 때 사용하세요.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
제어점이 키프레임 마커와 겹쳐 잡기 어렵다면 `Alt`를 누른 채 끌어서 제어점을 움직이세요.
:::

## 구성 요소를 따로 애니메이션하기 {/* #separate-components */}

위치의 X와 Y, 색의 채널처럼 값이 여러 개인 속성은 기본적으로 키프레임 시간과 이징을 하나로 공유합니다. 각 값에 별도의 애니메이션을 지정하려면 다음과 같이 합니다.

1. 속성의 ︙를 클릭합니다. 이미 애니메이션이 적용되어 있다면 ◇를 마우스 오른쪽 버튼으로 클릭합니다.
2. __구성 요소 분리__를 클릭합니다.

그러면 각 구성 요소가 키프레임, 이징, 식을 위한 자체 행과 자체 메뉴를 갖게 됩니다. 기존 키프레임과 이징은 그대로 유지됩니다. 상대값을 쓰는 점과 사각형은 **상대 (1 = 100%)** 또는 **절대 (px)** 단위 선택기를 계속 공유합니다.

__구성 요소 분리 해제__를 선택하면 현재 시간의 값은 유지하고 구성 요소별 키프레임과 식은 제거합니다. 실행 취소하면 복원됩니다.

[그래프 편집기](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components)에서는 속성의 타이머 버튼 왼쪽에 있는 토글이 같은 기능을 합니다.

## 한 행에 표시되는 값 {/* #joined-rows */}

이동의 X와 Y, 도형의 너비와 높이처럼 함께 쓰이는 값 중에는 별도의 속성으로 저장되는 것이 있습니다. 속성 패널은 이런 값을 각각의 입력 상자가 있는 한 행으로 표시하고, 인라인 보기와 [그래프 편집기](../reference/tool-tabs/graph-editor.md)는 값마다 채널이 있는 하나의 레인 또는 행으로 표시합니다. 각 속성은 여전히 자체 값, 키프레임, 식을 유지합니다.

- 입력한 값은 해당 속성에 적용되며 그 속성의 범위를 따릅니다.
- 재설정과 행의 키프레임 명령(◇ 버튼, `<`와 `>` 버튼, 애니메이션 편집 및 삭제)은 모든 값에 한꺼번에 실행되며 실행 취소 한 단계로 처리됩니다.
- 한 행에는 값을 함께 반환하는 식 하나를 지정합니다. 위치라면 `new Point(Sin(Time) * 100, 0)`, 크기라면 `new Size(Sin(Time) * 100, 100)` 같은 식입니다. 3D 회전의 세 값에는 `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)` 같은 `System.Numerics.Vector3`를 사용합니다.
- 행의 메뉴에서 **속성 경로 복사**와 **GetProperty 코드 복사**를 선택하면 각 속성을 나열한 하위 메뉴가 열립니다.

값마다 키프레임 시간, 이징, 클럭이 다르거나 식 하나를 공유하지 않으면 값들이 따로 표시됩니다. 속성 패널에는 **너비**와 **높이**처럼 일반 행으로 나열되고, 인라인 보기와 그래프 편집기에는 값마다 레인 또는 행이 표시됩니다. 값들이 다시 일치하면 다시 결합됩니다. 행의 메뉴에서 __구성 요소 분리__를 선택해 따로 표시할 수도 있으며, 이는 보기만 바꾸므로 실행 취소 단계가 생기지 않습니다. 다시 결합하려면 어느 행의 메뉴에서든 __구성 요소 분리 해제__를 선택합니다. 이 기능은 값들의 키프레임 시간과 이징이 같고 식을 하나만 공유하거나 식이 없을 때 사용할 수 있으며, 모든 값과 키프레임은 그대로 유지됩니다. 노드 그래프에서는 각 속성이 자체 행과 포트를 유지합니다.

| 행 | 속성 | 오브젝트 |
|-----|------------|---------|
| 위치 | X, Y | 이동, 변위 맵의 이동 |
| X Y 배율 | 배율 X, 배율 Y | 배율, 변위 맵의 배율 |
| 기울이기 | 기울이기 X, 기울이기 Y | 기울이기 |
| 회전 | 회전 X, 회전 Y, 회전 Z | 3D 회전 |
| 중심 | 중심 X, 중심 Y(및 중심 Z) | 3D 회전, 변위 맵의 배율과 회전 |
| 크기 | 너비, 높이 | 사각형, 타원, 둥근 사각형, 해당 지오메트리, 오디오 비주얼라이저, 평면 |
| 방출기 크기 | 방출기 너비, 방출기 높이 | 입자 방출기 |
| 렌더 크기 | 렌더 너비, 렌더 높이 | 3D 장면 |
| 텍스처 크기 | 텍스처 너비, 텍스처 높이 | 드로어블 텍스처 |
| 반경 | 반경 X, 반경 Y | 팽창, 침식 |
| 강도 | 강도 X, 강도 Y | 흔들기 |
| 기본 주파수 | 기본 주파수 X, 기본 주파수 Y | 펄린 노이즈 브러시 |

결합된 식은 새로운 종류의 식으로 저장되므로 2.0.0-preview.11에서 저장한 프로젝트는 이전 버전에서 열리지 않습니다. [버전 호환성](./project-structure.md#version-compatibility)을 참조하세요.

## 애니메이션 삭제 {/* #deleting-animation */}
모든 키프레임을 삭제하고 애니메이션을 끄려면 ◇ 아이콘을 마우스 오른쪽 버튼으로 클릭하고 메뉴에서 __애니메이션 삭제__를 클릭합니다.

복잡한 장면에서는 사용하지 않는 애니메이션을 삭제하면 렌더링 속도가 좋아질 수 있습니다.

## 식 {/* #expressions */}

식은 `Sin(Time) * 100`처럼 C# 한 줄로 속성의 값을 계산합니다. 식을 지정하려면 다음과 같이 합니다.

1. 속성의 ︙를 클릭합니다. 애니메이션이 적용되어 있다면 ◇를 마우스 오른쪽 버튼으로 클릭합니다.
2. __식 편집…__을 클릭하고 식을 입력한 뒤 ✓ 또는 `Ctrl + Enter`(macOS에서는 `Cmd + Enter`)로 확정합니다.

키프레임이 없는 속성에서는 ︙가 fx 아이콘으로 바뀌며, 이를 클릭하면 식을 다시 편집할 수 있습니다. 빈 식을 확정하면 식이 제거되며, 메뉴의 __식 삭제__도 같은 동작을 합니다.

편집기의 **도움말** 탭에는 식에서 사용할 수 있는 항목이 나열됩니다. 그중 일부는 다음과 같습니다.

| 이름 | 의미 |
|------|---------|
| `Value` | 식을 적용하지 않은 속성의 값: 현재 시간의 키프레임 값, 키프레임이 없으면 설정된 값 |
| `ValueAtTime(time)` | 같은 값을 다른 시간에서 구한 값 |
| `Time`, `Start`, `Duration` | 요소 시작부터의 시간, 요소의 시작 시간, 요소의 길이(초 단위) |
| `Progress` | 현재 시간이 요소의 어디까지 진행되었는지를 `0`에서 `1`로 나타낸 값 |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | 다른 속성의 현재 값 또는 다른 시간의 값. 속성 메뉴의 __GetProperty 코드 복사__로 해당 속성을 호출하는 코드를 복사할 수 있습니다. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | 부드러운 무작위 오프셋 |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | 각 구성 요소에 부드러운 무작위 오프셋을 더한 `Value` |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | 마지막 키프레임 뒤 또는 첫 키프레임 앞에서 반복되는 키프레임. [키프레임 반복](#looping-keyframes)을 참조하세요. |

시간은 `Time`과 마찬가지로 요소 시작부터의 초 단위입니다. `Value + 10`은 애니메이션을 10만큼 높이고, `ValueAtTime(Time - 0.5)`는 속성 자체의 애니메이션을 0.5초 늦게 따라갑니다.

호출을 직접 입력하지 않고 속성을 다른 속성에 연결하려면 속성 메뉴에서 __다른 속성에 연결__을 선택한 뒤 연결할 속성을 클릭합니다. 다른 요소의 속성도 선택할 수 있습니다. 값의 종류가 같은 속성만 선택할 수 있으며 `Esc`로 취소합니다. Beutl이 식을 알맞은 `GetProperty` 호출로 설정하며, __식 삭제__로 연결을 제거할 수 있습니다. 이 항목은 요소 하나를 편집하는 동안에만 나타납니다.

`Wiggle`은 초당 약 `frequency`번 바뀌며 양방향으로 `amplitude` 안에 머무릅니다. 따라서 `Value + Wiggle(2, 10)`은 애니메이션을 중심으로 값을 최대 10까지 흔듭니다. `octaves`를 늘리면(최대 16) 더 섬세한 디테일이 더해집니다. 속성마다 고유한 방식으로 흔들리며, 미리 보기와 내보내기에서 똑같이 흔들립니다. 여러 속성을 함께 흔들려면 같은 `seed`를 지정하세요.

`Wiggle`은 숫자 하나를 반환하고 같은 인수로 호출하면 같은 값이 나오므로, X와 Y에 모두 더하면 위치가 대각선 방향으로만 움직입니다. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)`는 각 구성 요소에 별도의 오프셋을 더한 `Value`를 반환하므로, 위치에 `WiggleValue(2, 40)`을 쓰면 X와 Y가 각각 최대 40까지 독립적으로 움직입니다. 숫자와 위치, 크기, 사각형, 색처럼 숫자로 이루어진 값에서 동작하며, 다른 종류의 값에서는 오류와 함께 식이 중지됩니다. 색은 빨강, 초록, 파랑을 0~255 범위에서 최대 `amplitude`만큼 흔들고 불투명도는 유지합니다. 숫자 하나에서는 `WiggleValue(2, 10)`이 `Value + Wiggle(2, 10)`과 같은 결과를 냅니다.

여러 값을 결합한 행에서는 `Value`가 위치의 `Point`처럼 그 값들을 함께 담고 있으므로, `Value + new Point(10, 0)`은 애니메이션된 위치를 오른쪽으로 10픽셀 이동합니다.

### 키프레임과 식을 함께 사용하기 {/* #keyframes-and-expressions */}

속성에는 키프레임과 식을 동시에 지정할 수 있습니다. 식이 있는 속성에 키프레임을 추가해도 식은 유지되고, 첫 키프레임은 그 시점의 값을 가져오므로 화면에는 아무 변화도 없습니다. 식을 지정해도 키프레임은 유지됩니다. 값은 식이 결정하며, 키프레임을 바탕으로 하려면 식에 `Value`를 쓰세요.

이때 속성의 버튼에는 ◇와 함께 작은 fx 배지가 표시되고, 툴팁에 둘 다 설정되어 있다고 안내됩니다. 클릭하면 이전처럼 재생 위치의 키프레임을 추가하거나 제거하고, 마우스 오른쪽 버튼으로 클릭하면 메뉴가 열립니다. [그래프 편집기](../reference/tool-tabs/graph-editor.md)의 속성 트리에서도 식이 있는 속성에는 fx 표시가 붙습니다.

### 키프레임 반복 {/* #looping-keyframes */}

`LoopOut`은 마지막 키프레임 뒤에서, `LoopIn`은 첫 키프레임 앞에서 속성의 키프레임을 반복하므로, 키프레임 몇 개만으로 요소 전체에서 동작을 이어 갈 수 있습니다. 키프레임이 있는 속성의 식으로 둘 중 하나를 지정하세요.

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut`은 마지막 키프레임까지, `LoopIn`은 첫 키프레임부터 `Value`를 반환하므로 키프레임은 그대로 재생됩니다. `mode`는 그 범위를 벗어난 뒤 애니메이션이 어떻게 이어질지 정합니다.

- `LoopMode.Cycle`: 키프레임을 계속 반복해서 재생합니다.
- `LoopMode.PingPong`: 키프레임을 거꾸로, 그리고 앞으로 번갈아 재생합니다.
- `LoopMode.Offset`: 매번 직전 반복이 끝난 값에서 시작해 다시 재생하므로 변화가 누적됩니다.
- `LoopMode.Continue`: 마지막 키프레임(`LoopIn`은 첫 키프레임)에서 애니메이션이 가진 속도와 방향 그대로 계속 움직입니다. 그 지점에서 애니메이션이 이징으로 멈추는 경우에는 값이 그대로 유지됩니다.

`keyframes`는 `LoopOut`에서는 끝에서부터, `LoopIn`에서는 처음에서부터 그 개수만큼의 키프레임 시간으로 반복을 제한하며, `0`이면 모두 사용합니다. 구성 요소를 따로 애니메이션하거나 행에 여러 값이 결합되어 있으면 모든 값의 키프레임 시간을 합쳐서 셉니다. 키프레임 시간이 두 개 미만이면 두 함수 모두 `Value`를 반환합니다.

예를 들면 다음과 같습니다.

- `LoopOut()`은 요소가 끝날 때까지 애니메이션 전체를 반복합니다.
- `LoopOut(LoopMode.PingPong)`은 첫 키프레임과 마지막 키프레임 사이를 왔다 갔다 합니다.
- `0`에서 `90`까지 키프레임을 지정한 회전에 `LoopOut(LoopMode.Offset)`을 쓰면 반복할 때마다 90도씩 더 계속 회전합니다.
- `LoopOut(LoopMode.Cycle, 2)`는 앞쪽 키프레임을 한 번 재생한 뒤 마지막 두 개만 반복합니다.
- `LoopIn(LoopMode.Continue)`는 첫 키프레임 앞에서 시작 속도 그대로 동작을 이어 갑니다.

`Offset`과 `Continue`는 값을 더해 가므로 숫자와 위치, 크기, 색처럼 숫자로 이루어진 값에서 동작합니다. 스위치 같은 다른 종류의 값에서는 오류와 함께 식이 중지되고, 속성에는 식이 없는 값이 표시됩니다. `Cycle`과 `PingPong`은 모든 종류의 값에서 동작합니다.

### 식 아래의 값 편집 {/* #editing-under-an-expression */}

속성에 식이 있는 동안 필드에는 식의 결과가 표시되며, 그 아래에 있는 값도 계속 편집할 수 있습니다.

- 입력하거나 선택한 값은 식 아래의 값을 대체합니다. 대체되는 값은 재생 위치의 키프레임, 키프레임 사이라면 다음 키프레임, 키프레임이 없다면 설정된 값입니다. 키프레임 사이에서는 필드에 편집 중인 키프레임에서의 결과가 표시됩니다.
- 점, 크기, 사각형의 입력 상자 하나, 또는 색상환의 R, G, B 상자 하나에 입력하면 식 아래의 값에서 그 구성 요소만 바뀝니다. 다른 구성 요소는 각자의 값을 유지합니다.
- 입력 상자를 끌면 끈 만큼 식 아래의 값이 움직입니다. `100` 위에 `Value + 50`이 적용되어 필드에 `150`이 표시될 때 `160`으로 끌면 값은 `110`이 됩니다.
- 입력하려고 상자를 클릭하면 식 아래의 값이 표시되고, 상자를 벗어나면 다시 결과가 표시됩니다.

이 방식은 숫자, 점, 크기, 사각형의 입력 상자, 색과 [색상 그레이딩](../reference/tool-tabs/color-grading.md) 탭의 색상환, 스위치, 선택 항목, 시간, 글꼴, 이징에서 동작합니다. 브러시, 펜, 변형, 목록처럼 오브젝트를 바꾸는 편집기와 텍스트 필드는 식이 설정되어 있는 동안 비활성 상태로 유지됩니다.

## 출처 {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn`, `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (식 아래의 구성 요소 하나 편집)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)


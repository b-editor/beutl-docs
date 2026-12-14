---
title: 요소 추가
description: Beutl의 장면에 동영상, 이미지, 텍스트 등의 요소를 추가하는 방법
sidebar_position: 4
---

Beutl에서 프로젝트나 장면에 요소를 추가하는 방법은 세 가지입니다.

![오브젝트를 추가하는 라이브러리 카테고리](../reference/tool-tabs/_images/library.png)

## 방법 1 {/* #method-1 */}

- 라이브러리에서 원하는 종류의 오브젝트를 타임라인의 원하는 위치로 끌어다 놓습니다.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-drag-and-drop.mp4" />

## 방법 2 {/* #method-2 */}

- 타임라인의 원하는 위치를 마우스 오른쪽 버튼으로 클릭합니다.
- **요소 추가**를 선택합니다.

<video controls muted playsInline title="" src="_images/4.add-element/timeline-right-click.mp4" />

이 방법은 빈 요소를 만들므로, 이후에 동영상, 이미지, 텍스트 같은 그리기 오브젝트를 라이브러리에서 그 요소로 끌어다 놓아야 합니다.

## 방법 3 {/* #method-3 */}

- 동영상, 오디오, 이미지 파일을 타임라인의 원하는 위치에 직접 끌어다 놓습니다.
- SVG 파일은 어떤 배율에서도 선명하게 유지되는 벡터 기반 이미지로 추가됩니다.
- 여러 파일을 한꺼번에 놓으면 놓은 위치부터 순서대로 배치되며, 오디오 전용 파일은 별도의 레이어에 배치됩니다.
- 자막 파일(SRT, WebVTT, ASS/SSA)은 큐마다 텍스트 요소 하나로 가져옵니다. [자막 파일](../reference/tool-tabs/timeline.md#subtitle-files)을 참조하세요.
- 대화 상자로 파일을 선택하려면 장면을 연 상태에서 **파일 → 미디어 가져오기…**를 선택합니다. 가져온 파일은 끌어다 놓을 때와 마찬가지로 재생 위치에 배치됩니다.

<video controls muted playsInline title="" src="_images/4.add-element/file-drag-and-drop.mp4" />

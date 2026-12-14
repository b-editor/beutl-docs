---
title: AI 에이전트로 편집하기
description: AI 코딩 에이전트를 설정하고 자연어로 Beutl 프로젝트를 편집합니다
sidebar_position: 8
---

Claude Code나 Codex 같은 **AI 코딩 에이전트**는 Beutl 프로젝트를 직접 편집할 수 있습니다. "제목이 서서히 나타나게 해 줘", "모든 컷에 비네팅을 추가해 줘"처럼 원하는 내용을 평범한 말로 설명하면 에이전트가 열려 있는 프로젝트에 그 편집을 적용합니다. 변경 사항은 **미리 보기와 타임라인에 실시간으로** 반영되고, 모든 편집이 실행 취소 기록에 남으므로 언제든 되돌릴 수 있습니다.

## 사전 준비 {/* #prerequisites */}

- 컴퓨터에 설치된 AI 코딩 에이전트([Claude Code](https://code.claude.com/docs/), Codex 등). 터미널 대신 Beutl의 에이전트 탭에서 대화하려면 에이전트를 [제공자](../advanced/ai-agents.md#providers)로 추가하세요.
- Beutl 프로젝트. 아직 없다면 [프로젝트 만들기](./create-project.md)를 참조하세요.

## 1. 연동 설치하기 {/* #1-install-the-integration */}

1. **설정 → AI 에이전트**를 엽니다.
2. **에이전트**를 선택합니다(Claude Code, Codex, Cursor, Gemini CLI 등 다양한 에이전트를 지원합니다).
3. **설치 범위**를 선택합니다.
   - **프로젝트**: 프로젝트 폴더 하나에만 설치합니다. 먼저 사용해 보기에 알맞습니다.
   - **전역(사용자 프로필)**: 모든 폴더에서 연동을 사용할 수 있게 합니다.
4. **구성 요소**(스킬, 하위 에이전트, MCP 서버)를 선택한 상태로 두고 **설치**를 클릭합니다.

설치하면 Beutl 편집 지침이 추가되고, 에이전트의 MCP 연결 설정이 자동으로 등록됩니다(설정 파일을 쓰거나 에이전트의 등록 명령을 실행하는 방식). 자동 등록을 사용할 수 없거나 실패하면 페이지에 표시되는 수동 설치 안내를 따르세요.

preview.8에서 업그레이드한 경우 연동을 다시 설치하세요. 이전의 `beutl-live` 연결과 토큰은 단일 `beutl-agent` 서버로 대체되었습니다. 수정된 스킬이나 하위 에이전트 파일은 덮어쓰기 전에 Beutl이 자동으로 백업합니다.

## 2. 에이전트로 편집하기 {/* #2-edit-with-the-agent */}

1. Beutl에서 프로젝트를 엽니다.
2. 프로젝트 폴더 안에서 에이전트를 시작합니다(기본 제공 [터미널 탭](../reference/tool-tabs/terminal.md)은 프로젝트 폴더에서 자동으로 열립니다. Claude Code라면 `claude`를 실행하세요).
3. 원하는 편집 내용을 설명합니다. 예를 들면 다음과 같습니다.

```text
Add a dark blue background and a title that fades in over the first second.
```

에이전트는 `beutl-agent` 서버의 `list_instances`와 `list_scenes` 도구를 호출해 실행 중인 Beutl 인스턴스와 그 장면을 확인한 뒤, 편집을 호출할 때마다 선택한 `instanceId`와 `sceneId`를 함께 전달합니다. 프로젝트나 장면을 여러 개 열어 두었다면 어느 것을 편집할지 에이전트에게 알려 주세요. 변경 사항은 미리 보기와 타임라인에 실시간으로 반영됩니다.

:::tip
**설정 → AI 에이전트**에서 **Live MCP 편집 따라가기(실험적)**를 켜면 에이전트의 편집을 따라 활성 장면, 재생 위치, 속성 편집기가 자동으로 이동합니다. 에이전트가 `instanceId`를 생략하면 실행 중인 편집기를 수정하지 않고 프로젝트 파일에 대해 헤드리스로 편집이 실행됩니다.
:::

## 3. 결과 확인하기 {/* #3-review-the-result */}

- 에이전트의 모든 편집은 **실행 취소 기록**에 남습니다. 원하지 않는 변경은 `Ctrl + Z`(macOS에서는 `Cmd + Z`)를 눌러 취소하세요.
- 에이전트가 정지 이미지와 스토리보드를 렌더링해 작업을 점검할 수도 있지만, [내보내기](./encode.md) 전에는 반드시 직접 장면을 재생해 확인하세요.

## 더 알아보기 {/* #learn-more */}

- [AI 에이전트로 편집하기(고급)](../advanced/ai-agents.md) — 연결 세부 정보, 헤드리스 자동화, 전체 도구 레퍼런스.

## 관련 문서 {/* #related-documents */}

- [기본 제공 AI 워크스페이스](../reference/tool-tabs/ai-workspace.md)

## 출처 {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)


---
title: 프로젝트 만들기
description: Beutl에서 프로젝트를 만들고 관리하는 방법
sidebar_position: 2
---

프로젝트를 만들려면 메뉴 모음에서 **파일 > 새로 만들기 > 프로젝트…**를 선택하거나 시작 화면에서 **새 프로젝트 만들기**를 클릭합니다.

![새 프로젝트 만들기 메뉴](_images/2.create-project/menu.png)

![시작 화면의 새 프로젝트 만들기](_images/2.create-project/start.png)

**새 프로젝트 만들기** 대화 상자의 왼쪽에는 [템플릿](#templates)이, 오른쪽에는 프로젝트의 이름, 위치, 형식, [도킹 레이아웃](#dock-layouts)이 표시됩니다.

![새 프로젝트의 이름과 위치](_images/2.create-project/name-location.png)

1. 템플릿을 선택하면 크기, 프레임 속도, 샘플 속도, 오디오 채널이 미리 채워집니다.
2. 프로젝트의 **이름**과 **위치**를 입력합니다. 아래 미리 보기 줄에 만들어질 폴더 경로가 표시됩니다.
3. 필요에 따라 **크기**, **프레임 속도**, **샘플 속도**, **오디오 채널**을 조정합니다. 크기 필드 옆의 버튼으로 너비와 높이를 서로 바꿀 수 있습니다.
4. **도킹 레이아웃**을 선택합니다.
5. **[새로 만들기]**를 클릭하여 프로젝트를 만듭니다.

![설정](_images/2.create-project/options.png)

이 설정은 프로젝트의 첫 번째 장면에 적용됩니다. 각 장면은 자체 프레임 속도, 샘플 속도, 오디오 채널을 가지며, 나중에 [장면 설정](../reference/tool-tabs/scene-settings.md)에서 바꿀 수 있습니다. 샘플 속도는 미리 보기 오디오와 새 내보내기의 기본 설정을 모두 결정합니다. 프레임 속도는 프리셋을 고르거나 양의 정수 또는 `30000/1001` 같은 분수를 입력할 수 있습니다.

**오디오 채널**은 장면의 스피커 레이아웃을 정합니다. **모노**, **스테레오**, **5.1채널 서라운드**, **7.1채널 서라운드** 중에서 선택합니다. [멀티채널 오디오](./multichannel-audio.md)를 참조하세요.

Git이 설치되어 있다면 대화 상자 아래쪽의 **Git으로 기록 추적**을 선택해 프로젝트를 만들 때 버전 관리를 초기화할 수 있습니다. [버전 관리](../reference/tool-tabs/version-control.md)를 참조하세요.

## 템플릿 {/* #templates */}

**기본 제공**에는 Beutl에 포함된 템플릿이 나열됩니다. 기본 제공 템플릿은 모두 44100Hz와 **스테레오**가 기본값입니다.

| 템플릿 | 크기 | 프레임 속도 |
|----------|------|------------|
| 가로 풀HD | 1920 × 1080 | 30 |
| 세로 숏폼 | 1080 × 1920 | 30 |
| 정사각형 | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| 게임 플레이 60fps | 1920 × 1080 | 60 |
| 시네마 21:9 | 2560 × 1080 | 24 |

기본적으로 대화 상자는 마지막으로 사용한 템플릿(처음 사용할 때는 **가로 풀HD**)을 선택합니다. **검색** 상자를 사용하면 입력한 키워드를 모두 포함하는 템플릿만 표시됩니다. 검색은 대소문자, 전각/반각, 히라가나/가타카나 차이를 구분하지 않습니다.

**내 템플릿**에는 직접 만든 템플릿이 나열됩니다. 프로젝트를 템플릿으로 저장하려면 프로젝트를 열고 **파일 > 템플릿으로 저장**을 선택하세요. Beutl은 프로젝트 이름을 딴 `.beutl` 패키지를 Beutl 홈 폴더(기본값은 `~/.beutl`) 안의 `project-templates` 디렉터리에 저장합니다. 사용자 템플릿으로 프로젝트를 만들면 그 프로젝트를 새 이름으로 복제하므로 크기, 프레임 속도, 샘플 속도, 오디오 채널은 읽기 전용으로 표시됩니다.

사용자 템플릿의 **⋯** 버튼을 클릭하면 이름을 바꾸거나, 파일 관리자에서 위치를 표시하거나, 삭제할 수 있습니다. 템플릿을 삭제하면 목록에서 즉시 사라지며, 대화 상자를 닫거나 다른 템플릿의 이름을 바꾸거나 삭제하기 전까지는 **실행 취소**로 복원할 수 있습니다(그 시점에 파일이 완전히 삭제됩니다).

## 도킹 레이아웃 {/* #dock-layouts */}

**도킹 레이아웃**은 새 프로젝트를 열 때 편집기 탭을 어떻게 배치할지 정합니다.

- **가로**와 **세로**: 표준 레이아웃이며 [프로젝트 목록](#project-list)은 닫혀 있습니다. 직접 선택하기 전에는 높이가 너비보다 크면 **세로**를, 그렇지 않으면 **가로**를 자동으로 선택합니다.
- **에이전트**: 에이전트 탭을 왼쪽에 두고, 미리 보기를 타임라인 위에 쌓고, 편집기 옆에 프로젝트 목록을 엽니다.
- **저장된 레이아웃**: [도킹 레이아웃](../reference/tool-tabs/dock-layout.md) 탭에서 저장한 사용자 레이아웃이 저장한 이름으로 표시됩니다. preview.18 이상에서 저장한 레이아웃은 프로젝트 목록도 저장했을 때의 상태로 열거나 닫습니다.
- **템플릿**: 선택한 템플릿에 자체 저장된 레이아웃이 있으면 나타나며 자동으로 선택됩니다. 프로젝트 목록은 마지막으로 사용한 상태로 유지됩니다.

## 시작 화면과 최근 프로젝트 {/* #the-start-screen-and-recent-projects */}

시작 화면에는 **새 프로젝트 만들기**, **프로젝트 열기**, **저장소 복제**, **튜토리얼**이 있습니다. 그 옆의 **프로젝트**에는 최근 프로젝트가 최신순으로 썸네일 격자 또는 목록 형태로 나열됩니다. **격자 보기**와 **목록 보기**로 레이아웃을 전환할 수 있으며, Beutl은 선택한 보기를 기억합니다.

- 프로젝트를 한 번 클릭하거나 프로젝트를 선택하고 `Enter`를 누르면 열립니다. 마우스 오른쪽 버튼으로 클릭하면 프로젝트를 열지 않고 컨텍스트 메뉴가 열립니다.
- 썸네일은 프로젝트를 마지막으로 닫았을 때 표시되던 프레임입니다(재생 위치에 아무것도 없었다면 장면 요소들의 중간 지점). 이번 업데이트 이후 아직 닫지 않은 프로젝트에는 자리 표시자가 표시됩니다. 썸네일은 프로젝트의 `.beutl/thumbnails` 폴더에 저장됩니다.
- Beutl에 로그인한 동안에는 목록에 Beutl 저장소도 표시됩니다. Beutl Git 원격 저장소에 연결된 프로젝트에는 **로컬 복사본**이라는 레이블이 붙습니다. 아직 컴퓨터에 없는 저장소는 로컬 프로젝트 뒤에 **클라우드** 레이블과 함께 마지막 업데이트 시각, 가장 최근에 푸시한 썸네일(없으면 클라우드 아이콘)로 표시됩니다. **클라우드** 항목을 클릭하면 해당 저장소가 미리 선택된 **저장소 복제** 대화 상자가 열립니다([저장소 복제](../reference/tool-tabs/version-control.md#cloning-a-repository) 참조).

다른 형식의 파일을 열려면 **파일 > 열기 > 파일…**을 선택하세요. 열려 있는 프로젝트에 장면을 추가하려면 **파일 > 새로 만들기 > 장면…** 또는 **장면 > 새로 만들기…**를 선택하고 크기, 프레임 속도, 샘플 속도, 오디오 채널을 지정합니다.

프로젝트를 마우스 오른쪽 버튼으로 클릭하면 **열기**, **이름 바꾸기…**, **Finder에서 열기**(Windows에서는 **파일 탐색기에서 열기**, Linux에서는 **파일 관리자에서 열기**), **제거**, **디스크에서 완전히 삭제…**가 표시됩니다.

- **이름 바꾸기…**: 프로젝트 이름을 바꿉니다. [프로젝트와 장면 이름 바꾸기](#renaming)를 참조하세요.
- **제거**: 프로젝트의 파일은 디스크에 그대로 두고 최근 목록에서만 제거합니다. 프로젝트가 현재 불러와져 있으면 Beutl은 먼저 변경 사항을 저장하고 프로젝트를 닫습니다.
- **디스크에서 완전히 삭제…**: 프로젝트를 영구적으로 삭제합니다. 확인 대화 상자에 Beutl이 프로젝트 폴더 전체를 삭제하는지, 프로젝트 파일만 삭제하는지(공유 디렉터리에 저장된 경우)가 표시됩니다. 프로젝트가 불러와져 있으면 확인 시 프로젝트가 닫히고 저장하지 않은 변경 사항은 버려집니다.
- **원격 저장소 삭제…**(**클라우드** 저장소와 **로컬 복사본** 프로젝트에 표시): 저장소 이름을 확인한 뒤 Beutl에서 저장소를 삭제합니다. 컴퓨터에 있는 로컬 복사본은 그대로 남습니다.

**클라우드** 저장소의 컨텍스트 메뉴에는 **복제…**와 **원격 저장소 삭제…**만 있습니다.

## 프로젝트와 장면 이름 바꾸기 {/* #renaming */}

열려 있는 프로젝트의 이름을 바꾸려면 **파일 > 프로젝트 이름 변경…**을 선택하거나, 제목 표시줄의 프로젝트 이름을 마우스 오른쪽 버튼으로 클릭하고 **이름 바꾸기…**를 선택합니다. 시작 화면과 [프로젝트 목록](#project-list)의 오른쪽 클릭 메뉴에 있는 **이름 바꾸기…**로는 목록에 있는 프로젝트 중 컴퓨터에 있는 것의 이름을 바꿀 수 있으며, **클라우드** 저장소는 여기서 이름을 바꿀 수 없습니다.

대화 상자에는 프로젝트가 갖게 될 경로가 표시됩니다. `MyProject/MyProject.bep`처럼 프로젝트가 같은 이름의 전용 폴더에 있으면 폴더와 프로젝트 파일이 함께 이름이 바뀌고, 그렇지 않으면 프로젝트 파일만 바뀝니다. [팔레트 파일](./project-structure.md#palettes-file), 시작 화면 썸네일, 보기 상태처럼 함께 있는 파일도 같이 옮겨지고 최근 목록도 따라 갱신됩니다. 불러온 프로젝트는 저장하고 닫고 이름을 바꾼 뒤 다시 열립니다. 내보내기, 저장, 버전 관리 작업이 프로젝트 파일을 사용하는 동안에는 이름 바꾸기가 거부됩니다.

장면의 이름을 바꾸려면 **장면 > 장면 이름 변경…**을 선택하거나, 제목 표시줄에서 장면 이름을 클릭한 뒤 장면 옆의 **이름 바꾸기** 버튼을 누릅니다. 마찬가지로 전용 폴더에 있는 장면은 폴더와 함께 이름이 바뀌고, 그렇지 않으면 장면 파일만 바뀝니다. 프로젝트 파일은 이름이 바뀐 장면을 가리키도록 갱신됩니다.

## 프로젝트 전환 {/* #project-list */}

다른 프로젝트를 열거나 만들어도 현재 프로젝트는 닫히지 않습니다. 탭, 저장하지 않은 편집, 실행 취소 기록이 그대로 유지된 채 백그라운드에서 불러온 상태로 남습니다. 에이전트 탭에서 진행 중인 작업도 해당 프로젝트가 백그라운드에 있는 동안 계속됩니다. 그 프로젝트를 닫거나, 다른 창에서 열거나, 이름을 바꾸면 작업이 중지되며 스레드에 그 이유가 기록됩니다.

**프로젝트** 사이드바는 시작 화면의 프로젝트 목록과 같은 내용을 보여 줍니다. 제목 표시줄의 **프로젝트 목록 펼치기** / **프로젝트 목록 접기** 버튼으로 켜고 끄며, 프로젝트를 클릭하면 해당 프로젝트로 전환합니다(불러오지 않은 프로젝트는 흐리게 표시됩니다). 사이드바는 시작 화면과 함께 표시되지 않으며, 너비가 1024픽셀보다 좁은 창에서는 제목 표시줄에서 오버레이로 열기 전까지 숨겨져 있습니다.

사이드바의 오른쪽 가장자리를 끌어 180~512픽셀 사이로 크기를 조정할 수 있습니다. 편집기 옆에 있을 때는 편집기 너비가 768픽셀보다 좁아지는 지점에서 멈춥니다. 가장자리를 90픽셀 아래로 끌면 사이드바가 닫히고, 제목 표시줄의 버튼으로 이전 너비로 다시 열 수 있습니다. 이 너비는 모든 프로젝트에 적용되며 컴퓨터 간에 동기화되지 않습니다. [도킹 레이아웃](../reference/tool-tabs/dock-layout.md)으로도 사이드바를 열거나 닫을 수 있습니다.

사이드바에서 프로젝트를 마우스 오른쪽 버튼으로 클릭하면 **열기**, **프로젝트 닫기**, **이름 바꾸기…**, **Finder에서 열기**(Windows에서는 **파일 탐색기에서 열기**, Linux에서는 **파일 관리자에서 열기**), **경로 복사**, **목록에서 제거**, **디스크에서 완전히 삭제…**, 그리고(Beutl 저장소의 경우) **원격 저장소 삭제…**가 표시됩니다. **프로젝트 닫기**는 프로젝트를 목록에는 남겨 두고 메모리에서 언로드합니다. [편집기 설정](../settings/editor.md)에서 **유휴 프로젝트 언로드**를 켜 두면 Beutl은 일정 시간 사용하지 않은 백그라운드 프로젝트를 자동으로 저장하고 언로드하기도 합니다.

## 여러 창에서 작업하기 {/* #windows */}

Beutl 하나로 창을 여러 개 열어 나란히 두고, 각 창에서 서로 다른 프로젝트를 다룰 수 있습니다.

- **새 창**: **파일 > 새 창**(명령 팔레트에도 있습니다)을 선택하면 현재 창 옆에 시작 화면이 있는 창이 열립니다. 기본 단축키는 없으며, 키 맵에서 직접 지정할 수 있습니다.
- **새 창에서 열기**: 사이드바에서 프로젝트를 마우스 오른쪽 버튼으로 클릭하고 **새 창에서 열기**를 선택합니다. 이미 다른 창에 표시된 프로젝트라면 그 창이 앞으로 나옵니다. 현재 창의 프로젝트라면 이 창에서 먼저 저장하고 닫은 뒤 옆의 새 창에서 엽니다. 아직 복제하지 않은 저장소에는 이 항목이 표시되지 않으며, 시작 화면에는 사이드바가 없습니다.
- **Beutl을 다시 실행하기**: Beutl이 실행 중일 때 다시 시작하면 두 번째 프로세스를 만드는 대신 실행 중인 Beutl에서 창이 열리며, 시작할 때 지정한 `.bep` 파일은 창에서 열립니다. 이는 사용자, Beutl 홈, 설치 폴더가 같을 때 적용되며, 개발 빌드나 다른 `BEUTL_HOME`은 별도의 프로세스로 유지됩니다. macOS에서는 앱을 다시 열면 실행 중인 앱이 활성화되지만, 터미널에서 실행 파일을 직접 실행하면 이 동작을 건너뛰고 별도의 프로세스가 시작됩니다.
- **창 닫기**: **파일 > 창 닫기**는 사용한 창을 닫으며, 마지막 창을 닫으면 macOS에서도 Beutl이 종료됩니다. Windows와 Linux에서는 `Alt + F4`를 사용하고 macOS에는 기본 단축키가 없습니다. **종료**는 모든 창과 함께 종료하며 macOS에서는 `Cmd + Q`를 유지합니다. preview.19 이전에는 Windows와 Linux에서 `Alt + F4`가 **종료**에 할당되어 있었으며, **종료**에 직접 지정한 키는 그대로 유지됩니다. 내보내기가 진행 중일 때 여러 창 중 하나를 닫으면 **내보내기를 중지하고 창을 닫으시겠습니까?**라는 질문과 함께 **중지하고 닫기**가 표시됩니다.
- **장면을 별도 창에서 열기**: **장면 > 별도 창에서 열기**나 제목 표시줄 장면 목록의 행에 있는 버튼으로 같은 프로젝트의 다른 장면을 메인 창 옆의 별도 창에 표시하면 두 장면을 동시에 편집할 수 있습니다. 메인 창은 이전에 표시하던 장면으로 돌아가며, 메인 창에 남은 마지막 장면에서는 이 명령을 사용할 수 없습니다. 장면 목록에서 장면을 선택하거나 `Ctrl + Tab`을 누르거나 장면으로 연결되는 링크를 클릭하면 해당 장면의 창이 앞으로 나옵니다. 그 창을 닫으면 같은 편집기와 실행 취소 기록으로 메인 창에 장면이 다시 표시됩니다. 메인 창을 다른 프로젝트로 전환하면 장면 창이 숨겨지고 다시 돌아오면 다시 표시됩니다. 장면을 제거하거나 프로젝트를 닫으면 창도 닫힙니다. 이 명령에도 기본 단축키는 없습니다.
- **창 복원**: Beutl은 어떤 장면이 어디에 창으로 열려 있었는지를 프로젝트의 보기 상태(`.beutl` 폴더)에 기억해 두었다가 프로젝트를 열 때 다시 엽니다. 비정상 종료 후에는 복구 안내에 모든 창의 프로젝트마다 확인란이 하나씩 표시되며, 각 프로젝트는 별도의 창으로 복원됩니다. 비정상 종료는 장면 창을 저장하지 않으므로, 장면 창은 프로젝트를 마지막으로 정상적으로 닫았을 때의 상태로 돌아옵니다.

## 출처 {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (창)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (불러온 프로젝트 제거와 삭제)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (사이드바의 **프로젝트** 목록)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (**파일** 메뉴)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (템플릿)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (도킹 레이아웃)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (이름 바꾸기)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (the sidebar's width) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (레이아웃과 프로젝트 목록)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (시작 화면의 Beutl 저장소)


---
title: 설치
description: Beutl을 설치하고 업데이트하는 방법
sidebar_position: 1
---

이 페이지에서는 Beutl을 설치하고 업데이트하는 방법을 설명합니다.

아래 명령에서 `{version}`은 설치하려는 Beutl의 버전으로 바꾸세요.

## 시스템 요구 사항 {/* #system-requirements */}

Beutl은 x64와 ARM64 컴퓨터를 지원합니다. x64에서는 프로세서가 x86-64-v2(CX16, POPCNT, SSE3, SSSE3, SSE4.1, SSE4.2 명령어)를 지원해야 합니다. 제조사의 지원이 끝나지 않은 Intel 및 AMD 프로세서는 모두 이 명령어를 포함하며, 이 명령어가 없는 마지막 프로세서는 2013년경에 지원이 종료되었습니다. 함께 제공되는 .NET 11 런타임이 이 명령어를 [요구하므로](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 이상은 x86-64-v2가 없는 x64 프로세서에서 시작되지 않습니다. ARM64 요구 사항은 바뀌지 않았습니다.

## Windows {/* #for-windows */}

Windows용 빌드는 x64와 ARM64 모두 제공됩니다. ARM64 기기에서는 파일 이름에 `arm64`가 들어 있는 설치 프로그램을 사용하세요.

### 독립 실행형 설치 프로그램 사용(권장) {/* #using-the-standalone-installer-recommended */}

1. `beutl-standalone-setup.exe`(ARM64에서는 `beutl-standalone-arm64-setup.exe`)를 다운로드하여 실행합니다.
2. 화면의 안내에 따라 설치를 완료합니다.
3. `Beutl.exe`를 실행합니다.

설치 프로그램은 Beutl을 사용할 사용자를 묻습니다.

- **나만 사용하도록 설치**(권장): 관리자 권한이 필요하지 않으며 `%LOCALAPPDATA%\Programs\Beutl`에 설치됩니다.
- **모든 사용자용으로 설치**: 관리자 권한이 필요하며 `Program Files`에 설치됩니다.

Beutl이 이미 설치되어 있으면 설치 프로그램은 다시 묻지 않고 기존 설치 범위를 유지합니다.

모든 릴리스 패키지에는 .NET 런타임이 포함되어 있습니다. 경량 설치 프로그램과 프레임워크 종속 아카이브는 더 이상 배포되지 않습니다. 이전의 경량 또는 포터블 Windows 설치 환경에서 업데이트하는 경우에는 독립 실행형 설치 프로그램을 다운로드하세요.

## Debian 및 Ubuntu {/* #for-debian-and-ubuntu */}

Debian 패키지는 Ubuntu 22.04, 24.04, 26.04와 Debian 12, 13을 지원합니다.

### Debian 패키지로 설치 {/* #installing-from-debian-package */}

1. x64에서는 `beutl_{version}_amd64.deb`를, ARM64에서는 `beutl_{version}_arm64.deb`를 다운로드합니다. 아래 명령의 파일 이름은 내려받은 파일에 맞게 바꾸세요.
2. 다음 명령을 실행합니다.
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. 설치가 완료되었습니다.

### 수동 설치 {/* #manual-installation */}

1. 사용 중인 아키텍처에 맞는 `Beutl-linux-x64-standalone-{version}.zip` 또는 `Beutl-linux-arm64-standalone-{version}.zip`을 다운로드하여 압축을 풉니다.
2. `chmod`로 `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker`, `Beutl.AgentToolkit.Mcp`에 실행 권한을 부여합니다.
3. `Beutl`을 실행합니다.

## Linux(Flatpak) {/* #for-linux-flatpak */}

Flatpak을 사용하면 배포판별 패키지에 의존하지 않고 모든 Linux 배포판에 Beutl을 설치할 수 있습니다.

:::note
Flathub 원격 저장소가 구성된 `flatpak`이 필요합니다. 처음 설치할 때 번들이 Flathub에서 `org.gnome.Platform` 51 런타임을 다운로드합니다.
:::

1. 릴리스 페이지에서 x64용 `Beutl-{version}.flatpak` 또는 ARM64용 `Beutl-arm64-{version}.flatpak`을 다운로드합니다. 아래 명령의 파일 이름은 내려받은 파일에 맞게 바꾸세요.
2. 현재 사용자용으로 번들을 설치합니다.
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Beutl을 실행합니다.
```sh
flatpak run net.beditor.Beutl
```

설치하면 Beutl이 데스크톱 환경의 애플리케이션 메뉴에도 나타납니다.

### Flatpak 설치 업데이트 {/* #updating-a-flatpak-installation */}

Beutl의 기본 제공 업데이터는 새 Flatpak 번들을 다운로드하여 현재 아키텍처의 기존 사용자 설치 또는 시스템 설치에 설치합니다. 다른 업데이트([Beutl 업데이트](#updating-beutl) 참조)와 마찬가지로 번들은 백그라운드에서 다운로드되며, 설치는 사용자의 확인을 기다립니다. 준비 완료 알림이나 업데이트 대화 상자에서 **설치**를 클릭하세요. **나중에**를 선택하면 Beutl을 종료할 때까지 다운로드한 번들이 유지되므로, 나중에 업데이트 대화 상자([상태](../reference/index.md#application-status) 팝업에서 열 수 있습니다)에서 설치할 수 있습니다. 업데이트가 끝나면 Beutl을 다시 시작해 새 버전을 사용하세요. preview.20으로 업데이트할 때는 GNOME 51 런타임도 한 번 다운로드합니다(약 166MB). 이미 설치되어 있으면 다운로드하지 않습니다.

시스템 전체 설치(`flatpak install`과 GNOME 소프트웨어의 기본값)에는 관리자 권한이 필요합니다. **설치**를 클릭하면 데스크톱 환경이 비밀번호를 한 번 묻습니다. 취소하거나 인증에 실패하면 **다시 시도**를 클릭하거나, **릴리스 노트**를 열어 업데이트를 직접 다운로드하여 설치하세요.

## macOS {/* #for-macos */}

1. `Beutl.osx_arm64.app.zip`(Apple Silicon) 또는 `Beutl.osx_x64.app.zip`(Intel)을 다운로드합니다.
2. 다운로드한 아카이브를 두 번 클릭하여 압축을 풉니다.
3. `Beutl.app`을 두 번 클릭하여 Beutl을 실행합니다.

## Beutl 업데이트 {/* #updating-beutl */}

시작할 때 새 버전이 감지되면 Beutl은 편집을 계속할 수 있도록 업데이트를 백그라운드에서 다운로드합니다. **업데이트를 다운로드하고 있습니다**라는 알림이 잠시 표시되고(**릴리스 노트** 링크 포함), 제목 표시줄의 [상태](../reference/index.md#application-status) 버튼에 다운로드 진행률이 표시됩니다. 필수 업데이트도 같은 방식으로 다운로드되며, 알림에 **계속 사용하려면 업그레이드해야 합니다**가 추가됩니다.

다운로드를 직접 승인하려면 설정의 **정보** 페이지에서 **업데이트 자동 다운로드**를 끄세요. 그러면 Beutl은 **다운로드**와 **릴리스 노트** 버튼이 있는 알림을 대신 표시합니다. Beutl 인스턴스가 여러 개 실행 중이면 하나만 자동으로 다운로드하고 나머지에는 **다운로드** 버튼이 표시됩니다. 상태 팝업에서 언제든지 업데이트 대화 상자를 열 수 있으며, **백그라운드로**를 클릭하면 숨기고 `Esc`를 누르면 업데이트를 취소합니다.

업데이트 준비가 끝나면 알림에 버전과 함께 다음 선택지가 표시됩니다.

- **다시 시작하고 업데이트**: Beutl을 닫고 업데이트를 설치한 뒤 Beutl을 다시 실행합니다. Windows에서는 설치 프로그램이 마법사 없이 조용히 실행되며 진행률과 오류만 표시합니다. Debian 패키지에서는 이 선택지가 **설치 프로그램 시작**으로 표시됩니다. Beutl이 닫히고 터미널에서 `apt`로 업데이트를 설치하며(비밀번호를 묻습니다), 그 후 Beutl을 다시 실행할 수 있습니다.
- **종료 시 업데이트**: 작업을 저장하고 Beutl을 종료한 뒤 업데이트를 설치하며, Beutl은 닫힌 채로 남습니다.
- **릴리스 노트**: 알림을 그대로 둔 채 릴리스 페이지를 엽니다.

Flatpak 설치에서는 대신 **설치**와 **릴리스 노트**가 표시됩니다. [Flatpak 설치 업데이트](#updating-a-flatpak-installation)를 참조하세요.

설치된 확장 기능이 Beutl과 함께 업데이트되는 경우 알림에 **확장 기능 2개도 함께 업데이트합니다.**처럼 개수가 포함됩니다. [업데이트 시점](../settings/extension.md#update-timing)을 참조하세요.

업데이트를 미룬 경우 Beutl은 다시 시작한 뒤 업데이트를 다시 다운로드하지 않고 캐시된 파일을 재사용합니다(Flatpak 번들은 다시 다운로드합니다). 업데이트를 다운로드하거나 준비하는 데 실패하면 알림과 대화 상자 모두에 **다시 시도**와 함께 실패한 단계가 표시됩니다.

새로 공개된 버전을 처음 실행하면 알림에 해당 버전의 릴리스 페이지를 여는 **릴리스 노트** 버튼이 표시됩니다.

## 업데이트하기 전에 {/* #before-updating */}

**2.0.0-preview.16에서 저장한 프로젝트를 열려면 2.0.0-preview.15 이상이 필요합니다.** preview.14 이전 버전으로 되돌려야 할 수도 있다면 preview.16에서 저장하기 전에 프로젝트 폴더 전체를 백업하세요. [프로젝트 구조](./project-structure.md#version-compatibility)를 참조하세요.

**preview.12부터 x64 빌드에는 x86-64-v2를 지원하는 프로세서가 필요합니다.** [시스템 요구 사항](#system-requirements)을 참조하세요.

preview.16으로 업데이트한 후에는 프로젝트에서 다음 기능을 사용하는 부분을 확인하세요.

- **비디오**: 속도에 키프레임이 있는 동영상은 속도 곡선을 정확하게 적분하게 되어 소스 프레임이 약간 다르게 표시될 수 있습니다. [비디오](../reference/library/drawables/sources/video.md)를 참조하세요.
- **극좌표**: 기본적으로 출력 크기를 조정하고, 위쪽에서부터 감기 시작하며, 소스의 위쪽 가장자리를 바깥쪽 테두리에 대응시킵니다. [극좌표](../reference/library/filter-effects/polar-coordinates.md)를 참조하세요.
- **지연 애니메이션**: `가운데에서부터`의 타이밍과 `무작위`의 순서가 달라질 수 있습니다. [지연 애니메이션](../reference/library/filter-effects/delay-animation.md)을 참조하세요.
- **프록시**: preview.15에서 업데이트한 후에는 기존 프록시를 다시 생성하세요. [프록시](../reference/tool-tabs/proxies.md)를 참조하세요.

preview.15로 업데이트한 후에는 기존 프로젝트의 모양이 달라질 수도 있습니다.

- **[배경](../reference/library/drawables/sources/backdrop.md) 요소 사이의 트랜지션(예: 조정 레이어 두 개)**은 이제 그 아래 레이어를 블렌드합니다. 양쪽이 각자의 타임스탬프에서 아래 레이어를 렌더링하므로 트랜지션 경계에서 갑작스럽게 끊기지 않습니다. 조정 레이어 두 개 사이의 페이드는 이제 중간 지점에서 투명 상태를 거치며, 푸시 같은 이동형 트랜지션은 **버퍼 지우기**가 꺼져 있을 때 아래 레이어도 각 쪽과 함께 움직입니다. [트랜지션](../reference/library/transitions/index.md#usage)을 참조하세요.
- **[포털](../reference/library/portal/portal-object.md)을 사용하는 그룹 사이의 트랜지션**도 캡처한 아래 레이어를 같은 방식으로 블렌드합니다.
- **이미지 브러시와 3D 텍스처의 SVG**는 이제 표시 밀도로 렌더링되어 더 선명하게 보일 수 있습니다. [SVG 파일](../reference/library/drawables/sources/image.md#svg-files)을 참조하세요.

키프레임과 식도 이제 함께 동작합니다. 식이 있는 속성에 키프레임을 추가해도 식이 유지되고, 식을 추가해도 기존 키프레임이 유지됩니다. [식](./keyframe.md#expressions)을 참조하세요.

Windows에서 **다시 시작하고 업데이트**는 이제 설치 마법사를 표시하지 않고 설치하며 Beutl을 자동으로 다시 실행합니다(preview.15*로* 업데이트할 때는 이전 버전이 설치 프로그램을 실행하므로 여전히 마법사가 표시됩니다). 새로 설치하면 현재 사용자용이 기본값이며, 기존의 모든 사용자용 설치는 시스템 전체 설치로 유지됩니다. [Windows](#for-windows)를 참조하세요.

Windows 11에서는 정밀 터치패드의 핀치 제스처로 타임라인, 그래프 편집기, 노드 그래프, 미리 보기, 패스 편집기, **무음 기준 자동 분할** 파형을 확대/축소할 수 있어 macOS 트랙패드와 동작이 같아졌습니다. 창의 다른 곳에서는 핀치해도 더 이상 `Ctrl` + 휠이 동작하지 않습니다(의도치 않게 숫자가 바뀌거나 목록이 스크롤되는 일을 막기 위해서입니다). Windows 10에서는 핀치가 여전히 `Ctrl` + 휠로 동작합니다.

AI 코딩 에이전트를 사용한다면 업데이트한 후 [Beutl 연동을 다시 설치](../advanced/ai-agents.md)하세요.

## 출처 {/* #source */}

- [`FlatpakUpdater.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/FlatpakUpdater.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/AppUpdateController.cs) / [`StartupNotificationService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupNotificationService.cs)
- [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs)
- [`release.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/release.yml)
- [`build-debian-package.yml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/.github/workflows/build-debian-package.yml)
- [`build-flatpak-package.yml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/.github/workflows/build-flatpak-package.yml)
- [`Build.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/nukebuild/Build.cs)
- [`global.json`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/global.json)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/AppUpdateController.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Configuration/UpdateConfig.cs) / [`InformationPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/SettingsPages/InformationPage.axaml)
- [`BitmapColorSpaceMapping.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Engine/Media/BitmapColorSpaceMapping.cs)
- [`CheckForUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForUpdatesTask.cs) / [`AppUpdateController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/AppUpdateController.cs) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`UpdateDownloadCache.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/UpdateDownloadCache.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Core/Serialization/FileFormat.cs) / [`ProxyStoreIndex.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Media/Proxy/ProxyStoreIndex.cs) / [`UpdateConfig.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Configuration/UpdateConfig.cs)
- [`LayerEffect.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/LayerEffect.cs) / [`Clipping.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Engine/Graphics/FilterEffects/Clipping.cs)
- [`beutl-setup.iss`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/nukebuild/beutl-setup.iss) / [`UpdateDialogViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/ViewModels/Dialogs/UpdateDialogViewModel.cs) / [`DebianPackageInstaller.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl/Services/DebianPackageInstaller.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Core/Serialization/FileFormat.cs) / [`ElementTransitions.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.ProjectSystem/ProjectSystem/ElementTransitions.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Core/Serialization/FileFormat.cs)
- [`net.beditor.Beutl.yml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/packages/flatpak/net.beditor.Beutl.yml)


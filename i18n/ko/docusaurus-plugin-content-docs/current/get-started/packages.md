---
title: 소재와 템플릿
description: 패키지 스토어에서 소재, 오브젝트 템플릿, 확장 기능을 설치하고 관리합니다.
sidebar_position: 10
---

패키지 스토어는 **확장**, **소재**, **템플릿**을 배포합니다. 패키지 하나에 소재와 템플릿이 함께 들어 있을 수도 있습니다.

## 패키지 설치 {/* #install-a-package */}

1. 메뉴 모음에서 **보기 → 확장**을 선택해 **확장** 창을 엽니다(제거된 **도구** 메뉴를 대신합니다).
2. **홈**에서 위쪽의 **확장**, **소재**, **템플릿** 탭 중 하나를 선택합니다.
3. 패키지 카드를 클릭하여 세부 정보 페이지를 엽니다.
4. 헤더 버튼 아래의 버전 선택기에서 릴리스를 선택하고 **설치**를 클릭합니다.

세부 정보 페이지는 단일 열 레이아웃입니다. 설치/업데이트/제거 버튼과 버전 선택기가 있는 헤더, 스크린샷(있는 경우), 설명, 선택한 버전의 릴리스 노트, 이름, 버전, 웹사이트, 태그를 보여 주는 **정보** 목록이 차례로 표시됩니다. 설치된 패키지에는 업데이트 버튼과 제거 버튼도 표시됩니다.

**라이브러리** 보기는 설치된 항목을 **패키지** 탭과 **로컬 패키지** 탭으로 정리하며, 탭 모음에 **업데이트 확인**이 있습니다.

이름으로 검색하려면 창의 오른쪽 위에 있는 검색 상자를 사용하세요. **`Ctrl + F`**(macOS에서는 **`Cmd + F`**)를 누르면 검색을 실행하기 전까지 현재 페이지를 벗어나지 않고 검색 상자에 포커스가 이동하며 입력된 텍스트가 선택됩니다.

## 설치된 파일 사용 {/* #use-the-installed-files */}

[파일](../reference/tool-tabs/file-browser.md) 탭을 열고 고정된 **소재** 또는 **템플릿** 폴더를 선택합니다. 설치된 소재와 오브젝트 템플릿은 패키지별로 묶입니다. 각 패키지에는 전용 폴더가 있으며, 파일 탭은 이 폴더를 스토어가 패키지에 붙인 이름으로, 앱의 언어에 맞춰 표시합니다. 디스크에서는 폴더가 패키지 ID를 그대로 유지하며, Beutl이 스토어에서 패키지 이름을 알아낼 때까지는 파일 탭에도 패키지 ID가 표시됩니다. 타임라인의 [템플릿에서 추가](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) 같은 템플릿 메뉴도 이 폴더를 기준으로 템플릿을 묶습니다.

지원되는 미디어 파일이나 오브젝트 템플릿을 타임라인으로 바로 끌어다 놓을 수 있습니다. 오브젝트 템플릿은 파일 브라우저에서 미리 보기 썸네일을 표시할 수 있습니다.

## 예약된 변경 {/* #scheduled-changes */}

일부 설치, 업데이트, 제거 작업은 Beutl이 실행 중일 때는 끝낼 수 없어 종료할 때 적용되도록 대기열에 들어갑니다. 변경이 대기 중이면 **라이브러리**의 패키지 행과 세부 정보 페이지의 **취소** 위에 **다시 시작**이 표시됩니다.

- **다시 시작**을 클릭하면 작업을 저장하고 **종료**와 똑같이 Beutl을 닫습니다. 그러면 패키지 도구가 대기 중인 모든 변경을 적용하고 필요 없는 패키지를 자동으로 정리하며(패키지가 라이선스 동의를 요구할 때만 일시 중지), 마지막에 **닫기**와 함께 **Beutl 시작**이 표시됩니다.
- Beutl을 일반적으로 닫으면 패키지 도구가 열리고 **시작**을 클릭할 때까지 기다립니다.

대기 중인 변경은 세션이 바뀌어도 유지됩니다. 예약된 변경을 취소하려면 행의 **…** 메뉴나 패키지 세부 정보 페이지에서 **취소**를 선택하세요.

## 확장 기능 업데이트 {/* #updating-extensions */}

스토어에서 설치한 확장 기능은 기본적으로 자동으로 업데이트됩니다. Beutl이 백그라운드에서 업데이트를 다운로드하고, 다음에 실행할 때 프로젝트를 열기 전에 적용합니다. 알림만 받거나 Beutl을 업데이트할 때만 확장 기능을 함께 업데이트하도록 바꾸려면 **설정 → 확장**의 [업데이트 시점](../settings/extension.md#update-timing)을 조정하세요.

업데이트 알림은 설치된 Beutl 버전과 호환되는 최신 릴리스를 대상으로 하며 세부 정보 페이지에서도 처음에 그 릴리스가 선택됩니다. 다만 세부 정보 페이지의 **업데이트** 버튼은 선택한 호환 릴리스로 업데이트합니다. 더 새로운 릴리스가 다른 Beutl 버전만 대상으로 하는 패키지에는 업데이트가 표시되지 않습니다.

## 확장 기능 호환성 {/* #extension-compatibility */}

설치된 Beutl 버전에 없는 API에 의존하는 확장 기능은 불러오거나 설치하거나 업데이트할 수 없습니다. 오류 알림에서 **자세한 정보**를 클릭하면 영향을 받는 패키지와 호환성 보고서를 볼 수 있으며, 호환되는 확장 기능 릴리스를 선택하거나 Beutl을 업데이트하세요. 거부된 업데이트는 이전에 설치된 버전을 그대로 둡니다.

호환되지 않는 스토어 패키지에 더 새로운 호환 릴리스가 있는 경우, Beutl은 업데이트 확인이 끝나면 이를 하나의 **패키지 업데이트가 필요합니다.** 경고로 통합합니다. **열기**를 클릭하면 바로 **라이브러리**로 이동해 업데이트를 확인하므로 업데이트 버튼이 준비됩니다. 사용 가능한 업데이트가 없는 패키지와 직접 설치한(side-load) 패키지에는 전체 오류가 계속 표시됩니다.

## 관련 문서 {/* #related-documents */}

- [파일](../reference/tool-tabs/file-browser.md)
- [패키지 게시](../extensions/publish.md)

## 출처 {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (패키지 이름)
- [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`DiscoverPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPage.axaml)
- [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml)
- [`PackageChangesQueue.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Api/Services/PackageChangesQueue.cs)
- [`MainViewModel.Shutdown.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/MainViewModel.Shutdown.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs)
- [`PackageOperationHandler.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/ViewModels/ExtensionsPages/PackageOperationHandler.cs) / [`LibraryPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/LibraryPage.axaml) / [`PackageDetailsPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Pages/ExtensionsPages/DiscoverPages/PackageDetailsPage.axaml)
- [`ResultPage.axaml`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.PackageTools.UI/Views/ResultPage.axaml)
- [`AfterLoadingExtensionsTask.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/StartupTasks/AfterLoadingExtensionsTask.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs)
- [`ExtensionsPage.axaml.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Pages/ExtensionsPage.axaml.cs) / [`Release.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Objects/Release.cs) / [`PackageDetailsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/ExtensionsPages/DiscoverPages/PackageDetailsPageViewModel.cs)
- [`CheckForPackageUpdatesTask.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/Services/StartupTasks/CheckForPackageUpdatesTask.cs) / [`PackageManager.ExtensionUpdates.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Api/Services/PackageManager.ExtensionUpdates.cs)


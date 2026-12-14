---
title: Cài đặt
description: Cách cài đặt và cập nhật Beutl
sidebar_position: 1
---

Trang này giải thích cách cài đặt và cập nhật Beutl.

Trong các lệnh bên dưới, hãy thay `{version}` bằng phiên bản Beutl mà bạn đang cài đặt.

## Yêu cầu hệ thống {/* #system-requirements */}

Beutl hỗ trợ máy tính x64 và ARM64. Trên x64, bộ xử lý của bạn phải hỗ trợ x86-64-v2 (các lệnh CX16, POPCNT, SSE3, SSSE3, SSE4.1 và SSE4.2). Mọi bộ xử lý Intel và AMD vẫn còn được nhà sản xuất hỗ trợ đều có các lệnh này; những bộ xử lý cuối cùng không có chúng đã hết hỗ trợ vào khoảng năm 2013. Vì runtime .NET 11 đi kèm [yêu cầu chúng](https://learn.microsoft.com/dotnet/core/compatibility/jit/11/minimum-hardware-requirements), Beutl 2.0.0-preview.12 trở lên sẽ không khởi động trên các bộ xử lý x64 thiếu x86-64-v2. Yêu cầu đối với ARM64 không thay đổi.

## Dành cho Windows {/* #for-windows */}

Có các bản dựng Windows cho cả x64 và ARM64. Trên thiết bị ARM64, hãy dùng trình cài đặt có `arm64` trong tên tệp.

### Dùng trình cài đặt độc lập (khuyến nghị) {/* #using-the-standalone-installer-recommended */}

1. Tải xuống và chạy `beutl-standalone-setup.exe` (hoặc `beutl-standalone-arm64-setup.exe` trên ARM64).
2. Làm theo hướng dẫn trên màn hình để hoàn tất cài đặt.
3. Khởi chạy `Beutl.exe`.

Trình cài đặt hỏi ai sẽ được dùng Beutl:

- **Chỉ cài cho tôi** (khuyến nghị): Không cần quyền quản trị và cài vào `%LOCALAPPDATA%\Programs\Beutl`.
- **Cài cho mọi người dùng**: Cần quyền quản trị và cài vào `Program Files`.

Nếu Beutl đã được cài, trình cài đặt giữ nguyên phạm vi cài đặt hiện có mà không hỏi lại.

Mọi gói phát hành đều đi kèm runtime .NET. Các trình cài đặt nhẹ và bản lưu trữ phụ thuộc framework không còn được phân phối nữa; nếu bạn đang cập nhật từ một bản cài đặt Windows nhẹ hoặc portable cũ hơn, hãy tải trình cài đặt độc lập.

## Dành cho Debian và Ubuntu {/* #for-debian-and-ubuntu */}

Gói Debian hỗ trợ Ubuntu 22.04, 24.04 và 26.04, cũng như Debian 12 và 13.

### Cài đặt từ gói Debian {/* #installing-from-debian-package */}

1. Tải xuống `beutl_{version}_amd64.deb` cho x64 hoặc `beutl_{version}_arm64.deb` cho ARM64. Hãy chỉnh tên tệp trong lệnh bên dưới cho khớp với tệp bạn đã tải.
2. Chạy các lệnh sau:
```sh
sudo apt update
sudo apt install ./beutl_{version}_amd64.deb
```
3. Việc cài đặt đã hoàn tất.

### Cài đặt thủ công {/* #manual-installation */}

1. Tải xuống và giải nén `Beutl-linux-x64-standalone-{version}.zip` hoặc `Beutl-linux-arm64-standalone-{version}.zip` theo kiến trúc của bạn.
2. Dùng `chmod` để cấp quyền thực thi cho `Beutl`, `Beutl.ExceptionHandler`, `Beutl.PackageTools.UI`, `Beutl.FFmpegWorker` và `Beutl.AgentToolkit.Mcp`.
3. Khởi chạy `Beutl`.

## Dành cho Linux (Flatpak) {/* #for-linux-flatpak */}

Flatpak cho phép bạn cài Beutl trên bất kỳ bản phân phối Linux nào mà không phụ thuộc vào gói riêng của bản phân phối.

:::note
Yêu cầu `flatpak` với remote Flathub đã được cấu hình. Ở lần cài đặt đầu tiên, gói sẽ tải runtime `org.gnome.Platform` 51 từ Flathub.
:::

1. Tải xuống `Beutl-{version}.flatpak` cho x64 hoặc `Beutl-arm64-{version}.flatpak` cho ARM64 từ trang phát hành. Hãy chỉnh tên tệp trong lệnh bên dưới cho khớp với tệp bạn đã tải.
2. Cài đặt gói cho người dùng hiện tại:
```sh
flatpak install --user Beutl-{version}.flatpak
```
3. Khởi chạy Beutl:
```sh
flatpak run net.beditor.Beutl
```

Sau khi cài đặt, Beutl cũng xuất hiện trong menu ứng dụng của môi trường desktop của bạn.

### Cập nhật bản cài đặt Flatpak {/* #updating-a-flatpak-installation */}

Trình cập nhật tích hợp của Beutl tải gói Flatpak mới và cài nó vào bản cài đặt người dùng hoặc hệ thống hiện có của bạn cho kiến trúc hiện tại. Giống các bản cập nhật khác (xem [Cập nhật Beutl](#updating-beutl)), gói được tải ở chế độ nền, và việc cài đặt chờ bạn xác nhận: hãy nhấp **Cài đặt** trong thông báo sẵn sàng hoặc trong hộp thoại cập nhật. Chọn **Để sau** sẽ giữ gói đã tải cho đến khi bạn thoát Beutl, cho phép bạn cài sau từ hộp thoại cập nhật (truy cập qua cửa sổ bật lên [Trạng thái](../reference/index.md#application-status)). Khi bản cập nhật hoàn tất, hãy khởi động lại Beutl để dùng phiên bản mới. Bản cập nhật lên preview.20 cũng tải runtime GNOME 51 một lần (khoảng 166 MB), trừ khi nó đã được cài.

Các bản cài đặt toàn hệ thống (mặc định của `flatpak install` và GNOME Software) yêu cầu quyền quản trị. Sau khi bạn nhấp **Cài đặt**, môi trường desktop sẽ nhắc nhập mật khẩu một lần. Nếu bạn hủy hoặc xác thực không thành công, hãy nhấp **Thử lại**, hoặc mở **Ghi chú phát hành** để tải và cài bản cập nhật thủ công.

## Dành cho macOS {/* #for-macos */}

1. Tải xuống `Beutl.osx_arm64.app.zip` (Apple Silicon) hoặc `Beutl.osx_x64.app.zip` (Intel).
2. Nhấp đúp vào tệp lưu trữ đã tải để giải nén.
3. Nhấp đúp vào `Beutl.app` để khởi chạy Beutl.

## Cập nhật Beutl {/* #updating-beutl */}

Khi Beutl phát hiện phiên bản mới lúc khởi động, nó tải bản cập nhật ở chế độ nền để bạn tiếp tục chỉnh sửa. Một thông báo ngắn **Đang tải bản cập nhật** (kèm liên kết **Ghi chú phát hành**) xuất hiện, và nút [Trạng thái](../reference/index.md#application-status) trên thanh tiêu đề hiển thị tiến độ tải xuống. Các bản cập nhật bắt buộc cũng được tải theo cách này, với dòng **Cần nâng cấp để tiếp tục sử dụng** được thêm vào thông báo.

Nếu bạn muốn tự phê duyệt việc tải xuống, hãy tắt **Tự động tải bản cập nhật** ở trang **Thông tin** trong Cài đặt. Khi đó Beutl sẽ hiển thị thông báo với các nút **Tải xuống** và **Ghi chú phát hành**. Khi có nhiều phiên bản Beutl đang chạy, chỉ một phiên bản tự động tải còn các phiên bản khác hiển thị nút **Tải xuống**. Bạn có thể mở hộp thoại cập nhật từ cửa sổ bật lên Trạng thái bất cứ lúc nào; nhấp **Chạy nền** để ẩn nó, hoặc nhấn `Esc` để hủy bản cập nhật.

Khi bản cập nhật sẵn sàng, một thông báo hiển thị phiên bản cùng các tùy chọn sau:

- **Khởi động lại và cập nhật**: Đóng Beutl, cài bản cập nhật và khởi chạy lại Beutl. Trên Windows, trình cài đặt chạy im lặng không có trình hướng dẫn và chỉ hiển thị tiến độ và lỗi. Với gói Debian, tùy chọn này xuất hiện dưới tên **Bắt đầu trình cài đặt**: Beutl đóng và cài bản cập nhật qua `apt` trong terminal (nhắc nhập mật khẩu của bạn), sau đó bạn có thể khởi chạy lại Beutl.
- **Cập nhật khi thoát**: Cài bản cập nhật sau khi bạn lưu công việc và thoát Beutl, để Beutl ở trạng thái đóng.
- **Ghi chú phát hành**: Mở trang phát hành trong khi vẫn giữ thông báo hiển thị.

Các bản cài đặt Flatpak hiển thị **Cài đặt** và **Ghi chú phát hành** thay thế. Xem [Cập nhật bản cài đặt Flatpak](#updating-a-flatpak-installation).

Nếu các tiện ích mở rộng đã cài đang được cập nhật cùng Beutl, thông báo kèm theo số lượng, chẳng hạn **Có kèm cập nhật tiện ích mở rộng (2)**. Xem [Thời điểm cập nhật](../settings/extension.md#update-timing).

Nếu bạn hoãn một bản cập nhật, Beutl dùng lại tệp đã lưu trong bộ nhớ đệm sau khi khởi động lại thay vì tải lại (các gói Flatpak thì được tải lại). Nếu việc tải hoặc chuẩn bị bản cập nhật không thành công, cả thông báo và hộp thoại đều hiển thị **Thử lại** cùng bước đã thất bại.

Lần đầu tiên bạn khởi chạy một phiên bản mới phát hành, một thông báo đưa ra nút **Ghi chú phát hành** để mở trang phát hành của phiên bản đó.

## Trước khi cập nhật {/* #before-updating */}

**Các dự án được lưu trong 2.0.0-preview.16 yêu cầu 2.0.0-preview.15 trở lên.** Nếu bạn có thể cần quay lại preview.14 trở xuống, hãy sao lưu toàn bộ thư mục dự án trước khi lưu trong preview.16. Xem [Cấu trúc dự án](./project-structure.md#version-compatibility).

**Từ preview.12, các bản dựng x64 yêu cầu bộ xử lý hỗ trợ x86-64-v2.** Xem [Yêu cầu hệ thống](#system-requirements).

Sau khi cập nhật lên preview.16, hãy kiểm tra những phần của dự án có dùng các tính năng sau:

- **Video**: Video có tốc độ dùng khung hình chính có thể hiển thị các khung hình nguồn hơi khác vì các đường cong tốc độ giờ được tích phân chính xác. Xem [Video](../reference/library/drawables/sources/video.md).
- **Tọa độ cực**: Mặc định đổi kích thước đầu ra, bắt đầu quấn từ phía trên và ánh xạ cạnh trên của nguồn vào vành ngoài. Xem [Tọa độ cực](../reference/library/filter-effects/polar-coordinates.md).
- **Trễ hoạt ảnh**: Thời điểm của `From center` và thứ tự của `Random` có thể khác. Xem [Trễ hoạt ảnh](../reference/library/filter-effects/delay-animation.md).
- **Proxy**: Hãy tạo lại các proxy hiện có sau khi cập nhật từ preview.15. Xem [Proxy](../reference/tool-tabs/proxies.md).

Các dự án hiện có cũng có thể trông khác sau khi cập nhật lên preview.15:

- **Chuyển cảnh giữa các phần tử [Backdrop](../reference/library/drawables/sources/backdrop.md) (chẳng hạn hai lớp điều chỉnh)** giờ hòa trộn các lớp bên dưới chúng. Mỗi bên kết xuất các lớp bên dưới tại dấu thời gian của chính nó, tránh các cú cắt đột ngột ở ranh giới chuyển cảnh. Một Fade giữa hai lớp điều chỉnh giờ đi qua độ trong suốt ở điểm giữa, và các chuyển cảnh chuyển động như Push di chuyển các lớp bên dưới cùng mỗi bên khi **Xóa bộ đệm** tắt. Xem [Chuyển cảnh](../reference/library/transitions/index.md#usage).
- **Chuyển cảnh giữa các nhóm dùng [Portal](../reference/library/portal/portal-object.md)** hòa trộn các lớp bên dưới đã được ghi lại theo cùng cách.
- **SVG trong cọ ảnh và texture 3D** giờ được kết xuất ở mật độ hiển thị và có thể trông sắc nét hơn. Xem [Tệp SVG](../reference/library/drawables/sources/image.md#svg-files).

Khung hình chính và biểu thức giờ hoạt động cùng nhau: thêm khung hình chính vào một thuộc tính có biểu thức sẽ giữ nguyên biểu thức, và thêm biểu thức sẽ giữ nguyên các khung hình chính hiện có. Xem [Biểu thức](./keyframe.md#expressions).

Trên Windows, **Khởi động lại và cập nhật** giờ cài đặt mà không hiển thị trình hướng dẫn cài đặt và tự động khởi chạy lại Beutl (cập nhật *lên* preview.15 vẫn hiển thị trình hướng dẫn vì phiên bản cũ hơn khởi chạy trình cài đặt). Các bản cài đặt mới mặc định cho người dùng hiện tại, còn các bản cài đặt cho mọi người dùng hiện có vẫn ở phạm vi toàn hệ thống. Xem [Dành cho Windows](#for-windows).

Trên Windows 11, cử chỉ chụm của touchpad chính xác giờ thu phóng timeline, Trình chỉnh sửa đồ thị, đồ thị nút, bản xem trước, trình chỉnh sửa đường dẫn và dạng sóng **Tự động tách theo khoảng lặng**, giống hành vi của trackpad macOS. Ở những nơi khác trong cửa sổ, chụm không còn kích hoạt `Ctrl` + cuộn chuột (tránh việc thay đổi số hoặc cuộn danh sách ngoài ý muốn). Trên Windows 10, chụm vẫn hoạt động như `Ctrl` + cuộn chuột.

Nếu bạn dùng một tác nhân lập trình AI, hãy [cài đặt lại tích hợp Beutl của nó](../advanced/ai-agents.md) sau khi cập nhật.

## Nguồn {/* #source */}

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

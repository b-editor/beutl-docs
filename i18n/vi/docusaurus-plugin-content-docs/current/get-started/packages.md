---
title: Tài nguyên và mẫu
description: Cài đặt và quản lý tài nguyên, mẫu đối tượng và tiện ích mở rộng từ cửa hàng gói.
sidebar_position: 10
---

Cửa hàng gói phân phối **Tiện ích mở rộng**, **Tài nguyên** và **Mẫu**. Một gói duy nhất có thể chứa cả tài nguyên lẫn mẫu.

## Cài đặt một gói {/* #install-a-package */}

1. Mở cửa sổ **Tiện ích mở rộng** qua **Xem → Tiện ích mở rộng** trên thanh menu (mục này thay thế menu **Công cụ** đã bị gỡ bỏ).
2. Ở **Trang chủ**, chọn tab **Tiện ích mở rộng**, **Tài nguyên** hoặc **Mẫu** ở phía trên.
3. Nhấp vào thẻ của một gói để mở trang chi tiết.
4. Chọn một bản phát hành từ bộ chọn phiên bản bên dưới các nút ở phần đầu và nhấp **Cài đặt**.

Trang chi tiết dùng bố cục một cột: phần đầu có các nút cài đặt/cập nhật/gỡ cài đặt và bộ chọn phiên bản, tiếp theo là ảnh chụp màn hình (nếu có), phần mô tả, ghi chú phát hành của phiên bản đã chọn, và danh sách **Thông tin** hiển thị tên, các phiên bản, trang web và thẻ. Các gói đã cài cũng có nút cập nhật và gỡ cài đặt.

Chế độ xem **Thư viện** sắp xếp các mục đã cài của bạn vào các tab **Gói** và **Gói cục bộ**, với nút **Kiểm tra cập nhật** trên thanh tab.

Để tìm theo tên, hãy dùng ô tìm kiếm ở góc trên bên phải của cửa sổ. Nhấn **`Ctrl + F`** (**`Cmd + F`** trên macOS) sẽ đưa con trỏ vào ô tìm kiếm và chọn văn bản trong đó mà không rời khỏi trang hiện tại cho đến khi bạn gửi tìm kiếm.

## Dùng các tệp đã cài {/* #use-the-installed-files */}

Mở tab [Tệp](../reference/tool-tabs/file-browser.md) và chọn thư mục **Tài nguyên** hoặc **Mẫu** đã được ghim. Tài nguyên và mẫu đối tượng đã cài được nhóm theo gói: mỗi gói có một thư mục riêng, được tab Tệp hiển thị bằng tên mà cửa hàng đặt cho gói, theo ngôn ngữ của ứng dụng. Trên đĩa, thư mục giữ nguyên ID gói, và tab này cũng hiển thị ID đó cho đến khi Beutl biết được tên của gói từ cửa hàng. Các menu mẫu, chẳng hạn [Thêm từ mẫu](../reference/tool-tabs/timeline.md#saving-clips-as-a-template) của timeline, cũng nhóm các mẫu theo những thư mục này.

Kéo bất kỳ tệp phương tiện hoặc mẫu đối tượng được hỗ trợ nào trực tiếp vào timeline. Các mẫu đối tượng có thể hiển thị hình thu nhỏ xem trước trong trình duyệt tệp.

## Thay đổi đã lên lịch {/* #scheduled-changes */}

Một số thao tác cài đặt, cập nhật hoặc gỡ cài đặt không thể hoàn tất khi Beutl đang chạy và được xếp hàng để thực hiện khi thoát ứng dụng. Trong khi có thay đổi đang xếp hàng, nút **Khởi động lại** xuất hiện trên hàng của gói trong **Thư viện** và phía trên **Hủy** trên trang chi tiết của gói.

- Nhấp **Khởi động lại** sẽ lưu công việc của bạn và đóng Beutl giống như **Thoát**. Sau đó, công cụ gói sẽ áp dụng mọi thay đổi đang xếp hàng và tự động dọn các gói không cần thiết (chỉ tạm dừng khi một gói yêu cầu chấp nhận giấy phép), kết thúc với nút **Khởi động Beutl** bên cạnh **Đóng**.
- Đóng Beutl theo cách thông thường sẽ mở công cụ gói và chờ bạn nhấp **Bắt đầu**.

Các thay đổi đang xếp hàng được giữ lại giữa các phiên. Để hủy một thay đổi đã lên lịch, hãy chọn **Hủy** từ menu **…** của hàng hoặc từ trang chi tiết của gói.

## Cập nhật tiện ích mở rộng {/* #updating-extensions */}

Theo mặc định, các tiện ích mở rộng cài từ cửa hàng được cập nhật tự động: Beutl tải bản cập nhật ở chế độ nền và áp dụng vào lần khởi động tiếp theo trước khi mở bất kỳ dự án nào. Để chuyển sang chỉ thông báo, hoặc chỉ cập nhật tiện ích mở rộng cùng lúc với các bản cập nhật Beutl, hãy điều chỉnh [Thời điểm cập nhật](../settings/extension.md#update-timing) trong **Cài đặt → Tiện ích mở rộng**.

Thông báo cập nhật nhắm đến bản phát hành mới nhất tương thích với phiên bản Beutl của bạn, và trang chi tiết ban đầu chọn bản phát hành đó — trong khi nút **Cập nhật** của trang chi tiết sẽ cập nhật lên bản phát hành tương thích nào bạn chọn. Các gói có bản phát hành mới hơn chỉ nhắm đến phiên bản Beutl khác sẽ không hiển thị bản cập nhật.

## Khả năng tương thích của tiện ích mở rộng {/* #extension-compatibility */}

Các tiện ích mở rộng phụ thuộc vào API không có trong phiên bản Beutl đã cài của bạn sẽ không thể được nạp, cài đặt hoặc cập nhật. Nhấp **Chi tiết** trên thông báo lỗi để xem gói bị ảnh hưởng và báo cáo tương thích, rồi chọn một bản phát hành tiện ích mở rộng tương thích hoặc cập nhật Beutl. Một bản cập nhật bị từ chối sẽ giữ nguyên phiên bản đã cài trước đó.

Nếu các gói cửa hàng không tương thích có bản phát hành tương thích mới hơn, Beutl sẽ gộp chúng thành một cảnh báo duy nhất **Cần cập nhật gói.** khi kiểm tra cập nhật hoàn tất. Nhấp **Mở** sẽ chuyển thẳng đến **Thư viện** và kiểm tra cập nhật để các nút cập nhật sẵn sàng. Các gói không có bản cập nhật khả dụng — cũng như các gói cài thủ công — vẫn hiển thị đầy đủ lỗi.

## Tài liệu liên quan {/* #related-documents */}

- [Tệp](../reference/tool-tabs/file-browser.md)
- [Xuất bản gói](../extensions/publish.md)

## Nguồn {/* #source */}

- [`PackageKind.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageKind.cs)
- [`PackageInstaller.Data.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Api/Services/PackageInstaller.Data.cs)
- [`PackageDisplayNames.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Api/Services/PackageDisplayNames.cs) (tên gói)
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

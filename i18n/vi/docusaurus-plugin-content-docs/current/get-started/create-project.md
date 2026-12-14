---
title: Tạo dự án
description: Cách tạo và quản lý dự án trong Beutl
sidebar_position: 2
---

Để tạo một dự án, hãy chọn **Tệp > Tạo mới > Dự án…** từ thanh menu, hoặc nhấp **Tạo dự án mới** trên màn hình khởi động.

![Menu Tạo dự án mới](_images/2.create-project/menu.png)

![Tạo dự án mới từ màn hình khởi động](_images/2.create-project/start.png)

Hộp thoại **Tạo dự án mới** hiển thị các [mẫu](#templates) ở bên trái, còn tên, vị trí, định dạng và [bố cục dock](#dock-layouts) của dự án ở bên phải.

![Tên và vị trí của dự án](_images/2.create-project/name-location.png)

1. Chọn một mẫu để điền sẵn kích thước, tốc độ khung hình, tần số lấy mẫu và kênh âm thanh.
2. Nhập **Tên** và **Vị trí** cho dự án. Dòng xem trước bên dưới hiển thị đường dẫn thư mục sẽ được tạo.
3. Điều chỉnh **Kích thước**, **Tốc độ khung hình**, **Tần số lấy mẫu** hoặc **Kênh âm thanh** nếu cần. Dùng nút bên cạnh các trường kích thước để hoán đổi chiều rộng và chiều cao.
4. Chọn một **Bố cục dock**.
5. Nhấp **[Tạo mới]** để tạo dự án.

![Tùy chọn](_images/2.create-project/options.png)

Các cài đặt này áp dụng cho cảnh ban đầu của dự án. Mỗi cảnh giữ tốc độ khung hình, tần số lấy mẫu và kênh âm thanh riêng, bạn có thể đổi sau trong [Cài đặt cảnh](../reference/tool-tabs/scene-settings.md). Tần số lấy mẫu điều khiển cả âm thanh xem trước lẫn cài đặt mặc định cho các lượt xuất mới. Với tốc độ khung hình, bạn có thể chọn một giá trị đặt sẵn hoặc nhập một số nguyên dương hay phân số (chẳng hạn `30000/1001`).

**Kênh âm thanh** xác định bố cục loa của cảnh: **Mono**, **Stereo**, **Surround 5.1** hoặc **Surround 7.1**. Xem [Âm thanh đa kênh](./multichannel-audio.md).

Nếu đã cài Git, hãy đánh dấu **Theo dõi lịch sử bằng Git** ở cuối hộp thoại để khởi tạo quản lý phiên bản ngay khi tạo dự án. Xem [Quản lý phiên bản](../reference/tool-tabs/version-control.md).

## Mẫu {/* #templates */}

**Có sẵn** liệt kê các mẫu đi kèm Beutl. Mọi mẫu có sẵn đều mặc định 44100 Hz và **Stereo**.

| Mẫu | Kích thước | Tốc độ khung hình |
|-----|------------|-------------------|
| Ngang Full HD | 1920 × 1080 | 30 |
| Video dọc ngắn | 1080 × 1920 | 30 |
| Vuông | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| Gameplay 60 fps | 1920 × 1080 | 60 |
| Điện ảnh 21:9 | 2560 × 1080 | 24 |

Theo mặc định, hộp thoại chọn mẫu bạn đã dùng lần trước (hoặc **Ngang Full HD** ở lần đầu tiên). Dùng ô **Tìm kiếm** để lọc các mẫu chứa tất cả từ khóa đã nhập; việc so khớp bỏ qua chữ hoa/chữ thường, dạng toàn chiều rộng/nửa chiều rộng và sự khác biệt giữa hiragana/katakana.

**Mẫu của tôi** liệt kê các mẫu tùy chỉnh của bạn. Để lưu một dự án thành mẫu, hãy mở nó và chọn **Tệp > Lưu làm mẫu**. Beutl lưu một gói `.beutl` đặt tên theo dự án vào thư mục `project-templates` bên trong thư mục chính của Beutl (mặc định là `~/.beutl`). Tạo dự án từ một mẫu tùy chỉnh sẽ nhân bản dự án đó với tên mới, nên kích thước, tốc độ khung hình, tần số lấy mẫu và kênh âm thanh của nó được hiển thị ở chế độ chỉ đọc.

Nhấp nút **⋯** trên bất kỳ mẫu tùy chỉnh nào để đổi tên, hiển thị nó trong trình quản lý tệp hoặc xóa nó. Xóa một mẫu sẽ gỡ nó khỏi danh sách ngay lập tức, và bạn có thể khôi phục bằng **Hoàn tác** cho đến khi đóng hộp thoại hoặc đổi tên/xóa một mẫu khác (lúc đó tệp bị xóa vĩnh viễn).

## Bố cục dock {/* #dock-layouts */}

**Bố cục dock** xác định cách sắp xếp các tab trình chỉnh sửa khi dự án mới được mở:

- **Ngang** và **Dọc**: Các bố cục tiêu chuẩn, với [danh sách dự án](#project-list) đóng. Cho đến khi bạn chọn rõ ràng, Beutl chọn **Dọc** nếu chiều cao lớn hơn chiều rộng, và **Ngang** nếu ngược lại.
- **Tác nhân**: Đặt tab Tác nhân ở bên trái, xếp bản xem trước phía trên timeline và mở danh sách dự án bên cạnh trình chỉnh sửa.
- **Bố cục đã lưu**: Các bố cục tùy chỉnh được lưu trong tab [Bố cục dock](../reference/tool-tabs/dock-layout.md) xuất hiện dưới tên đã lưu của chúng. Một bố cục được lưu trong preview.18 trở lên cũng mở hoặc đóng danh sách dự án đúng như lúc bạn lưu.
- **Mẫu**: Xuất hiện và được tự động chọn khi mẫu đã chọn có kèm bố cục đã lưu của riêng nó. Danh sách dự án giữ nguyên như lần dùng gần nhất của bạn.

## Màn hình khởi động và các dự án gần đây {/* #the-start-screen-and-recent-projects */}

Màn hình khởi động có **Tạo dự án mới**, **Mở dự án**, **Clone kho lưu trữ** và **Hướng dẫn**. Bên cạnh đó, **Dự án** liệt kê các dự án gần đây của bạn (mới nhất trước) dưới dạng lưới hình thu nhỏ hoặc danh sách. Chuyển đổi bố cục bằng **Dạng lưới** và **Dạng danh sách**; Beutl ghi nhớ lựa chọn của bạn.

- Nhấp vào một dự án một lần (hoặc nhấn `Enter` trên dự án đã chọn) để mở nó. Nhấp chuột phải sẽ mở menu ngữ cảnh mà không mở dự án.
- Hình thu nhỏ ghi lại khung hình hiển thị khi dự án được đóng lần cuối (hoặc điểm giữa của các phần tử trong cảnh nếu không có gì xuất hiện tại đầu phát). Các dự án chưa được đóng kể từ bản cập nhật này hiển thị một ảnh giữ chỗ. Hình thu nhỏ được lưu trong thư mục `.beutl/thumbnails` của dự án.
- Khi đã đăng nhập Beutl, danh sách cũng hiển thị các kho lưu trữ Beutl của bạn. Các dự án được liên kết với một remote Git của Beutl được gắn nhãn **Bản sao cục bộ**. Các kho lưu trữ chưa có trên máy tính của bạn xuất hiện sau các dự án cục bộ, được gắn nhãn **Đám mây** kèm thời gian cập nhật gần nhất và hình thu nhỏ được đẩy lên gần nhất (hoặc biểu tượng đám mây nếu chưa có). Nhấp vào một mục **Đám mây** sẽ mở hộp thoại **Clone kho lưu trữ** với kho đó được chọn sẵn (xem [Clone một kho lưu trữ](../reference/tool-tabs/version-control.md#cloning-a-repository)).

Để mở các loại tệp khác, hãy chọn **Tệp > Mở > Tệp…**. Để thêm một cảnh vào dự án đang mở, hãy chọn **Tệp > Tạo mới > Cảnh…** hoặc **Cảnh > Tạo mới…** và chỉ định kích thước, tốc độ khung hình, tần số lấy mẫu và kênh âm thanh của nó.

Nhấp chuột phải vào một dự án sẽ có **Mở**, **Đổi tên…**, **Mở trong Finder** (**Mở trong File Explorer** trên Windows, **Mở trong trình quản lý tệp** trên Linux), **Gỡ bỏ** và **Xóa khỏi đĩa…**.

- **Đổi tên…**: Đổi tên dự án. Xem [Đổi tên dự án và cảnh](#renaming).
- **Gỡ bỏ**: Gỡ dự án khỏi danh sách gần đây trong khi giữ nguyên các tệp của nó trên đĩa. Nếu dự án đang được nạp, Beutl lưu các thay đổi của nó và đóng nó trước.
- **Xóa khỏi đĩa…**: Xóa vĩnh viễn dự án. Hộp thoại xác nhận cho biết Beutl sẽ xóa toàn bộ thư mục dự án hay chỉ tệp dự án (khi nằm trong thư mục dùng chung). Nếu dự án đang được nạp, việc xác nhận sẽ đóng nó và bỏ các thay đổi chưa lưu.
- **Xóa kho lưu trữ từ xa…** (trên các kho lưu trữ **Đám mây** và các dự án **Bản sao cục bộ**): Xóa kho lưu trữ khỏi Beutl sau khi bạn xác nhận tên của nó. Mọi bản sao cục bộ vẫn được giữ nguyên trên máy tính của bạn.

Với các kho lưu trữ **Đám mây**, menu ngữ cảnh chỉ có **Clone…** và **Xóa kho lưu trữ từ xa…**.

## Đổi tên dự án và cảnh {/* #renaming */}

Để đổi tên dự án đang mở, hãy chọn **Tệp > Đổi tên dự án…**, hoặc nhấp chuột phải vào tên dự án trên thanh tiêu đề và chọn **Đổi tên…**. **Đổi tên…** trong menu chuột phải của màn hình khởi động và của [danh sách dự án](#project-list) sẽ đổi tên bất kỳ dự án nào trong danh sách có trên máy tính của bạn; các kho lưu trữ **Đám mây** không thể đổi tên ở đó.

Hộp thoại hiển thị đường dẫn mà dự án sẽ có. Khi dự án nằm trong một thư mục riêng cùng tên, chẳng hạn `MyProject/MyProject.bep`, thư mục và tệp dự án được đổi tên cùng lúc; nếu không thì chỉ tệp dự án được đổi tên. Các tệp bên cạnh, chẳng hạn [tệp bảng màu](./project-structure.md#palettes-file), hình thu nhỏ trên màn hình khởi động và trạng thái xem, được di chuyển theo, và các danh sách gần đây cũng được cập nhật theo. Một dự án đang được nạp sẽ được lưu, đóng, đổi tên và mở lại. Việc đổi tên bị từ chối khi một lượt xuất, một lần lưu hoặc một thao tác quản lý phiên bản đang dùng các tệp của dự án.

Để đổi tên một cảnh, hãy chọn **Cảnh > Đổi tên cảnh…**, hoặc nhấp vào tên cảnh trên thanh tiêu đề và nhấn nút **Đổi tên** bên cạnh cảnh. Tương tự, một cảnh nằm trong thư mục riêng được đổi tên cùng thư mục của nó, còn nếu không thì chỉ tệp cảnh của nó. Tệp dự án được cập nhật để trỏ đến cảnh đã đổi tên.

## Chuyển đổi giữa các dự án {/* #project-list */}

Mở hoặc tạo một dự án khác không đóng dự án hiện tại của bạn. Nó vẫn được nạp ở nền với các tab, chỉnh sửa chưa lưu và lịch sử hoàn tác được giữ nguyên. Một lượt đang chạy trong tab Tác nhân cũng tiếp tục khi dự án của nó ở nền. Lượt đó dừng khi bạn đóng dự án, mở nó trong cửa sổ khác hoặc đổi tên nó, và luồng trò chuyện ghi chú lý do.

Thanh bên **Dự án** phản chiếu danh sách dự án của màn hình khởi động. Bật/tắt nó bằng nút **Mở rộng danh sách dự án** / **Thu gọn danh sách dự án** trên thanh tiêu đề và nhấp vào bất kỳ dự án nào để chuyển sang đó (các dự án chưa nạp hiển thị mờ). Thanh bên không xuất hiện cùng màn hình khởi động, và trong các cửa sổ hẹp hơn 1024 pixel, nó vẫn ẩn cho đến khi được mở dưới dạng lớp phủ từ thanh tiêu đề.

Kéo cạnh phải của thanh bên để đổi kích thước trong khoảng từ 180 đến 512 pixel. Khi nằm cạnh trình chỉnh sửa, nó dừng ở chỗ trình chỉnh sửa sẽ hẹp hơn 768 pixel. Kéo cạnh xuống dưới 90 pixel sẽ đóng thanh bên, và nút trên thanh tiêu đề mở lại nó ở độ rộng trước đó. Độ rộng áp dụng cho mọi dự án và không được đồng bộ giữa các máy tính. Một [bố cục dock](../reference/tool-tabs/dock-layout.md) cũng có thể mở hoặc đóng thanh bên.

Nhấp chuột phải vào một dự án trong thanh bên sẽ có **Mở**, **Đóng dự án**, **Đổi tên…**, **Mở trong Finder** (**Mở trong File Explorer** trên Windows, **Mở trong trình quản lý tệp** trên Linux), **Sao chép đường dẫn**, **Gỡ khỏi danh sách**, **Xóa khỏi đĩa…** và (với các kho lưu trữ Beutl) **Xóa kho lưu trữ từ xa…**. **Đóng dự án** gỡ dự án khỏi bộ nhớ trong khi giữ nó trong danh sách. Khi **Gỡ tải dự án nhàn rỗi** được bật trong [cài đặt trình chỉnh sửa](../settings/editor.md), Beutl cũng tự động lưu và gỡ tải các dự án ở nền sau một thời gian không hoạt động.

## Làm việc trong nhiều cửa sổ {/* #windows */}

Một Beutl có thể có nhiều cửa sổ, mỗi cửa sổ có dự án riêng, đặt cạnh nhau.

- **Cửa sổ mới**: **Tệp > Cửa sổ mới** (cũng có trong bảng lệnh) mở một cửa sổ với màn hình khởi động bên cạnh cửa sổ hiện tại. Lệnh này không có phím mặc định; hãy gán một phím trong bản đồ phím.
- **Mở trong cửa sổ mới**: Nhấp chuột phải vào một dự án trong thanh bên và chọn **Mở trong cửa sổ mới**. Một dự án mà cửa sổ khác đang hiển thị sẽ đưa cửa sổ đó lên trước. Một dự án của cửa sổ này sẽ được lưu và đóng ở đây trước, rồi mở trong một cửa sổ mới bên cạnh. Mục này bị ẩn với kho lưu trữ chưa được clone, và màn hình khởi động không có thanh bên.
- **Khởi động Beutl lần nữa**: Khởi động Beutl khi nó đang chạy sẽ mở một cửa sổ trong Beutl đang chạy thay vì một tiến trình thứ hai, và một tệp `.bep` được đưa vào khi khởi động sẽ mở trong một cửa sổ. Điều này đúng với cùng một người dùng, thư mục chính Beutl và thư mục cài đặt; một bản dựng phát triển hoặc một `BEUTL_HOME` khác vẫn là tiến trình riêng. Trên macOS, mở lại ứng dụng sẽ kích hoạt ứng dụng đang chạy, nhưng khởi động trực tiếp tệp thực thi từ terminal sẽ bỏ qua điều này và khởi động một tiến trình riêng.
- **Đóng cửa sổ**: **Tệp > Đóng cửa sổ** đóng cửa sổ đang dùng, và đóng cửa sổ cuối cùng sẽ thoát Beutl, kể cả trên macOS. Lệnh dùng `Alt + F4` trên Windows và Linux và không có phím mặc định trên macOS. **Thoát** đóng cùng mọi cửa sổ và giữ `Cmd + Q` trên macOS. Trước preview.19, `Alt + F4` thuộc về **Thoát** trên Windows và Linux; phím do bạn tự gán cho **Thoát** vẫn được giữ. Khi có lượt xuất đang chạy và một trong nhiều cửa sổ bị đóng, câu hỏi hiện là **Dừng xuất và đóng cửa sổ?** với **Dừng và đóng**.
- **Cảnh trong cửa sổ riêng**: **Cảnh > Mở trong cửa sổ riêng**, hoặc nút trên một hàng của danh sách cảnh ở thanh tiêu đề, hiển thị một cảnh khác của cùng dự án trong một cửa sổ riêng bên cạnh cửa sổ chính, để bạn chỉnh sửa cả hai cùng lúc. Cửa sổ chính quay về cảnh mà nó hiển thị trước đó, và lệnh không khả dụng với cảnh cuối cùng mà cửa sổ chính có. Chọn cảnh trong danh sách cảnh, `Ctrl + Tab` hoặc một liên kết đến cảnh sẽ đưa cửa sổ của nó lên trước. Đóng cửa sổ đó sẽ hiển thị lại cảnh trong cửa sổ chính với cùng trình chỉnh sửa và lịch sử hoàn tác. Chuyển cửa sổ chính sang dự án khác sẽ ẩn các cửa sổ cảnh, và chuyển lại sẽ hiển thị chúng lần nữa; gỡ cảnh hoặc đóng dự án sẽ đóng cửa sổ. Lệnh này cũng không có phím mặc định.
- **Cửa sổ được khôi phục**: Beutl ghi nhớ những cảnh nào có cửa sổ, và ở đâu, trong trạng thái xem của dự án (thư mục `.beutl`), và mở lại chúng khi bạn mở dự án. Sau một sự cố, lời nhắc khôi phục đưa ra một hộp kiểm cho dự án của mỗi cửa sổ, và mỗi dự án được khôi phục trong một cửa sổ riêng; các cửa sổ cảnh quay lại như lần dự án đóng gần nhất, vì sự cố không lưu chúng.

## Nguồn {/* #source */}

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (cửa sổ)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs) (gỡ và xóa một dự án đang nạp)
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml) (danh sách **Dự án** trong thanh bên)
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs) (menu **Tệp**)
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs) (mẫu)
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (bố cục dock)
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs) (đổi tên)
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs) (độ rộng của thanh bên) / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs) (bố cục và danh sách dự án)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs) (các kho lưu trữ Beutl trên màn hình khởi động)

---
title: Cấu trúc dự án
description: Giải thích các tệp được tạo trong một dự án Beutl
sidebar_position: 3
---

Khi bạn tạo một dự án có tên `MyProject`, Beutl tạo cấu trúc thư mục sau:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Dữ liệu dự án, cảnh và phần tử đều là JSON. Phương tiện và siêu dữ liệu Git có định dạng riêng của chúng.

## `MyProject.bep` {/* #myprojectbep */}

Tệp dự án ghi lại các cảnh trong dự án.

## `MyProject.palettes.json` {/* #palettes-file */}

[Bảng màu](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) của dự án, tức những bảng được lưu bằng **Lưu trong dự án này**, được giữ trong tệp này nằm cạnh tệp dự án thay vì nằm trong tệp dự án, vì tệp dự án chỉ chứa những gì dự án kết xuất. Beutl tạo tệp khi bảng màu đầu tiên như vậy được lưu và xóa tệp cùng với bảng màu cuối cùng.

## `MyProject.scene` {/* #myprojectscene */}

Tệp cảnh lưu kích thước cảnh, tốc độ khung hình, tần số lấy mẫu, [bố cục loa](./multichannel-audio.md), thời gian, âm lượng chính và các phần tử trên timeline của nó. Mỗi cảnh của một dự án có tốc độ khung hình, tần số lấy mẫu và bố cục loa riêng.

## `*.belm` {/* #belm */}

Mỗi tệp phần tử lưu vị trí trên timeline, thời lượng, lớp, tên và các cài đặt về vẽ, âm thanh và hiệu ứng của phần tử.

## `.beutl` {/* #beutl */}

Beutl lưu trạng thái giao diện cục bộ tại đây, bao gồm bố cục dock và trạng thái xem của trình chỉnh sửa, cũng như hình thu nhỏ mà màn hình khởi động hiển thị cho dự án, trong `.beutl/thumbnails`.

Khi một dự án đóng, Beutl ghi lại cảnh đang được chọn vào `.beutl/view-state/<tên tệp dự án>.config`, và lần sau dự án sẽ mở ở cảnh đó. Nếu không có bản ghi, hoặc dự án không còn cảnh đó, dự án sẽ mở ở cảnh cuối cùng. Bản ghi chỉ được ghi khi dự án đóng, nên sau một sự cố, dự án sẽ mở ở cảnh của lần đóng bình thường gần nhất.

## Tệp Git {/* #git-files */}

Khi [quản lý phiên bản](../reference/tool-tabs/version-control.md) được bật, dự án dùng một kho Git tiêu chuẩn. Kho được tạo cho dự án có thư mục `.git`; một dự án nằm trong một kho có sẵn có thể dùng kho bao quanh đó.

Trạng thái giao diện cục bộ trong `.beutl` bị loại khỏi lịch sử dự án. Xem [Quản lý phiên bản](../reference/tool-tabs/version-control.md) để biết cách ghi lại và khôi phục các phiên bản.

## Tệp bị thay đổi bên ngoài Beutl {/* #changed-on-disk */}

Một chương trình khác, chẳng hạn Git, công cụ đồng bộ hoặc các công cụ riêng của một tác nhân AI, có thể ghi đè tệp cảnh hoặc tệp phần tử trong khi dự án đang mở. Beutl kiểm tra điều này khi dự án được hiển thị lại và trước mỗi lần lưu, kể cả tự động lưu.

- Khi dự án được hiển thị lại và cảnh không có chỉnh sửa chưa lưu, Beutl đọc lại các tệp và thông báo điều đó. Bạn có thể hoàn tác việc này như một bước.
- Khi cảnh có chỉnh sửa chưa lưu, không đọc được các tệp, hoặc thay đổi chạm đến một phần tử đã khóa, cảnh báo **Đã thay đổi trên đĩa** đưa ra các lựa chọn **Đọc lại** và **Ghi đè**. Cảnh báo tương tự xuất hiện thay cho một lần lưu sẽ ghi đè lên thay đổi kia.

Tệp dự án (`.bep`), bao gồm danh sách các cảnh của nó, không được đọc lại.

## Tương thích phiên bản {/* #version-compatibility */}

**Các dự án được lưu trong 2.0.0-preview.17 trở lên yêu cầu 2.0.0-preview.17 trở lên.** Nếu bạn cần mở một dự án trong preview.16 trở xuống, hãy sao lưu toàn bộ thư mục dự án trước khi nâng cấp.

- **preview.20 (tối thiểu: 2.0.0-preview.17)**: Phiên bản tối thiểu không đổi, nên các dự án được lưu trong preview.20 vẫn mở được trong preview.17. Các phiên bản trước preview.20 bỏ qua **Nguồn đường viền** của [Extrusion](../reference/library/3d-objects/extrusion.md) và chỉ đùn hình và văn bản.
- **preview.18 (Tối thiểu: 2.0.0-preview.17)**: Phiên bản tối thiểu không đổi, nên preview.17 mở được các dự án được lưu trong preview.18. Nó bỏ qua các cài đặt vát cạnh và vẽ 2D mới của [Extrusion](../reference/library/3d-objects/extrusion.md), và không thể vẽ một cảnh [hiển thị chính nó](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (tối thiểu: 2.0.0-preview.17)**: Tốc độ khung hình, tần số lấy mẫu và bố cục loa được chuyển từ cấp dự án sang từng cảnh. Phiên bản tối thiểu được nâng lên vì preview.16 trở xuống đọc các giá trị này từ tệp dự án và nếu không sẽ phát mọi cảnh ở 30 fps, 44,1 kHz và stereo. Khi preview.17 mở một dự án cũ, các cảnh chưa có cài đặt riêng sẽ kế thừa giá trị của dự án, và lần lưu đầu tiên sẽ cập nhật các trường phiên bản của tệp dự án.
- **preview.16 (tối thiểu: 2.0.0-preview.15)**: Biểu thức trên các thành phần tách rời giờ có thể tham chiếu `Value` và `ValueAtTime`, vốn sẽ bị preview.14 trở xuống loại bỏ khi lưu. Xem [Tách thành phần](./keyframe.md#separate-components).
- **preview.11 – preview.15 (tối thiểu: 2.0.0-preview.11)**: Các hàng thuộc tính gộp (như Dịch chuyển X và Y) lưu biểu thức của chúng theo một định dạng mới mà các phiên bản cũ sẽ làm mất khi lưu. Các tệp dự án, cảnh và phần tử ghi lại phiên bản tối thiểu cần thiết để các bản dựng cũ từ chối mở chúng, ngay cả khi không dùng biểu thức gộp nào. Xem [Giá trị hiển thị trong một hàng](./keyframe.md#joined-rows).
- **preview.10**: Thứ tự vẽ của hiệu ứng [Đường viền](../reference/library/filter-effects/stroke.md) được chuyển từ `Style` sang **Thứ tự nét viền** của bút. Các giá trị `Style` đã lưu được chuyển đổi khi nạp, nhưng các phiên bản cũ bỏ qua cài đặt mới và vẽ nét viền đè lên nội dung. Vì **Thứ tự nét viền** không thể làm hoạt ảnh, các thuộc tính `Style` có hoạt ảnh sẽ được nạp bằng giá trị cơ sở của chúng.
- **preview.9**: Thời gian của timeline và phương tiện được lưu bên trong dưới dạng số flick nguyên (chuỗi thời gian kiểu cũ được chuyển đổi khi nạp, còn trình chỉnh sửa vẫn hiển thị thời gian dễ đọc). Từ preview.9 đến preview.16, tốc độ khung hình và tần số lấy mẫu được lưu làm cài đặt dự án, giữ nguyên các tốc độ khung hình có phần thập phân dưới dạng số hữu tỷ.

## Tài liệu liên quan {/* #related-documents */}

- [Tạo dự án](./create-project.md)
- [Quản lý phiên bản](../reference/tool-tabs/version-control.md)
- [Khôi phục phần tử bị hỏng](./edit-element.md#recovering-damaged-elements)

## Nguồn {/* #source */}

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

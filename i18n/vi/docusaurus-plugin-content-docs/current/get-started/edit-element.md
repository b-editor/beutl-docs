---
title: Chỉnh sửa phần tử
description: 'Cách thêm hiệu ứng và biến đổi vào phần tử, điều chỉnh thời gian, tách phần tử và khôi phục phần tử bị hỏng'
sidebar_position: 5
---

Trang này giải thích cách chỉnh sửa phần tử trên timeline, bao gồm thêm hiệu ứng và biến đổi, điều chỉnh thời gian, tách, đổi tên, cũng như khôi phục dữ liệu bị thiếu hoặc bị hỏng.

## Kiến thức nền {/* #prerequisite-knowledge */}

Trang này dùng thuật ngữ **đối tượng vẽ**. Xem [Quy trình kết xuất](../advanced/rendering-process.md) để biết chi tiết.

![Trình chỉnh sửa cảnh với một hình chữ nhật được chọn](./_images/editor-overview.png)

## Thêm hiệu ứng {/* #adding-effects */}

Trước tiên, hãy chọn phần tử đích trên timeline để hiển thị các thuộc tính của nó trong trình chỉnh sửa thuộc tính ở bên phải.

Để thêm hiệu ứng trực tiếp vào một đối tượng vẽ, hãy nhấp nút `+` trong **Hiệu ứng bộ lọc** và chọn hiệu ứng bạn muốn thêm.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-in-property-editor.mp4" />

Bạn cũng có thể kéo và thả một hiệu ứng từ Thư viện vào **Hiệu ứng bộ lọc**.

<video controls muted playsInline title="" src="_images/5.edit-element/add-effect-via-library.mp4" />

## Biến đổi {/* #transform */}

Biến đổi cho phép bạn di chuyển, xoay, thay đổi tỷ lệ hoặc làm méo một đối tượng.

Để thêm biến đổi trực tiếp vào một đối tượng vẽ, hãy nhấp nút `+` trong **Biến đổi** và chọn loại biến đổi.

Mỗi đối tượng mới đã có sẵn các biến đổi **Dịch chuyển**, **Xoay** và **Tỷ lệ** để bạn có thể điều chỉnh ngay vị trí, góc xoay và tỷ lệ của nó. Nhấp `+` luôn thêm một biến đổi mới vào cuối thay vì thay thế các biến đổi hiện có. Xem [Biến đổi và hiệu ứng](../reference/tool-tabs/element-property.md#transforms-and-effects).

### Chỉnh sửa biến đổi trên bản xem trước {/* #editing-transforms-on-the-preview */}

Khi công cụ **Di chuyển** của bản xem trước đang bật và quá trình phát đã dừng, Beutl hiển thị các tay cầm biến đổi quanh đối tượng đã chọn để bạn điều chỉnh trực tiếp trên màn hình:

- Kéo **phần giữa** để di chuyển (thêm hoặc cập nhật biến đổi `Translate`).
- Kéo tay cầm ở **góc hoặc cạnh** để đổi kích thước (thêm hoặc cập nhật biến đổi `Scale`).
- Kéo tay cầm **xoay** ngay bên ngoài một góc để xoay (thêm hoặc cập nhật biến đổi `Rotation`).

Khi kéo một tay cầm, biến đổi tương ứng sẽ tự động được thêm nếu đối tượng chưa có. Các biến đổi nằm bên trong một hiệu ứng bộ lọc không thể chỉnh sửa từ bản xem trước. Các tay cầm cũng xuất hiện trên [bản xem trước HDR](../settings/preview.md#hdr-preview). Trên trackpad của macOS, việc bắt dính góc xoay bằng `Shift` có [phản hồi xúc giác](../reference/tool-tabs/timeline.md#trackpad-haptic-feedback).

<video controls muted playsInline title="" src="_images/5.edit-element/add-transform.mp4" />

## Chọn đích tham chiếu {/* #reference-targets */}

Các thuộc tính tham chiếu đến một cảnh, đối tượng vẽ, hiệu ứng, biến đổi hoặc cọ có sẵn sẽ hiển thị bộ chọn đích. Nhấp vào trường đích và chọn một đối tượng tương thích từ danh sách, hoặc nhấp lại vào trường để đóng danh sách mà không thay đổi gì. Tham chiếu cảnh liệt kê mọi cảnh trong dự án, kể cả cảnh bạn đang chỉnh sửa; một cảnh hiển thị chính nó sẽ vẽ [một bản sao của chính nó](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene). Tham chiếu đối tượng liệt kê các đích tương thích trong cảnh hiện tại, và những đích có thể gây tham chiếu vòng sẽ tự động bị loại trừ.

Trường này hiển thị tên của đích được tham chiếu. Để xóa, hãy mở menu ba chấm và chọn **Xóa tham chiếu**. Chọn một đích sẽ liên kết đến đối tượng có sẵn thay vì sao chép nó.

## Đơn vị thuộc tính và trường thời gian {/* #property-units-and-time-fields */}

Khi một thuộc tính có đơn vị, nhãn của nó hiển thị **(%)** cho phần trăm, **(°)** cho độ, hoặc **(×)** cho tỷ số. Các đơn vị này cũng xuất hiện trong trình chỉnh sửa cổng của nút (ví dụ, tỷ lệ 2D dùng phần trăm còn tỷ lệ 3D dùng tỷ số).

Các thuộc tính thời gian vẫn hiển thị và chấp nhận chuỗi thời gian đã định dạng như `00:00:01.500`. Dù preview.9 lưu thời gian phương tiện bên trong dưới dạng số flick nguyên, bạn không cần nhập số flick vào các trường này.

## Chỉnh sửa thời gian của phần tử {/* #editing-element-time */}

Kéo một phần tử hoặc các cạnh của nó trên timeline để thay đổi thời điểm bắt đầu và thời lượng.

Khi kéo, phần tử tự động bắt dính vào cạnh của các phần tử khác, đầu phát, điểm đánh dấu, đầu và cuối cảnh, và các đường lưới BPM khi không có đích bắt dính nào gần hơn. Bật/tắt bắt dính bằng nút **Bắt dính** phía trên tiêu đề các lớp hoặc qua **Bắt dính** trong menu chuột phải ở vùng trống của timeline. Giữ `Alt` khi kéo để tạm tắt bắt dính; giữ `Alt` khi kéo phần thân của phần tử cũng sẽ nhân bản nó. Xem [Đặt, di chuyển và đổi kích thước](../reference/tool-tabs/timeline.md#placing-moving-and-resizing).

<video controls muted playsInline title="" src="_images/5.edit-element/move-element.mp4" />

## Tách phần tử {/* #splitting-elements */}

Để tách một phần tử, hãy nhấp chuột phải vào nó trên timeline và chọn Tách từ menu ngữ cảnh, hoặc nhấn `Ctrl + K` (`Cmd + K` trên macOS) để tách phần tử đã chọn tại khung hình hiện tại.

![Tách phần tử](_images/5.edit-element/split-element.webp)

Để tự động tách một phần tử âm thanh tại các khoảng lặng, hãy nhấp chuột phải vào nó và chọn **Tự động tách theo khoảng lặng…**. Xem [Tự động tách theo khoảng lặng](../reference/tool-tabs/silence-split.md).

## Đổi tên phần tử {/* #renaming-elements */}

Bạn có thể đổi tên và màu của phần tử từ menu chuột phải của nó.

Để đổi tên một phần tử nhanh chóng, hãy nhấn `F2` (`Enter` trên macOS) hoặc nhấp đúp vào phần thân của nó. Lưu ý rằng nhấp đúp vào một chuyển cảnh hoặc ranh giới chung giữa hai phần tử liền kề sẽ thực hiện [thao tác chuyển cảnh](../reference/tool-tabs/transition.md) thay vì đổi tên.

## Liên kết lại phương tiện bị thiếu {/* #relinking-missing-media */}

Nếu một tệp nguồn đã bị di chuyển hoặc không tìm thấy, hãy nhấp **Mở công cụ sửa chữa** trong thông báo về phương tiện bị thiếu. Tab [Liên kết lại phương tiện bị thiếu](../reference/tool-tabs/missing-media.md) cho phép bạn chọn các tệp thay thế, xem xét các kết quả khớp được gợi ý cho những tệp bị thiếu khác, và áp dụng các bản sửa.

## Khôi phục phần tử bị hỏng {/* #recovering-damaged-elements */}

Nếu dữ liệu của một phần tử bị hỏng hoặc cần một tiện ích mở rộng đang bị thiếu, mọi phần không đọc được sẽ xuất hiện dưới dạng các phần tử hoặc đối tượng giữ chỗ. Khi Beutl có thể giữ lại dữ liệu không nhận dạng được một cách an toàn, phần tử vẫn chỉnh sửa được và giữ dữ liệu đó khi lưu, bao gồm các thuộc tính chung được hỗ trợ trên các phần tử giữ chỗ.

Nếu việc lưu có nguy cơ làm mất dữ liệu đã nạp, Beutl bảo vệ tệp gốc bằng cách đặt phần tử ở chế độ chỉ đọc, chỉ cho phép gỡ bỏ hoặc thay thế phần nội dung không đọc được. Hãy khôi phục tiện ích mở rộng đang thiếu hoặc tệp bị hỏng rồi mở lại dự án, hoặc sửa phần nội dung bị ảnh hưởng; phần còn lại của cảnh vẫn chỉnh sửa được.

## Nguồn {/* #source */}

- [`SceneRecovery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.cs)
- [`ReferencePropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/ViewModels/ReferencePropertyEditorViewModel.cs)
- [`ReferencePropertyEditor.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/ReferencePropertyEditor.axaml)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`MediaTimeEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/MediaTimeEditor.cs)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`SceneRecovery.ElementRestore.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/SceneRecovery.ElementRestore.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) (đích bắt dính)

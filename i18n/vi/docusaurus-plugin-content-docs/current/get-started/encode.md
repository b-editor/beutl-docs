---
title: Xuất video
description: Cách xuất một dự án Beutl ra tệp video
sidebar_position: 7
---

:::note
Đang hoàn thiện
:::

Trang này giải thích cách xuất một dự án được tạo trong Beutl ra tệp video.

1. Chọn **Xem > Công cụ > Xuất** để mở tab Xuất.
2. Chọn đường dẫn tệp đích.
3. Chọn một bộ mã hóa và điều chỉnh các cài đặt chi tiết nếu cần.
4. Nhấp nút **Xuất** để bắt đầu xuất.

Trong khi xuất, bạn vẫn có thể tiếp tục chỉnh sửa. Tab Xuất hiển thị tiến độ, thời gian đã trôi qua và còn lại, số khung hình và dung lượng đầu ra, đồng thời nút **Xuất** đổi thành **Hủy** cho đến khi quá trình xuất kết thúc. Xem [Xuất](../reference/tool-tabs/output.md#progress).

Một lượt xuất đang chạy cũng xuất hiện trong **Trạng thái** ở thanh tiêu đề, nơi bạn có thể dừng nó, và nó vẫn tiếp tục khi bạn đóng tab hoặc cảnh của nó. Beutl sẽ hỏi trước khi thoát nếu đang có lượt xuất chạy. Xem [Theo dõi quá trình xuất trên thanh tiêu đề](../reference/tool-tabs/output.md#title-bar).

Nếu một cảnh chứa nội dung 3D không thể kết xuất — ví dụ do không có Vulkan hoặc cảnh 3D cần bộ đệm lớn hơn mức GPU hỗ trợ — thì quá trình xuất sẽ dừng lại kèm lỗi giải thích nguyên nhân, thay vì ghi ra các khung hình thiếu nội dung 3D.

Các cài đặt bộ mã hóa mới kế thừa tốc độ khung hình, tần số lấy mẫu âm thanh và số kênh âm thanh của cảnh, nên các cảnh 5.1 và 7.1 mặc định sẽ [xuất ra các kênh surround](./multichannel-audio.md#export-it). FFmpeg cung cấp bộ chọn codec có thể tìm kiếm và trình chỉnh sửa tùy chọn riêng cho từng codec, và Windows cũng hỗ trợ mã hóa bằng Media Foundation. Xem [Xuất](../reference/tool-tabs/output.md) để biết đầy đủ các tùy chọn và cấu hình sẵn.

## Nguồn {/* #source */}

- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`Scene3DRenderNode.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Engine/Graphics3D/Scene3DRenderNode.cs) (nội dung 3D không thể kết xuất)
- [`MFEncodingExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingExtension.cs)
- [`EncoderOptionsEditor.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Extensions.FFmpeg/PropertyEditors/EncoderOptionsEditor.cs)
- [`CodecPickerViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.FFmpeg/PropertyEditors/CodecPickerViewModel.cs)
- [`AudioEncoderSettings.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Media/Encoding/AudioEncoderSettings.cs)

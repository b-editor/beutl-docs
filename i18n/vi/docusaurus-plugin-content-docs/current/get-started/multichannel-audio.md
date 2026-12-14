---
title: Âm thanh đa kênh
description: Phối âm ở dạng mono, stereo, 5.1 hoặc 7.1, định vị âm thanh bằng panner, gán kênh nguồn và xuất âm thanh surround.
sidebar_position: 11
---

Mỗi cảnh phối âm theo một bố cục loa duy nhất, và các cảnh khác nhau trong cùng một dự án có thể dùng bố cục khác nhau. Stereo là mặc định; một cảnh stereo dùng cài đặt panner mặc định nghe giống hệt như trước khi có hỗ trợ âm thanh đa kênh.

## Chọn bố cục loa {/* #choose-the-speaker-layout */}

| Bố cục | Số kênh | Thứ tự kênh |
|--------|---------|-------------|
| Mono | 1 | C |
| Stereo | 2 | L, R |
| Surround 5.1 | 6 | L, R, C, LFE, Ls, Rs |
| Surround 7.1 | 8 | L, R, C, LFE, Lrs, Rrs, Ls, Rs |

Chọn bố cục ở mục **Kênh âm thanh** khi [tạo dự án](./create-project.md) (cho cảnh ban đầu) hoặc khi tạo cảnh mới. Để đổi sau này, hãy mở [Cài đặt cảnh](../reference/tool-tabs/scene-settings.md), chọn một tùy chọn **Kênh âm thanh** mới và nhấp **Áp dụng**. Thay đổi chỉ áp dụng cho cảnh đó, tạm dừng phát và được ghi lại thành một bước hoàn tác duy nhất cùng với các thay đổi cài đặt cảnh khác.

## Định vị âm thanh bằng panner {/* #place-a-sound-with-the-panner */}

Mỗi âm thanh có một mục **Panner** bên dưới các hiệu ứng âm thanh của nó trong tab [Thuộc tính phần tử](../reference/tool-tabs/element-property.md). Hãy mở rộng mục này để xem sơ đồ loa theo bố cục của cảnh cùng một nút tròn có thể kéo.

- Kéo nút tròn để điều chỉnh đồng thời **Pan** và **Trước / sau** trong một bước hoàn tác. Nhấp đúp vào sơ đồ để đặt lại cả hai về `0`.
- Dùng các trường số bên dưới sơ đồ để nhập giá trị chính xác, khung hình chính và biểu thức. Đặt biểu thức cho **Pan** hoặc **Trước / sau** sẽ vô hiệu hóa việc kéo nút tròn. Khi có khung hình chính, việc kéo sẽ cập nhật khung hình chính tại hoặc sau thời điểm hiện tại.

| Thuộc tính | Phạm vi | Mặc định | Tác dụng |
|------------|---------|----------|----------|
| **Pan** | `-100` đến `100` | `0` | Điều khiển cân bằng trái/phải. Ở `0`, cả hai bên phát ở mức đầy đủ; ở `100`, bên trái im lặng. |
| **Trước / sau** | `0` đến `100` | `0` | Chuyển âm thanh từ các loa trước sang các loa surround với công suất bằng nhau. Trong 7.1, `50` nhắm đến các loa bên và `100` nhắm đến các loa sau. |
| **Giữa** | `0` đến `100` | `0` | Chuyển một phần hình ảnh âm thanh phía trước sang loa giữa (giảm dần khi **Pan** lệch khỏi chính giữa). |
| **LFE** | `0` đến `100` | `0` | Gửi tín hiệu thông thấp 120 Hz của âm thanh đến kênh LFE. |

Các điều khiển panner khả dụng phụ thuộc vào cả bố cục của cảnh lẫn số kênh của âm thanh. Ngay cả khi nhiều âm thanh thuộc cùng một phần tử, mỗi âm thanh vẫn có panner riêng:

| Cảnh | Âm thanh | Khả dụng |
|------|----------|----------|
| Mono | Bất kỳ | Không có (panner không có tác dụng nên các điều khiển của nó bị vô hiệu hóa). |
| Stereo | Bất kỳ | **Pan** |
| 5.1 hoặc 7.1 | 1 hoặc 2 kênh | Cả bốn thuộc tính |
| 5.1 hoặc 7.1 | Từ 3 kênh trở lên, nhóm âm thanh hoặc tham chiếu cảnh | Chỉ **Pan** (các kênh hiện có giữ nguyên vị trí loa ban đầu). |

[Hiệu ứng âm thanh](../reference/library/audio-effects/index.md) được áp dụng sau panner, nên trong các cảnh surround chúng xử lý tất cả các kênh của cảnh. Đầu ra chính giới hạn các mẫu trong thang đầy đủ để độ lợi cao hoặc phản hồi delay 100% không bao giờ vượt quá 0 dBFS.

## Gán kênh nguồn {/* #assign-source-channels */}

Các bộ giải mã có sẵn đọc tất cả các kênh từ một tệp nguồn và giữ nguyên chúng cho đến khi panner ánh xạ chúng sang bố cục của cảnh. Các đối tượng [Âm thanh](../reference/library/sounds/sound.md) còn có một mục **Gán kênh** có thể thu gọn, cho phép bạn định tuyến các kênh nguồn cụ thể — ví dụ, lấy kênh 3 và 4 từ bản ghi camera bốn kênh thành stereo.

1. Chọn một **Định dạng**: **Tự động** (mặc định, giữ các kênh của nguồn), **Mono**, **Stereo**, **5.1 kênh** hoặc **7.1 kênh**.
2. Beutl điền sẵn một ánh xạ mặc định cho định dạng đó (Mono dùng kênh 1; Stereo dùng kênh 1 và 2, hoặc kênh 1 cho cả hai bên với nguồn mono; 5.1 và 7.1 ánh xạ mỗi loa vào kênh tương ứng).
3. Đổi bất kỳ hàng nào để chọn một kênh nguồn khác hoặc **Không có** để im lặng. Các kênh nguồn hiển thị kèm nhãn loa khi có (chẳng hạn `3 (Ls)`), hoặc chỉ là số nếu không. Mỗi thay đổi được ghi lại thành một bước hoàn tác.

Các nguồn bị thiếu hoặc không đọc được chỉ có tùy chọn **Tự động**. Vì mỗi phép gán lưu bố cục kênh của nguồn, việc thay tệp bằng một tệp có cấu hình kênh khác sẽ quay về **Tự động** cho đến khi bạn gán lại — nhờ đó một "kênh 3" đã lưu sẽ không âm thầm đọc nhầm track.

## Phát lại {/* #play-it-back */}

Các cảnh mono và stereo luôn xuất ra dạng stereo. Trên Windows và Linux, chúng phát qua loa trái và phải phía trước của một đầu ra surround.

Việc phát lại các cảnh 5.1 và 7.1 phụ thuộc vào hệ điều hành:

- **Windows** (XAudio2) và **Linux** (OpenAL Soft đi kèm): Xuất trực tiếp khi thiết bị âm thanh hỗ trợ tất cả các loa của cảnh; nếu không, Beutl sẽ downmix xuống bố cục của thiết bị. Trên các thiết bị stereo, việc phát lại dùng cùng cách downmix ITU-R BS.775 như khi xuất stereo (loa giữa và loa surround ở 0.7071, bỏ LFE).
- **macOS**: Dùng `AVSampleBufferAudioRenderer` để truyền toàn bộ bố cục surround cho macOS, cho phép dùng Spatial Audio trên AirPods. Nếu bộ kết xuất không khởi động được trong vòng hai giây, việc phát lại sẽ chuyển sang OpenAL Soft.

Trong các cảnh surround, chế độ xem Đồng hồ đo của tab [Trực quan hóa âm thanh](../reference/tool-tabs/audio-visualizer.md#meter) hiển thị một thanh cho mỗi kênh cùng độ lớn đa kênh theo BS.1770. Dạng sóng trên timeline, [các đối tượng vẽ trực quan hóa âm thanh](../reference/library/drawables/audio-visualizers/index.md) và [bản xem trước trên thiết bị di động](../reference/tool-tabs/mobile-preview.md) dùng bản downmix stereo.

## Xuất âm thanh đa kênh {/* #export-it */}

Dùng **Kênh** trong tab [Xuất](../reference/tool-tabs/output.md#audio-channels) để chọn bố cục xuất ra (mono, stereo, surround 5.1 hoặc surround 7.1). Các lượt xuất mới mặc định theo bố cục của cảnh; chọn một bố cục khác sẽ áp dụng cùng cách downmix như khi phát lại (cho phép, chẳng hạn, xuất một cảnh 5.1 ra stereo).

Một số bộ mã hóa và container giới hạn số kênh được hỗ trợ:

| Bộ mã hóa | Giới hạn |
|-----------|----------|
| FFmpeg | AAC 7.1 không thể ghi vào `.aac` (ADTS) hoặc MPEG-TS. Hãy dùng MP4, MOV hoặc MKV, hoặc chuyển sang codec khác như PCM. |
| AVFoundation | AAC hỗ trợ 1, 2 hoặc 6 kênh. Apple Lossless không hỗ trợ 4 hoặc 8 kênh (7.1) do thứ tự loa khác với Beutl. Hãy dùng Linear PCM hoặc bộ mã hóa FFmpeg cho các số kênh không được hỗ trợ. |
| Media Foundation | AAC hỗ trợ 1, 2 hoặc 6 kênh (6 kênh yêu cầu Windows 10 trở lên). PCM và float hỗ trợ mọi số kênh. |

Nếu một lượt xuất vượt quá các giới hạn này, Beutl sẽ dừng kèm thông báo lỗi thay vì tạo ra tệp có các kênh sai thứ tự.

## Tài liệu liên quan {/* #related-documents */}

- [Tạo dự án](./create-project.md)
- [Cài đặt cảnh](../reference/tool-tabs/scene-settings.md)
- [Xuất](../reference/tool-tabs/output.md)
- [Trực quan hóa âm thanh](../reference/tool-tabs/audio-visualizer.md)
- [Thuộc tính chung](../reference/library/common-properties.md#sound)

## Nguồn {/* #source */}

- [`SpeakerLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Core/SpeakerLayout.cs)
- [`AudioChannelLayout.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelLayout.cs)
- [`AudioChannelMap.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioChannelMap.cs)
- [`PannerNode.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/Graph/Nodes/PannerNode.cs)
- [`AudioPlaybackOutput.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Audio/AudioPlaybackOutput.cs)
- [`SoundPannerViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/SoundPannerProperties/ViewModels/SoundPannerViewModel.cs)
- [`ChannelMapEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/ChannelMapProperties/ViewModels/ChannelMapEditorViewModel.cs)
- [`SceneSettingsService.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor/Services/SceneSettingsService.cs) / [`SceneRateExtensions.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/SceneRateExtensions.cs) / [`CreateNewSceneViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewSceneViewModel.cs)
- [`AVFEncodingController.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensions.AVFoundation/Encoding/AVFEncodingController.cs)
- [`MFEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Extensions.MediaFoundation/Encoding/MFEncodingController.cs)
- [`FFmpegEncodingController.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.FFmpegWorker/Encoding/FFmpegEncodingController.cs)

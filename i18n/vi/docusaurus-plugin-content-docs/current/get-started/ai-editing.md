---
title: Chỉnh sửa với tác nhân AI
description: Thiết lập một tác nhân lập trình AI và chỉnh sửa dự án Beutl bằng ngôn ngữ tự nhiên
sidebar_position: 8
---

Các **tác nhân lập trình AI** như Claude Code và Codex có thể chỉnh sửa trực tiếp các dự án Beutl. Hãy mô tả điều bạn muốn bằng ngôn ngữ thông thường — ví dụ "cho tiêu đề hiện mờ dần" hoặc "thêm vignette vào mọi cảnh quay" — và tác nhân sẽ áp dụng các chỉnh sửa đó vào dự án bạn đang mở. Các thay đổi xuất hiện **trực tiếp trong bản xem trước và timeline**, và mọi chỉnh sửa đều được ghi vào lịch sử hoàn tác nên bạn có thể hoàn nguyên bất cứ lúc nào.

## Điều kiện cần {/* #prerequisites */}

- Một tác nhân lập trình AI đã được cài trên máy tính của bạn (như [Claude Code](https://code.claude.com/docs/) hoặc Codex). Để trò chuyện với nó trong tab Agent của Beutl thay vì dùng terminal, hãy thêm nó làm [nhà cung cấp](../advanced/ai-agents.md#providers).
- Một dự án Beutl. Nếu bạn chưa có, hãy xem [Tạo dự án](./create-project.md).

## 1. Cài đặt tích hợp {/* #1-install-the-integration */}

1. Mở **Cài đặt → Tác nhân AI**.
2. Chọn **Tác nhân** của bạn (hỗ trợ Claude Code, Codex, Cursor, Gemini CLI và nhiều tác nhân khác).
3. Chọn **Phạm vi cài đặt**:
   - **Dự án**: Cài vào một thư mục dự án duy nhất — phù hợp để dùng thử.
   - **Toàn cục (hồ sơ người dùng)**: Làm cho tích hợp có sẵn ở mọi thư mục.
4. Giữ nguyên các **Thành phần** (Skill, Tác nhân phụ, Máy chủ MCP) đã chọn và nhấp **Cài đặt**.

Việc cài đặt sẽ thêm các hướng dẫn chỉnh sửa của Beutl và tự động đăng ký cài đặt kết nối MCP của tác nhân (bằng cách ghi tệp cấu hình hoặc chạy lệnh đăng ký của tác nhân). Nếu không thể tự động đăng ký hoặc việc đăng ký không thành công, hãy làm theo hướng dẫn thủ công hiển thị trên trang.

Nếu bạn nâng cấp từ preview.8, hãy cài đặt lại tích hợp. Kết nối `beutl-live` và token trước đây đã được thay bằng một máy chủ `beutl-agent` duy nhất. Beutl tự động sao lưu mọi tệp skill hoặc tác nhân phụ đã bị chỉnh sửa trước khi ghi đè.

## 2. Chỉnh sửa với tác nhân {/* #2-edit-with-the-agent */}

1. Mở dự án của bạn trong Beutl.
2. Khởi động tác nhân bên trong thư mục dự án (tab [Terminal](../reference/tool-tabs/terminal.md) tích hợp sẵn tự động mở trong thư mục dự án — với Claude Code, hãy chạy `claude`).
3. Mô tả các chỉnh sửa bạn muốn, ví dụ:

```text
Add a dark blue background and a title that fades in over the first second.
```

Tác nhân gọi các công cụ `list_instances` và `list_scenes` của máy chủ `beutl-agent` để tìm các phiên bản Beutl đang chạy cùng các cảnh của chúng, rồi truyền `instanceId` và `sceneId` đã chọn trong mỗi lệnh chỉnh sửa. Nếu bạn đang mở nhiều dự án hoặc nhiều cảnh, hãy cho tác nhân biết cần chỉnh sửa cái nào. Các thay đổi được cập nhật theo thời gian thực trong bản xem trước và timeline.

:::tip
Bật **Theo dõi chỉnh sửa MCP trực tiếp (thử nghiệm)** trong **Cài đặt → Tác nhân AI** để tự động theo dõi các chỉnh sửa của tác nhân trên cảnh đang hoạt động, đầu phát và trình chỉnh sửa thuộc tính. Nếu tác nhân bỏ qua `instanceId`, chỉnh sửa sẽ chạy ở chế độ không giao diện trên các tệp dự án thay vì thay đổi trình chỉnh sửa đang chạy.
:::

## 3. Xem lại kết quả {/* #3-review-the-result */}

- Mọi chỉnh sửa của tác nhân đều được ghi vào **lịch sử hoàn tác** — nhấn `Ctrl + Z` (`Cmd + Z` trên macOS) để hoàn tác mọi thay đổi không mong muốn.
- Dù tác nhân có thể kết xuất ảnh tĩnh và storyboard để kiểm tra công việc của mình, bạn vẫn nên tự phát lại cảnh trước khi [xuất](./encode.md).

## Tìm hiểu thêm {/* #learn-more */}

- [Chỉnh sửa với tác nhân AI (nâng cao)](../advanced/ai-agents.md) — chi tiết kết nối, tự động hóa không giao diện và tham chiếu đầy đủ về công cụ.

## Tài liệu liên quan {/* #related-documents */}

- [Không gian làm việc AI tích hợp](../reference/tool-tabs/ai-workspace.md)

## Nguồn {/* #source */}

- [`AiAgentSettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/SettingsPages/AiAgentSettingsPageViewModel.cs)
- [`LiveInstanceTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.AgentToolkit/Live/LiveInstanceTools.cs)
- [`AgentHostTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentHostTools.cs)
- [`AgentEditFollower.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/AgentHost/AgentEditFollower.cs)

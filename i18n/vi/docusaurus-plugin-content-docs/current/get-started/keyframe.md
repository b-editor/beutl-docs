---
title: Khung hình chính
description: Cách dùng hoạt ảnh khung hình chính trong Beutl
sidebar_position: 6
---

Trong Beutl, bạn có thể tạo hoạt ảnh cho các thuộc tính của đối tượng bằng khung hình chính và biểu thức.

Hướng dẫn này giả định bạn đã quen với khái niệm cơ bản về khung hình chính.

## Chuẩn bị {/* #preparation */}

Để bật hoạt ảnh cho một thuộc tính:

1. Nhấp vào ︙ (dấu ba chấm dọc) bên cạnh thuộc tính bạn muốn tạo hoạt ảnh.
2. Chọn **Sửa hoạt ảnh trong khung nội tuyến** hoặc **Sửa hoạt ảnh**.
3. Hoạt ảnh được bật và biểu tượng ︙ chuyển thành ◇ (hình thoi). Nhấp chuột phải vào biểu tượng ◇ bất cứ lúc nào để mở menu hoạt ảnh.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Thêm/xóa khung hình chính {/* #addingremoving-keyframes */}

Để thêm một khung hình chính tại khung hình hiện tại, hãy nhấp vào biểu tượng ◇. Biểu tượng chuyển thành ◆ để cho biết đã có khung hình chính. Bạn cũng có thể thêm khung hình chính bằng cách kéo và thả một easing từ danh sách easing.

Nhấp lại vào biểu tượng ◆ để xóa khung hình chính.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Di chuyển đến khung hình chính {/* #navigating-to-keyframes */}

Khi hoạt ảnh được bật cho một thuộc tính, các nút điều hướng xuất hiện bên cạnh biểu tượng khung hình chính:

![Trình chỉnh sửa thuộc tính khi hoạt ảnh được bật](_images/6.keyframe/property.png)

Nhấp `<` hoặc `>` để nhảy đến khung hình chính trước hoặc sau.

## Easing {/* #easing */}

![Các easing có sẵn trong Thư viện](../reference/tool-tabs/_images/easings.png)

![Khung hình chính và một đường cong spline trong Trình chỉnh sửa đồ thị](../reference/tool-tabs/_images/graph-editor.png)

Mở trình chỉnh sửa hoạt ảnh từ menu **Sửa hoạt ảnh** để điều chỉnh các đường cong easing. Để đổi easing của một khung hình chính có sẵn, hãy kéo và thả một easing từ danh sách easing lên nó.

Easing mặc định là spline easing, cho phép bạn tinh chỉnh độ tăng tốc và giảm tốc bằng các điểm điều khiển hình tròn màu xanh lục.

Danh sách easing cũng có easing **Giữ**, giữ nguyên một giá trị cho đến khung hình chính tiếp theo (nội suy bậc thang). Hãy dùng nó khi bạn muốn chuyển tức thời giữa các trạng thái mà không có chuyển động ở giữa.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Nếu một điểm điều khiển chồng lên điểm đánh dấu khung hình chính và khó nắm, hãy giữ `Alt` khi kéo để di chuyển điểm điều khiển.
:::

## Tạo hoạt ảnh riêng cho từng thành phần {/* #separate-components */}

Các thuộc tính có nhiều giá trị, chẳng hạn X và Y của một vị trí hoặc các kênh của một màu, mặc định dùng chung một bộ thời điểm khung hình chính và easing. Để cho mỗi giá trị một hoạt ảnh riêng:

1. Nhấp vào ︙ trên thuộc tính. Nếu nó đã có hoạt ảnh, hãy nhấp chuột phải vào ◇ thay vào đó.
2. Nhấp __Tách thành phần__.

Khi đó mỗi thành phần có hàng riêng và menu riêng cho khung hình chính, easing và biểu thức. Các khung hình chính và easing có sẵn được giữ nguyên. Điểm và hình chữ nhật có giá trị tương đối giữ một bộ chọn đơn vị chung, **Tương đối (1 = 100%)** hoặc **Tuyệt đối (px)**.

__Gộp thành phần__ giữ giá trị tại thời điểm hiện tại và xóa các khung hình chính cùng biểu thức của từng thành phần. Hoàn tác sẽ khôi phục chúng.

Trong [Trình chỉnh sửa đồ thị](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components), công tắc ở bên trái nút hẹn giờ của một thuộc tính cũng làm điều tương tự.

## Các giá trị hiển thị trong một hàng {/* #joined-rows */}

Một số giá trị đi liền với nhau được lưu thành các thuộc tính riêng, chẳng hạn X và Y của một Dịch chuyển hoặc Chiều rộng và Chiều cao của một hình. Bảng thuộc tính hiển thị chúng trong một hàng với một ô cho mỗi giá trị, còn khung nội tuyến và [Trình chỉnh sửa đồ thị](../reference/tool-tabs/graph-editor.md) hiển thị chúng thành một làn hoặc một hàng với một kênh cho mỗi giá trị. Mỗi thuộc tính vẫn giữ giá trị, khung hình chính và biểu thức của riêng nó.

- Giá trị bạn nhập sẽ đi vào thuộc tính tương ứng và tuân theo phạm vi của thuộc tính đó.
- Đặt lại và các lệnh khung hình chính của hàng (nút ◇, các nút `<` và `>`, cũng như sửa hoặc xóa hoạt ảnh) tác động lên tất cả các giá trị như một bước hoàn tác.
- Một hàng nhận một biểu thức duy nhất trả về các giá trị cùng lúc, chẳng hạn `new Point(Sin(Time) * 100, 0)` cho một vị trí hoặc `new Size(Sin(Time) * 100, 100)` cho một kích thước. Ba giá trị của Xoay 3D nhận một `System.Numerics.Vector3`, chẳng hạn `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`.
- Trong menu của hàng, **Sao chép đường dẫn thuộc tính** và **Sao chép mã GetProperty** mở một menu con liệt kê từng thuộc tính.

Khi các giá trị khác nhau về thời điểm khung hình chính, easing hoặc đồng hồ, hoặc không dùng chung một biểu thức, chúng sẽ tách rời: bảng thuộc tính liệt kê chúng thành các hàng riêng, chẳng hạn **Chiều rộng** và **Chiều cao**, còn khung nội tuyến và Trình chỉnh sửa đồ thị hiển thị một làn hoặc một hàng cho mỗi giá trị. Chúng sẽ gộp lại khi khớp nhau trở lại. Bạn cũng có thể chọn __Tách thành phần__ từ menu của hàng để hiển thị chúng tách rời; việc này chỉ đổi cách hiển thị và không tạo bước hoàn tác. Để gộp lại, hãy chọn __Gộp thành phần__ từ menu của một trong hai hàng. Mục này khả dụng khi các giá trị có cùng thời điểm khung hình chính và easing và dùng chung một biểu thức hoặc đều không có, và nó giữ nguyên mọi giá trị và khung hình chính. Trong đồ thị nút, mỗi thuộc tính giữ một hàng và một cổng riêng.

| Hàng | Thuộc tính | Đối tượng |
|------|------------|-----------|
| Vị trí | X, Y | Dịch chuyển, phần dịch chuyển của Bản đồ dịch chuyển |
| Tỷ lệ XY | Tỷ lệ X, Tỷ lệ Y | Tỷ lệ, phần tỷ lệ của Bản đồ dịch chuyển |
| Nghiêng | Nghiêng X, Nghiêng Y | Nghiêng |
| Xoay | Xoay X, Xoay Y, Xoay Z | Xoay 3D |
| Tâm | Tâm X, Tâm Y (và Tâm Z) | Xoay 3D, phần tỷ lệ và xoay của Bản đồ dịch chuyển |
| Kích thước | Chiều rộng, Chiều cao | Hình chữ nhật, Hình elip, Hình chữ nhật bo góc, các hình học của chúng, trực quan hóa âm thanh, Mặt phẳng |
| Kích thước bộ phát | Chiều rộng bộ phát, Chiều cao bộ phát | Bộ phát hạt |
| Kích thước kết xuất | Chiều rộng kết xuất, Chiều cao kết xuất | Cảnh 3D |
| Kích thước texture | Chiều rộng texture, Chiều cao texture | Texture từ drawable |
| Bán kính | Bán kính X, Bán kính Y | Giãn nở, Co lại |
| Cường độ | Cường độ X, Cường độ Y | Rung |
| Tần số cơ sở | Tần số cơ sở X, Tần số cơ sở Y | Cọ nhiễu Perlin |

Biểu thức gộp được lưu thành một loại biểu thức mới, đó là lý do các dự án được lưu bởi 2.0.0-preview.11 không mở được trong các phiên bản trước. Xem [Tương thích phiên bản](./project-structure.md#version-compatibility).

## Xóa hoạt ảnh {/* #deleting-animation */}
Để xóa tất cả khung hình chính và tắt hoạt ảnh, hãy nhấp chuột phải vào biểu tượng ◇ và nhấp __Xóa hoạt ảnh__ trong menu.

Trong các cảnh phức tạp, xóa những hoạt ảnh không dùng có thể cải thiện tốc độ kết xuất.

## Biểu thức {/* #expressions */}

Biểu thức tính giá trị của một thuộc tính bằng một dòng C#, chẳng hạn `Sin(Time) * 100`. Để đặt một biểu thức:

1. Nhấp vào ︙ trên thuộc tính. Nếu nó có hoạt ảnh, hãy nhấp chuột phải vào ◇ thay vào đó.
2. Nhấp __Sửa biểu thức…__, nhập biểu thức và xác nhận bằng ✓ hoặc `Ctrl + Enter` (`Cmd + Enter` trên macOS).

Với một thuộc tính không có khung hình chính, ︙ khi đó chuyển thành biểu tượng fx; hãy nhấp vào đó để sửa lại biểu thức. Xác nhận một biểu thức trống sẽ xóa biểu thức, giống như __Xóa biểu thức__ trong menu.

Tab **Trợ giúp** của trình chỉnh sửa liệt kê những gì biểu thức có thể dùng. Trong đó có:

| Tên | Ý nghĩa |
|-----|---------|
| `Value` | Giá trị của thuộc tính khi không có biểu thức: các khung hình chính của nó tại thời điểm hiện tại, hoặc giá trị đã đặt nếu không có khung hình chính |
| `ValueAtTime(time)` | Giá trị tương tự tại một thời điểm khác |
| `Time`, `Start`, `Duration` | Thời gian tính từ lúc phần tử bắt đầu, thời điểm bắt đầu của phần tử và độ dài của nó, tính bằng giây |
| `Progress` | Thời điểm hiện tại đã đi được bao xa trong phần tử, từ `0` đến `1` |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | Giá trị của một thuộc tính khác, ở hiện tại hoặc ở một thời điểm khác. __Sao chép mã GetProperty__ trong menu của thuộc tính sẽ sao chép lời gọi cho nó. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Độ lệch ngẫu nhiên mượt |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | `Value` với một độ lệch ngẫu nhiên mượt trên từng thành phần của nó |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | Các khung hình chính được lặp lại sau khung hình cuối, hoặc trước khung hình đầu. Xem [Lặp khung hình chính](#looping-keyframes). |

Thời gian tính bằng giây từ lúc phần tử bắt đầu, giống như `Time`. `Value + 10` nâng một hoạt ảnh lên 10, và `ValueAtTime(Time - 0.5)` bám theo hoạt ảnh của chính thuộc tính đó chậm nửa giây.

Để liên kết một thuộc tính với thuộc tính khác mà không phải gõ lời gọi, hãy chọn __Liên kết với thuộc tính khác__ trong menu của nó, rồi nhấp vào thuộc tính cần liên kết, kể cả trên phần tử khác. Chỉ chọn được những thuộc tính có cùng kiểu giá trị, và `Esc` sẽ hủy. Beutl đặt biểu thức thành lời gọi `GetProperty` tương ứng; __Xóa biểu thức__ sẽ gỡ liên kết. Mục này xuất hiện khi đang chỉnh sửa một phần tử.

`Wiggle` thay đổi khoảng `frequency` lần mỗi giây và nằm trong khoảng `amplitude` về cả hai phía, nên `Value + Wiggle(2, 10)` làm rung một giá trị tối đa 10 quanh hoạt ảnh của nó. Thêm `octaves`, tối đa 16, sẽ bổ sung chi tiết mịn hơn. Mỗi thuộc tính rung theo cách riêng của nó, và nó rung giống nhau trong bản xem trước lẫn khi xuất. Để nhiều thuộc tính rung cùng nhau, hãy cho chúng cùng một `seed`.

`Wiggle` cho ra một số duy nhất, và các lời gọi có cùng đối số cho cùng một kết quả, nên cộng nó vào cả X lẫn Y chỉ làm vị trí di chuyển dọc theo đường chéo. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` trả về `Value` với một độ lệch riêng trên từng thành phần, nên `WiggleValue(2, 40)` trên một vị trí di chuyển X và Y độc lập, mỗi bên tối đa 40. Nó hoạt động với các số và các giá trị tạo từ số, chẳng hạn vị trí, kích thước, hình chữ nhật và màu, và dừng biểu thức kèm lỗi với các loại giá trị khác. Một màu sẽ rung đỏ, xanh lục và xanh lam tối đa `amplitude` trên thang 0 đến 255 của chúng và giữ nguyên độ mờ đục. Với một số đơn lẻ, `WiggleValue(2, 10)` cho cùng kết quả như `Value + Wiggle(2, 10)`.

Trong một hàng gộp nhiều giá trị, `Value` giữ chúng cùng nhau, chẳng hạn một `Point` cho vị trí, nên `Value + new Point(10, 0)` dịch một vị trí có hoạt ảnh sang phải 10 pixel.

### Khung hình chính và biểu thức cùng lúc {/* #keyframes-and-expressions */}

Một thuộc tính có thể có cả khung hình chính lẫn biểu thức cùng lúc. Thêm khung hình chính vào một thuộc tính có biểu thức sẽ giữ nguyên biểu thức, và khung hình chính đầu tiên nhận giá trị bên dưới nó nên không có gì thay đổi trên màn hình. Đặt biểu thức sẽ giữ nguyên các khung hình chính. Biểu thức quyết định giá trị; hãy viết `Value` trong đó để xây dựng dựa trên các khung hình chính.

Khi đó nút của thuộc tính hiển thị ◇ kèm một huy hiệu fx nhỏ, và chú giải của nó cho biết cả hai đều đã được đặt. Nhấp vào nó vẫn thêm hoặc xóa khung hình chính tại đầu phát, và nhấp chuột phải mở menu. Trong [Trình chỉnh sửa đồ thị](../reference/tool-tabs/graph-editor.md), cây thuộc tính cũng đánh dấu fx cho thuộc tính có biểu thức.

### Lặp khung hình chính {/* #looping-keyframes */}

`LoopOut` lặp lại các khung hình chính của một thuộc tính sau khung hình chính cuối cùng, còn `LoopIn` lặp trước khung hình chính đầu tiên, nên chỉ vài khung hình chính cũng đủ để duy trì chuyển động trong suốt phần tử. Hãy đặt một trong hai làm biểu thức của một thuộc tính có khung hình chính:

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` trả về `Value` cho đến khung hình chính cuối, còn `LoopIn` từ khung hình chính đầu trở đi, nên các khung hình chính được phát nguyên vẹn. `mode` chọn cách hoạt ảnh tiếp tục ra ngoài chúng:

- `LoopMode.Cycle`: phát đi phát lại các khung hình chính.
- `LoopMode.PingPong`: phát chúng xuôi rồi ngược luân phiên.
- `LoopMode.Offset`: phát lại chúng, mỗi lần bắt đầu từ nơi lần trước kết thúc, nên thay đổi được cộng dồn.
- `LoopMode.Continue`: tiếp tục di chuyển với tốc độ và hướng mà hoạt ảnh có tại khung hình chính cuối, hoặc tại khung hình chính đầu với `LoopIn`. Nếu hoạt ảnh giảm dần đến khi dừng tại đó thì giá trị đứng yên.

`keyframes` giới hạn vòng lặp trong bấy nhiêu thời điểm khung hình chính tính từ cuối với `LoopOut`, hoặc từ đầu với `LoopIn`; `0` dùng tất cả. Khi các thành phần được tạo hoạt ảnh riêng, hoặc một hàng gộp nhiều giá trị, thời điểm khung hình chính của tất cả chúng được tính chung. Với ít hơn hai thời điểm khung hình chính, cả hai hàm đều trả về `Value`.

Ví dụ:

- `LoopOut()` lặp lại toàn bộ hoạt ảnh cho đến khi phần tử kết thúc.
- `LoopOut(LoopMode.PingPong)` đung đưa qua lại giữa khung hình chính đầu và cuối.
- `LoopOut(LoopMode.Offset)` trên một góc xoay có khung hình chính từ `0` đến `90` tiếp tục xoay thêm 90 độ mỗi lần.
- `LoopOut(LoopMode.Cycle, 2)` phát các khung hình chính phía trước một lần rồi chỉ lặp lại hai khung hình chính cuối.
- `LoopIn(LoopMode.Continue)` giữ một chuyển động tiếp diễn trước khung hình chính đầu tiên với tốc độ khởi đầu của nó.

`Offset` và `Continue` cộng dồn các giá trị, nên chúng hoạt động với các số và các giá trị tạo từ số, chẳng hạn vị trí, kích thước và màu. Với các loại giá trị khác, như công tắc, chúng dừng biểu thức kèm lỗi, và thuộc tính hiển thị giá trị của nó mà không có biểu thức. `Cycle` và `PingPong` hoạt động với mọi loại giá trị.

### Chỉnh sửa bên dưới một biểu thức {/* #editing-under-an-expression */}

Khi một thuộc tính có biểu thức, trường của nó hiển thị kết quả của biểu thức, và bạn vẫn có thể chỉnh sửa giá trị bên dưới:

- Một giá trị bạn nhập hoặc chọn sẽ thay thế giá trị bên dưới biểu thức: khung hình chính tại đầu phát, hoặc nếu đang ở giữa các khung hình chính thì là khung hình chính kế tiếp, hoặc giá trị đã đặt khi không có khung hình chính. Giữa các khung hình chính, trường hiển thị kết quả tại khung hình chính mà nó chỉnh sửa.
- Nhập vào một ô của điểm, kích thước hoặc hình chữ nhật, hoặc vào một trong các ô R, G và B của bánh xe màu, chỉ thay đổi thành phần đó của giá trị bên dưới biểu thức. Các thành phần khác giữ nguyên giá trị của chúng.
- Kéo một ô sẽ dịch giá trị bên dưới biểu thức đúng bằng lượng bạn kéo. Với `Value + 50` phía trên `100`, trường hiển thị `150`, và kéo nó đến `160` làm giá trị thành `110`.
- Khi bạn nhấp vào một ô để nhập, nó hiển thị giá trị bên dưới biểu thức, và hiển thị lại kết quả khi bạn rời khỏi ô.

Điều này áp dụng cho số, các ô của điểm, kích thước và hình chữ nhật, màu và các bánh xe màu của tab [Chỉnh màu](../reference/tool-tabs/color-grading.md), công tắc, lựa chọn, thời gian, phông chữ và easing. Các trình chỉnh sửa thay đổi một đối tượng, như cọ, bút, biến đổi và danh sách, cùng các trường văn bản, vẫn bị vô hiệu hóa khi đã đặt biểu thức.

## Nguồn {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn` và `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (chỉnh sửa một thành phần bên dưới biểu thức)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)

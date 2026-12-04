---
title: フォント
description: フォントを読み込むディレクトリを設定します
---

フォントを読み込むディレクトリを設定します。

**Windowsの例**
![Windowsでのフォント設定画面の例](_images/font-settings-on-windows.png)

**Linuxの例**
![Linuxでのフォント設定画面の例](_images/font-settings-on-linux.png)

## プロパティエディタでフォントを探す

フォント選択欄では、各フォントに含まれる全言語のファミリー名を対象に検索できます。たとえば UI の言語に関係なく、`Yu Gothic` と `游ゴシック` のどちらでも同じファミリーが見つかります。

検索は大文字・小文字、全角・半角、ひらがな・カタカナを区別しません。空白やハイフンを省いた検索（`notosans` で `Noto Sans` に一致）や、複数語句での絞り込みにも対応しており、一致度の高い候補がピン留めフォントより先に表示されます。

素材パッケージ・プロジェクト・ここで追加したフォルダーのフォントを含め、一覧の各フォント名はそれぞれの書体でプレビューされます。記号フォントでも確認しやすいようツールチップに通常の文字で名前が表示され、長い名前はホバー時や選択時にスクロールします。macOS のドット（`.`）で始まるシステム UI フォントは、ピン留めしていない場合に一覧の末尾に表示されます（検索欄が空のときは、ピン留めしたフォントが常に先頭に並びます）。

## ソース

- [`FontFamilyNames.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilyNames.cs)
- [`FontFamilySearchQuery.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilySearchQuery.cs)
- [`FontFamilyPickerFlyoutViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Controls/PropertyEditors/FontFamilyPickerFlyoutViewModel.cs)

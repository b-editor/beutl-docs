---
title: "ブラウザ"
description: "エディター内でWebサイトを閲覧し、ファイルをダウンロードします。"
sidebar_position: 20
---

# ブラウザ

ドッキング可能なタブでWebサイトを閲覧し、ブックマークを登録したり、プロジェクト用のファイルをダウンロードしたりできます。

## タブの特性

- **デフォルトで開く**: いいえ
- **複数同時に開く**: はい

## 開き方

**表示 → ツール → ブラウザ** を開きます。各タブで異なるページを表示できます。ブラウザーエンジンを利用できない場合は、タブに表示されるランタイムのインストール案内に従ってください。

## ナビゲーションとページ操作

アドレスバーにHTTP/HTTPSのURLまたは検索語を入力します。戻る・進む・再読み込みを利用できます。ページの読み込みに 200 ミリ秒より長くかかると、読み込みが終わるか、停止するか、失敗するまで、タブのヘッダーの地球のアイコンが回転するリングに変わります。背景にあるタブでも同じです。新しいタブの空白ページで **ブックマークを追加** を押すと、URLと名前を登録できます。タブのメニューには新しいタブ、**ページ内検索…**、ズーム、既定のブラウザーで開く、印刷があります。

Web ページを表示しているときは、タブのメニューの **ブックマークを追加** で現在の URL とページタイトルをそのまま登録できます。

ページの `window.open()` と、新しいウィンドウで開くリンクは新しいタブで開きます。このタブは開いたページのオリジンをリファラーとして送るので、直リンクを拒否する素材サイトでも要求が受け付けられます。ページやリンクがリファラーを送らないよう求めているときと、HTTPS のページが HTTP のページを開くときは、リファラーを送りません。表示していないタブはページを保持するので、切り替えて戻っても再読み込みされません（Linux の WPE WebKit を除く）。Linux では Cookie が再起動後も保持されます。

- **`Ctrl + F`**（macOSでは **`Cmd + F`**）: ページ内検索。`Enter`で次の一致、`Shift + Enter`で前の一致に移動し、`Esc`で検索を閉じます。
- **`Ctrl + +` / `Ctrl + -`**（macOSでは **`Cmd`**）: ズーム。**`Ctrl + 0`**（macOSでは **`Cmd + 0`**）で100%に戻します。範囲は50%〜200%です。

## ダウンロード

ダウンロード方法の選択は、アドレスバーの下にポップアップとして開きます。幅は最大 600 ピクセルで中央に表示され、ページが置き換わったり大きさが変わったりすることはありません。エラー、エージェントの通知、ダウンロードの進行状況、ページ内検索のバナーも同じようにポップアップで表示されます。`Esc` か外側のクリックで、ダウンロードを断ったものとして閉じます。別のタブに切り替えたときは断らずに隠れるだけで、元のタブに戻ると再び表示されます。

保存先としてプロジェクト内の `resources/downloads`、共有の **素材** フォルダー、または **その他のフォルダー** を選択できます。**その他のフォルダー** では **参照...** からフォルダーの選択ダイアログを開き、選んだフォルダーがカードに表示されます。タイムラインへの追加や **ダウンロード** ボタンのドラッグでも、そのフォルダーに保存されます。フォルダーを選ばないまま **その他のフォルダー** で確定すると、先にフォルダーの選択ダイアログが開き、キャンセルすると選択は開いたままで何もダウンロードされません。最後に選んだフォルダーは同じ起動中の次のダウンロードでも候補として表示されますが、最初の選択はこれまでどおりプロジェクトまたは共有フォルダーです。効果音やフォント、LUT をまとめた ZIP など、どのファイルも保存できます。例外は、サインインページなどファイルの代わりに返された Web ページだけです。対応する画像・動画・音声ファイルはタイムラインにも追加できます。

**ダウンロード** ボタンはドラッグすることもできます。ドラッグすると選んだフォルダーへのダウンロードが始まり、タイムラインやプレビューにドロップすると、保存が終わったところでその位置にファイルが追加されます。

ダウンロードリンクのクリックなど、ページが要求したダウンロードでは、すぐにダウンロード方法の選択が開きます。ブックマークの編集など別のブラウザーのパネルを開いているときと、拡張機能がファイルを引き受けるとき（後述）は、代わりにバーの通知で待ちます。ダウンロード方法の選択を開いている間にページが送ったファイルは、選択をキャンセルするか閉じた後、通知で待ちます。ファイルのダウンロード中や、通知でファイルが待っている間は、別のダウンロードリンクをクリックしても無視されることがあります。ページが開いたダウンロード方法の選択を 2 回続けてキャンセルすると、ページを再読み込みするまで、そのページのダウンロード要求と、それまでに待っていたファイルを無視します。通知の **ページを再読み込みするまでダウンロード要求を無視** でも同じようになります。ただし、ほかにもファイルが待っているときは、次のファイルに進みます。ページを再読み込みするか通知を閉じるまで、通知に **このページを再読み込みするまでダウンロード要求を無視しています** と表示されます。

Windows と macOS では、タブが保存するすべてのファイルに、表示される前にインターネットからダウンロードした印を付けます。Windows では取得元のアドレスを含む `Zone.Identifier` ストリーム、macOS では `com.apple.quarantine` 属性です。これにより SmartScreen、保護ビュー、Gatekeeper が、Web ブラウザーでダウンロードしたファイルと同じように確認します。FAT など印を保持できないボリュームではファイルに印が付かず、Linux にはこの印がありません。

ページがスクリプトで生成したファイル（`blob:` や `data:` の URL）も同じバーに、ページが付けた名前で表示されます。バーと履歴ではファイルの提供元がそのページとして表示され、ブラウザーエンジンが作成元として別のサイトを示す場合はそのサイトとして表示されます。

macOS では、送信したフォームの応答がファイルだったとき、タブはすでに受け取った応答を保存するので、フォームが再び送信されることはありません。

インストールした拡張機能が、音声合成サイトで生成した音声など、ページが渡すファイルを引き受けて独自の方法で配置することがあります。そのときバーにはファイル名の代わりに拡張機能の説明が表示され、ファイル名はツールチップに移ります。確定するまでは何も追加されません。確定すると、ファイルはダウンロード方法を選ばずにプロジェクトの `resources/downloads` に保存され、拡張機能がシーンに追加します。拡張機能がファイルを取り込まなかったときは、通常どおり 1 つの要素として追加されます。拡張機能にファイルが渡されるのは、シーンとそのプロジェクトが保存されているときだけです。ダウンロード履歴からの再試行では、これまでどおりダウンロード方法を選びます。

タブのメニューの **ファイルをダウンロード…** は、現在のページをダウンロードします。Web ページでは、動画のダウンローダーなど、メディアをダウンロードする拡張機能がインストールされていれば、そのときページが示しているアドレスで、先に拡張機能がページを受け取ります。拡張機能がダウンロードしている間はバーに表示され、そこからキャンセルできます。ページを受け取る拡張機能がないときは、通常どおりダウンロード方法の選択が開きます。

タブのメニューから **ダウンロード履歴** を開くと、ダウンロードしたメディアファイルや各ファイルの保存フォルダーを開く、対応素材を取り込む、再試行する、履歴の項目を削除する操作ができます。ほかのファイルを開くとダウンロードしたプログラムが実行されるおそれがあるため、履歴から開けるのはメディアファイルだけです。生成されたファイルと、Windows と macOS でフォームの応答から保存したファイルは、再試行するとフォームの内容なしでアドレスを要求し直すことになるため、再試行できません。項目の削除ではダウンロード済みファイルは残ります。履歴のファイルは通常のファイルと同じように、タイムラインやプレビュー、ほかのアプリケーションへドラッグできます。

## 検索・プライバシー

タブのメニューの **検索・プライバシー…** またはブラウザーの設定ページを開きます。

| 設定 | 既定値 |
|------|--------|
| 検索エンジン | Google（Bingも選択可能） |
| 検索候補 | オン |
| ダウンロード履歴を記録する | オン |
| 広告をブロック | オフ |
| フィルターリスト | EasyList |
| エージェントのブラウザ操作を許可 | オフ |

広告ブロックにはHTTPSのフィルターURLを1行に1件入力し、**フィルターを更新** を実行します。EasyListに対応しますが、一部のルールに制限があります。1 日以上前にダウンロードしたリストはそのまま使われ、タブを開いたときや広告ブロックを切り替えたときなどフィルターを読み込むタイミングでバックグラウンドで更新されるため、ページの読み込みが更新を待つことはありません。更新に失敗してもキャッシュ済みのルールで引き続きブロックし、次の読み込み時に再試行します。**フィルターを更新** はこれまでどおり即座に更新します。

ローカルのダウンロード履歴やブラウザーのCookieを削除できます。Cookieの削除はWebサイトからのログアウトを伴うため確認が表示され、**ブラウザ** タブを開いている間に利用できます。Linux でも利用できます。

## ブラウザでのエージェント {/* #agents */}

Beutl に接続した [AI エージェント](../../advanced/ai-agents.md#browser-tab)は、ブラウザタブでページを開いて読み、操作できます。たとえば効果音やストック素材を探したり、プロジェクトの `resources/downloads` フォルダーにファイルを保存したりします。タブはあなたのログイン状態を共有しているため、エージェントが初めて使うときに **エージェントのブラウザ操作を許可しますか？** と確認します。

- **許可しない**: 拒否します。
- **今回のみ**: Beutl を閉じるまで許可します。
- **常に許可**: 以後ずっと許可します。

1 回の回答で、すべてのサイトの読み取りと操作の両方に適用されます。ブラウザの設定ページの **エージェントのブラウザ操作を許可** は、どちらかの許可が有効な間はオンになり、オフにすると両方の許可を取り消します。

エージェントがタブで作業している間は、**エージェントがこのタブを操作しています。** と表示され、**停止** ボタンで止められます。停止したあと、エージェントが次にブラウザを使うときは再び確認します。エージェントはほかのタブの後ろにあるタブでも、前面に出さずに作業できます。入力やフォームの記入を行うツールは、エージェントが誤って秘密の値を入力しないよう、パスワード、サインインのコード、支払いカードの欄への入力を拒否します。ただし、意図的に操作するエージェントを防ぐものではありません。エージェントがページで実行するスクリプトはこれらの欄を読み取ったり記入したりでき、ページのスクリーンショットにはカード番号やサインインのコードがそのまま写ります。クリックやキー入力はスクリプトのイベントとして送られるため、一部のサイトでは反応しません。macOS では、エージェントがタブで作業している間も、キーボード入力はエディターに残ります。

エージェントがアップロードなどでページにファイルを渡す前に、タブは **エージェントが（サイト）にファイルを送ることを許可しますか？** と確認し、すべてのファイルのフルパスを表示します。**送る** を押すと、そのサイトにそのファイルだけを渡します。常に許可する方法はありません。プロジェクトの `resources` フォルダーにある画像・動画・音声は、確認なしで渡され、一覧にも表示されません。表示されるファイルと一緒に送られる場合も同じです。

## 関連ドキュメント

- [ファイル](./file-browser.md)
- [素材とテンプレート](../../get-started/packages.md)

## ソース

- [`WebBrowserTabExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/WebBrowserTabExtension.cs)
- [`WebBrowserTabViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/ViewModels/WebBrowserTabViewModel.cs)
- [`WebBrowserTabView.PageTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.PageTools.cs)
- [`WebBrowserTabView.Tools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Tools.cs)
- [`BrowserProfile.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/BrowserProfile.cs)
- [`BrowserSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Pages/SettingsPages/BrowserSettingsPage.axaml)
- [`BrowserMediaDownload.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/WebBrowserTab/BrowserMediaDownload.cs)
- [`BrowserDownloadHistoryItem.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadHistoryItem.cs)
- [`BrowserDownloadProvenance.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/WebBrowserTab/BrowserDownloadProvenance.cs)
- [`BrowserDownloadExtension.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Extensibility/BrowserDownloadExtension.cs) / [`WebBrowserTabView.Downloads.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Downloads.cs)
- [`WebBrowserTabView.Downloads.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Downloads.cs) / [`BrowserDownloadExtension.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensibility/BrowserDownloadExtension.cs)（**ファイルをダウンロード…** と拡張機能）
- [`BrowserDownloadOptionsView.axaml`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadOptionsView.axaml) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx)（**その他のフォルダー**、広告ブロックの更新の説明）
- [`BrowserDownloadNavigation.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/BrowserDownloadNavigation.cs) / [`BrowserDownloadHistoryItem.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadHistoryItem.cs)（macOS でのフォームの応答）
- [`BeutlToolDockable.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dock/BeutlToolDockable.cs)（読み込み中の表示） / [`BrowserMediaDownload.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/BrowserMediaDownload.cs)（リファラーポリシー）
- [`WindowsBrowserDownloadHandler.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/WindowsBrowserDownloadHandler.cs) / [`BrowserProfile.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/BrowserProfile.cs)（Windows でのフォームの応答）
- [`BrowserWebViewRegistry.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/BrowserWebViewRegistry.cs) / [`LinuxWebKitCookies.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/LinuxWebKitCookies.cs)（Cookie の削除）
- [`BrowserDownloadDragBehavior.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadDragBehavior.cs)（ダウンロードのドラッグ）
- [`WebBrowserTabView.Agent.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Agent.cs) / [`BrowserTabAgent.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/BrowserTabAgent.cs) / [`BrowserAgentUpload.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/BrowserAgentUpload.cs) / [`BrowserSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Pages/SettingsPages/BrowserSettingsPage.axaml)（エージェント）

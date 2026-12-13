---
title: スマホからの操作
description: スマホの Beutl アプリから、このコンピューターの Beutl を操作できるようにします。
---

**スマホからの操作** をオンにすると、Beutl アカウントでサインインしたスマホの Beutl アプリから、Beutl Web を介してこのコンピューターの Beutl を操作できます。

:::note

Beutl のモバイルアプリは開発中で、まだ配布していません。このページではデスクトップ側の設定を説明します。

:::

[スマホプレビュー](../reference/tool-tabs/mobile-preview.md)タブとは別の機能です。スマホプレビューは、接続コードを入力したスマホのブラウザーにプレビューを表示します。

## オンにする {/* #turn-on */}

**設定 → アカウント** でサインインし、**スマホからの操作** をオンにします。オンでサインインしている間は Beutl Web との接続を保ち、**スマホからの接続を待っています** と表示します。Beutl Web に接続できないときは自動で再試行します。オフの間は、許可済みのものを含め、すべてのスマホを拒否します。

## スマホを許可する {/* #approve */}

スマホごとに最初の一度だけ承認が必要です。新しいスマホが接続を求めると、**許可** と **拒否** のある通知が表示され、**承認待ち** にも一覧表示されます。自分のスマホで、通知に表示される鍵が一致するときだけ許可してください。**拒否** したスマホは、Beutl を再起動するまで拒否されます。

:::caution

許可したスマホは、リモート操作のすべての操作を実行できます。操作ごとの権限はありません。

:::

**許可したスマホ** には、許可したスマホが一覧表示されます。**解除** するとそのスマホを忘れ、すぐに切断します。

このコンピューターの鍵と許可したスマホの一覧は、Beutl のホームフォルダー（既定では `~/.beutl`）の `remote-control` フォルダーに保存されます。[設定の同期](./settings-sync.md)ではコピーされないため、コンピューターごとにスマホを許可してください。

## ソース

- [`RemoteControlSection.axaml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/Pages/SettingsPages/RemoteControlSection.axaml)
- [`RemoteControlService.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/Services/RemoteControlService.cs)
- [`RemoteDesktopHost.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl.RemoteControl/RemoteDesktopHost.cs)
- [`README.md`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/docs/remote-control/README.md)

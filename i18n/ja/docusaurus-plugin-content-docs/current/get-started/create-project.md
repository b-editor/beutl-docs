---
title: プロジェクトを作成する
description: Beutlでのプロジェクトの作成方法と生成されるファイルについてを説明します
sidebar_position: 2
---

ウィンドウメニューの __ファイル > 新規作成 > プロジェクト…__ または、
![メニュー プロジェクトを新規作成](_images/2.create-project/menu.png)

スタートスクリーンの __プロジェクトを新規作成__ をクリックします。  
![スタートスクリーン プロジェクトを新規作成](_images/2.create-project/start.png)

**プロジェクトを新規作成** ダイアログは 1 ページで、左に[テンプレート](#templates)、右にプロジェクトの名前、場所、形式、[ドックレイアウト](#dock-layouts)が並びます。

![プロジェクトの名前と場所](_images/2.create-project/name-location.png)

1. テンプレートを選びます。サイズ、フレームレート、サンプルレート、音声チャンネルがテンプレートの値になります。
2. プロジェクトの **名前** と **場所** を入力します。その下に、作成されるフォルダーが表示されます。
3. 必要に応じて **サイズ**、**フレームレート**、**サンプルレート**、**音声チャンネル** を変更します。サイズの横のボタンで幅と高さを入れ替えられます。
4. **ドックレイアウト** を選びます。
5. __[新規作成]__ をクリックするとプロジェクトを作成することができます。

![設定](_images/2.create-project/options.png)

これらの値はプロジェクトの最初のシーンの設定になります。フレームレート、サンプルレート、音声チャンネルはシーンごとに持ち、後から[シーン設定](../reference/tool-tabs/scene-settings.md)で変更できます。シーンのサンプルレートは、そのシーンのプレビュー音声と新しい出力設定の既定値に使われます。フレームレートは一覧の候補に加え、正の整数や `30000/1001` のような分数を入力できます。

**音声チャンネル** はシーンのスピーカー配置です。**モノラル**、**ステレオ**、**5.1ch サラウンド**、**7.1ch サラウンド** から選びます。[マルチチャンネル音声](./multichannel-audio.md)を参照してください。

Gitが利用できる場合は、ダイアログ下部の **Git で履歴を記録** をオンにすると、作成時からバージョン管理を開始できます。[バージョン管理](../reference/tool-tabs/version-control.md)を参照してください。

## テンプレート {/* #templates */}

**組み込み** には Beutl に付属するテンプレートが並びます。いずれも 44100 Hz、**ステレオ** です。

| テンプレート | サイズ | フレームレート |
|--------------|--------|----------------|
| 横長 フルHD | 1920 × 1080 | 30 |
| 縦長 ショート | 1080 × 1920 | 30 |
| 正方形 | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| ゲーム実況 60fps | 1920 × 1080 | 60 |
| シネマ 21:9 | 2560 × 1080 | 24 |

ダイアログは、前回プロジェクトを作成したときのテンプレートを選択した状態で開きます。初めてのときは **横長 フルHD** です。**検索** ボックスに入力すると、入力したすべての語を含むテンプレートだけが表示されます。大文字と小文字、全角と半角、ひらがなとカタカナは区別しません。

**マイテンプレート** には自分のテンプレートが並びます。追加するには、プロジェクトを開いて **ファイル > テンプレートとして保存** を選びます。プロジェクトは、プロジェクトファイルの名前を付けた `.beutl` パッケージとして、Beutl のホームフォルダー（既定は `~/.beutl`）の `project-templates` フォルダーに保存されます。自分のテンプレートから作成したプロジェクトは、そのプロジェクトを新しい名前でコピーしたものになるため、サイズ、フレームレート、サンプルレート、音声チャンネルは表示されますが変更できません。

自分のテンプレートの **⋯** ボタンからは、名前の変更、ファイルマネージャーでの表示、削除ができます。削除したテンプレートはすぐに一覧から消え、**元に戻す** で戻せます。ファイルは、ダイアログを閉じたときか、ほかのテンプレートを削除または名前を変更したときに削除されます。

## ドックレイアウト {/* #dock-layouts */}

**ドックレイアウト** では、新しいプロジェクトを開いたときのエディターのタブの配置を選びます。

- **横長** と **縦長** は標準の配置です。どちらかを選ぶまでは、サイズに合わせて選ばれます。高さが幅より大きいときは **縦長**、それ以外は **横長** です。
- **エージェント** は、左にエージェントタブ、プレビューの下にタイムラインを置き、エディターの横にプロジェクトの一覧を開きます。
- [ドックレイアウト](../reference/tool-tabs/dock-layout.md)タブで保存したレイアウトが、その名前で続きます。
- **テンプレート** は、選んだテンプレートが独自の配置を持つときに現れ、そのテンプレートと一緒に選ばれます。

## スタート画面と最近使ったプロジェクト

スタート画面には **プロジェクトを新規作成**、**プロジェクトを開く**、**リポジトリからクローン**、**チュートリアル** があります。その横の **プロジェクト** には、開いたプロジェクトが最近開いた順に、サムネイルのグリッドまたはリストで表示されます。**グリッド表示** と **リスト表示** のボタンで切り替えられ、選んだ表示は記憶されます。

- プロジェクトを 1 回クリックすると開き、`Enter` で選択中のプロジェクトを開きます。右クリックではメニューだけが開きます。
- サムネイルは、プロジェクトを最後に閉じたときに画面に表示されていたフレームです。再生位置に何も表示されていなかったときは、シーンの要素の中ほどのフレームを使います。更新後にまだ閉じていないプロジェクトはプレースホルダーを表示します。サムネイルはプロジェクトの `.beutl/thumbnails` フォルダーに保存されます。
- Beutlにサインインしている間は、一覧にBeutlリポジトリも表示されます。Gitのリモートがそのいずれかであるプロジェクトには **ローカルコピー** と表示されます。このコンピューターにないリポジトリは、プロジェクトの後に **クラウド** と最終更新からの時間付きで表示されます。開くと、そのリポジトリを選択した状態で **リポジトリからクローン** ダイアログが開きます。[リポジトリをクローンする](../reference/tool-tabs/version-control.md#cloning-a-repository)を参照してください。Beutlからの最後のプッシュでアップロードされたサムネイルが表示され、ない場合はクラウドの絵が表示されます。

ほかの種類のファイルを開くには **ファイル > 開く > ファイル…** を使います。シーンを作成するには **ファイル > 新規作成 > シーン…** または **シーン > 新規作成…** を使います。ダイアログで新しいシーンのサイズ、フレームレート、サンプルレート、音声チャンネルを指定します。新しいシーンを作るには、プロジェクトを開いている必要があります。

プロジェクトを右クリックすると、**開く**、**Finderで開く**（Windows では **エクスプローラーで開く**、Linux では **ファイルマネージャーで開く**）、**削除**、**ディスクから完全に削除…** を選べます。**ディスクから完全に削除…** を選ぶと、ファイルを完全に削除できます。確認ダイアログには、専用のプロジェクトフォルダーとその内容を削除するのか、共有場所にあるプロジェクトファイルだけを削除するのかが表示されます。読み込まれたままのプロジェクトは、確認後に閉じられ、保存していない変更は破棄されます。**クラウド** のリポジトリのメニューには **クローン…** と **リモートリポジトリを削除…** だけがあります。

**削除** は最近の一覧から項目を取り除くだけで、ディスク上のファイルは残ります。読み込まれているプロジェクトは、変更を保存してから閉じられます。

**クラウド** のリポジトリや **ローカルコピー** の **リモートリポジトリを削除…** は、名前を確認したうえで Beutl からリポジトリを削除します。ローカルコピーはこのコンピューターに残り、引き続き開けます。

## プロジェクトを切り替える {/* #project-list */}

プロジェクトを開いたり作成したりしても、作業中のプロジェクトは閉じられません。読み込まれたまま残り、戻ったときにはタブ、保存していない編集、取り消しの履歴がそのままです。

サイドバーの **プロジェクト** の一覧には、スタート画面と同じプロジェクトが表示されます。タイトルバーの **プロジェクト一覧を展開** / **プロジェクト一覧を折りたたむ** ボタンで開閉し、プロジェクトをクリックすると切り替わります。読み込まれていないプロジェクトは薄く表示されます。サイドバーはスタート画面の横には表示されません。幅が 1024 ピクセル未満のウィンドウでは隠れ、タイトルバーのボタンでエディターの上に開きます。

一覧のプロジェクトを右クリックすると、**開く**、**プロジェクトを閉じる**、**Finderで開く**（Windows では **エクスプローラーで開く**、Linux では **ファイルマネージャーで開く**）、**パスをコピー**、**一覧から削除**、**ディスクから完全に削除…**、Beutlリポジトリでは **リモートリポジトリを削除…** を選べます。**プロジェクトを閉じる** はプロジェクトをメモリから解放しますが、一覧には残します。[エディターの設定](../settings/editor.md)の **アイドル状態のプロジェクトをアンロード** がオンのときは、バックグラウンドで一定時間なにも実行されていないプロジェクトも、編集内容を保存してからメモリから解放されます。

## ソース

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs)（読み込まれたプロジェクトの削除）
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml)（サイドバーの **プロジェクト** の一覧）
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs)（**ファイル** メニュー）
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs)（テンプレート）
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs)（ドックレイアウト）
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs)（スタート画面のBeutlリポジトリ）

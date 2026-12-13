---
title: プロジェクトを作成する
description: Beutlでのプロジェクトの作成方法と管理方法を説明します
sidebar_position: 2
---

プロジェクトを作成するには、ウィンドウメニューの **ファイル > 新規作成 > プロジェクト…** を選ぶか、スタート画面の **プロジェクトを新規作成** をクリックします。

![メニュー プロジェクトを新規作成](_images/2.create-project/menu.png)

![スタートスクリーン プロジェクトを新規作成](_images/2.create-project/start.png)

**プロジェクトを新規作成** ダイアログでは、左側に[テンプレート](#templates)、右側にプロジェクトの名前・場所・形式・[ドックレイアウト](#dock-layouts)が表示されます。

![プロジェクトの名前と場所](_images/2.create-project/name-location.png)

1. テンプレートを選択します。サイズ、フレームレート、サンプルレート、音声チャンネルが自動的に入力されます。
2. プロジェクトの **名前** と **場所** を入力します。入力欄の下に、作成されるフォルダーのパスが表示されます。
3. 必要に応じて **サイズ**、**フレームレート**、**サンプルレート**、**音声チャンネル** を変更します。サイズの横にあるボタンで幅と高さを入れ替えられます。
4. **ドックレイアウト** を選択します。
5. **[新規作成]** をクリックするとプロジェクトが作成されます。

![設定](_images/2.create-project/options.png)

ここで指定した値は、プロジェクト最初のシーンの設定になります。フレームレート・サンプルレート・音声チャンネルはシーンごとに設定でき、後から[シーン設定](../reference/tool-tabs/scene-settings.md)で変更可能です。シーンのサンプルレートはプレビュー音声および新規出力設定の既定値に使われます。フレームレートは一覧のプリセットのほか、正の整数や `30000/1001` のような分数も入力できます。

**音声チャンネル** では、シーンのスピーカー配置を **モノラル**、**ステレオ**、**5.1ch サラウンド**、**7.1ch サラウンド** から選択します。詳しくは[マルチチャンネル音声](./multichannel-audio.md)を参照してください。

Git が利用できる環境では、ダイアログ下部の **Git で履歴を記録** をオンにすると、作成時からバージョン管理を始められます。詳しくは[バージョン管理](../reference/tool-tabs/version-control.md)を参照してください。

## テンプレート {/* #templates */}

**組み込み** には Beutl に標準付属するテンプレートが並びます。いずれも 44100 Hz・**ステレオ** です。

| テンプレート | サイズ | フレームレート |
|--------------|--------|----------------|
| 横長 フルHD | 1920 × 1080 | 30 |
| 縦長 ショート | 1080 × 1920 | 30 |
| 正方形 | 1080 × 1080 | 30 |
| 4K UHD | 3840 × 2160 | 30 |
| ゲーム実況 60fps | 1920 × 1080 | 60 |
| シネマ 21:9 | 2560 × 1080 | 24 |

ダイアログを開くと、前回使用したテンプレート（初回は **横長 フルHD**）が選択された状態になります。**検索** ボックスでは、入力したすべての語句を含むテンプレートを絞り込めます（大文字・小文字、全角・半角、ひらがな・カタカナは区別しません）。

**マイテンプレート** には、自分で保存したテンプレートが並びます。追加するには、プロジェクトを開いた状態で **ファイル > テンプレートとして保存** を選択します。プロジェクトファイル名の `.beutl` パッケージとして、Beutl のホームフォルダー（既定は `~/.beutl`）配下の `project-templates` に保存されます。マイテンプレートから作成すると元プロジェクトのコピーになるため、サイズ・フレームレート・サンプルレート・音声チャンネルは表示のみで変更できません。

各テンプレートの **⋯** ボタンから、名前の変更、ファイルマネージャーでの表示、削除を行えます。削除したテンプレートは一覧からすぐ消えますが、ダイアログを閉じるか別のテンプレートを削除・改名する前であれば **元に戻す** で復元できます（それ以降にファイルが実際に削除されます）。

## ドックレイアウト {/* #dock-layouts */}

**ドックレイアウト** では、新規プロジェクトを開いたときのエディタータブの配置を選びます。

- **横長** / **縦長**: [プロジェクト一覧](#project-list)を閉じた標準のレイアウトです。手動で選ぶまでは、高さが幅より大きい場合は **縦長**、それ以外は **横長** が自動で選ばれます。
- **エージェント**: 左にエージェントタブ、プレビューの下にタイムラインを配置し、エディターの横にプロジェクト一覧を開きます。
- **保存済みレイアウト**: [ドックレイアウト](../reference/tool-tabs/dock-layout.md)タブで保存したレイアウトがそれぞれの名前で表示されます。preview.18 以降で保存したレイアウトは、保存したときと同じようにプロジェクト一覧を開閉します。
- **テンプレート**: 選んだテンプレートに独自の配置が含まれている場合に表示され、自動的に選択されます。プロジェクト一覧は最後に使ったときのままです。

## スタート画面と最近使ったプロジェクト

スタート画面には **プロジェクトを新規作成**、**プロジェクトを開く**、**リポジトリからクローン**、**チュートリアル** が並んでいます。その横の **プロジェクト** では、最近開いたプロジェクトが新しい順にサムネイルのグリッドまたはリストで表示されます。**グリッド表示** と **リスト表示** の切り替えは記憶されます。

- プロジェクトを 1 回クリックする（または選択して `Enter` を押す）と開きます。右クリックではコンテキストメニューのみが開きます。
- サムネイルには、前回プロジェクトを閉じた際に表示されていたフレームが使われます（再生位置に何も表示されていなかった場合は、シーン内要素の中央付近のフレームを使用）。更新後にまだ閉じていないプロジェクトにはプレースホルダーが表示されます。サムネイルはプロジェクト内の `.beutl/thumbnails` フォルダーに保存されます。
- Beutl にサインインしている間は、Beutl リポジトリも一覧に表示されます。Git リモートが Beutl リポジトリに紐づくプロジェクトには **ローカルコピー** と表示されます。このコンピューターに未保存のリポジトリはローカルプロジェクトの後に **クラウド** と最終更新からの経過時間付きで並び、最後のプッシュ時のサムネイル（ない場合はクラウドアイコン）が表示されます。開くと該当リポジトリを選択した状態で **リポジトリからクローン** ダイアログが開きます（[リポジトリをクローンする](../reference/tool-tabs/version-control.md#cloning-a-repository)を参照）。

ほかの種類のファイルを開くには **ファイル > 開く > ファイル…** を使います。開いているプロジェクトに新しいシーンを追加するには **ファイル > 新規作成 > シーン…** または **シーン > 新規作成…** を選び、サイズ・フレームレート・サンプルレート・音声チャンネルを指定します。

プロジェクトを右クリックすると、**開く**、**名前を変更…**、**Finderで開く**（Windows では **エクスプローラーで開く**、Linux では **ファイルマネージャーで開く**）、**削除**、**ディスクから完全に削除…** などを選べます。

- **名前を変更…**: プロジェクトの名前を変更します。[プロジェクトとシーンの名前を変更する](#renaming)を参照してください。
- **削除**: 最近使った一覧から項目を取り除くだけで、ディスク上のファイルは残ります。読み込み中のプロジェクトは変更を保存してから閉じられます。
- **ディスクから完全に削除…**: ファイルを完全に削除します。確認ダイアログでは、専用フォルダーごと削除するか、共有場所にあるプロジェクトファイルのみを削除するかが表示されます。読み込み中のプロジェクトは確認後に閉じられ、未保存の変更は破棄されます。
- **リモートリポジトリを削除…**（**クラウド** または **ローカルコピー**）: 名前を確認したうえで Beutl 上のリポジトリを削除します。ローカルコピーはこのコンピューターに残り、引き続き開けます。

なお、**クラウド** のリポジトリのメニューには **クローン…** と **リモートリポジトリを削除…** のみが表示されます。

## プロジェクトとシーンの名前を変更する {/* #renaming */}

開いているプロジェクトの名前を変更するには、**ファイル > プロジェクト名を変更…** を選ぶか、タイトルバーのプロジェクト名を右クリックして **名前を変更…** を選びます。スタート画面や[プロジェクト一覧](#project-list)の右クリックメニューの **名前を変更…** では、一覧にあるこのコンピューター上のプロジェクトの名前を変更できます。**クラウド** のリポジトリはここでは名前を変更できません。

ダイアログには変更後のパスが表示されます。`MyProject/MyProject.bep` のように、プロジェクトが同じ名前の専用フォルダーにある場合はフォルダーとプロジェクトファイルの両方の名前が変わり、それ以外の場合はプロジェクトファイルの名前だけが変わります。[パレットのファイル](./project-structure.md#palettes-file)、スタート画面のサムネイル、表示状態などの付随ファイルも移動し、最近使った一覧も更新されます。読み込み中のプロジェクトは、保存して閉じ、名前を変更してから開き直されます。書き出し・保存・バージョン管理の操作がプロジェクトのファイルを使っている間は、名前を変更できません。

シーンの名前を変更するには、**シーン > シーン名を変更…** を選ぶか、タイトルバーのシーン名をクリックして、シーンの横の **名前を変更** ボタンを押します。プロジェクトと同じく、専用フォルダーにあるシーンはフォルダーごと、それ以外はシーンファイルだけ名前が変わります。プロジェクトファイルも新しいシーンを指すように更新されます。

## プロジェクトを切り替える {/* #project-list */}

別のプロジェクトを開いたり新規作成したりしても、作業中のプロジェクトは閉じられません。メモリ上に読み込まれたまま保持されるため、切り替えたときもタブ配置・未保存の編集・取り消し履歴がそのまま残ります。プロジェクトがバックグラウンドにある間も、エージェントタブで実行中のターンは続きます。そのプロジェクトを閉じる、別のウィンドウで開く、名前を変更するとターンは停止し、スレッドに理由が記録されます。

サイドバーの **プロジェクト** 一覧にはスタート画面と同じプロジェクトが並びます。タイトルバーの **プロジェクト一覧を展開** / **プロジェクト一覧を折りたたむ** ボタンで開閉し、プロジェクトをクリックして切り替えられます（未読み込みのプロジェクトは薄く表示されます）。サイドバーはスタート画面の横には表示されず、ウィンドウ幅が 1024 ピクセル未満のときは折りたたまれ、タイトルバーのボタンでエディター上に重ねて開きます。

サイドバーの右端をドラッグすると、幅を 180〜512 ピクセルの範囲で変更できます。エディターの横に表示しているときは、エディターの幅が 768 ピクセルを下回るところで止まります。右端を 90 ピクセル未満までドラッグするとサイドバーが閉じ、タイトルバーのボタンで開き直すと元の幅に戻ります。幅はすべてのプロジェクトで共通で、パソコン間では同期されません。[ドックレイアウト](../reference/tool-tabs/dock-layout.md)でもサイドバーが開閉されます。

一覧のプロジェクトを右クリックすると、**開く**、**プロジェクトを閉じる**、**名前を変更…**、**Finderで開く**（Windows では **エクスプローラーで開く**、Linux では **ファイルマネージャーで開く**）、**パスをコピー**、**一覧から削除**、**ディスクから完全に削除…**、Beutl リポジトリでは **リモートリポジトリを削除…** を選べます。**プロジェクトを閉じる** は一覧に残したままメモリから解放します。[エディターの設定](../settings/editor.md)で **アイドル状態のプロジェクトをアンロード** がオンの場合は、バックグラウンドで一定時間操作のないプロジェクトも、編集内容を保存してから自動でメモリから解放されます。

## 複数のウィンドウで作業する {/* #windows */}

1 つの Beutl で複数のウィンドウを並べて開き、それぞれ別のプロジェクトを表示できます。

- **新しいウィンドウ**: **ファイル > 新しいウィンドウ**（コマンドパレットにもあります）で、スタート画面を表示したウィンドウが今のウィンドウの隣に開きます。既定のキーはありません。必要ならキーマップで割り当ててください。
- **新しいウィンドウで開く**: サイドバーのプロジェクトを右クリックして **新しいウィンドウで開く** を選びます。ほかのウィンドウが開いているプロジェクトは、そのウィンドウが前面に出ます。このウィンドウのプロジェクトは、ここで保存して閉じてから、隣の新しいウィンドウで開かれます。まだクローンしていないリポジトリでは表示されず、スタート画面にはサイドバーがありません。
- **Beutl をもう一度起動したとき**: Beutl の実行中にもう一度起動すると、2 つ目のプロセスは作られず、実行中の Beutl でウィンドウが開きます。起動時に渡した `.bep` ファイルもウィンドウで開きます。これは同じユーザー・同じ Beutl のホーム・同じインストールフォルダーの場合で、開発ビルドや別の `BEUTL_HOME` は別のプロセスのままです。macOS ではアプリをもう一度開くと、実行中の Beutl が前面に出ますが、ターミナルから実行ファイルを直接起動した場合はこの動作にならず、別のプロセスが起動します。
- **ウィンドウを閉じる**: **ファイル > ウィンドウを閉じる** は、使ったウィンドウを閉じます。最後のウィンドウを閉じると、macOS でも Beutl が終了します。Windows と Linux では `Alt + F4` が割り当てられ、macOS には既定のキーがありません。**終了** はすべてのウィンドウとともに終了し、macOS では `Cmd + Q` のままです。preview.19 より前は、Windows と Linux の `Alt + F4` は **終了** のキーでしたが、**終了** に自分で割り当てたキーはそのまま残ります。書き出し中に複数あるウィンドウの 1 つを閉じるときは、確認が **書き出しを停止してウィンドウを閉じますか？** と **停止して閉じる** になります。
- **シーンを独立したウィンドウで開く**: **シーン > 独立したウィンドウで開く**、またはタイトルバーのシーン一覧の各行のボタンで、同じプロジェクトの別のシーンをメインウィンドウの隣の独立したウィンドウに表示し、両方を同時に編集できます。メインウィンドウは直前に表示していたシーンに戻り、メインウィンドウに最後に残るシーンではこのコマンドは使えません。シーン一覧でシーンを選ぶ、`Ctrl + Tab`、そのシーンへのリンクを使うと、そのウィンドウが前面に出ます。そのウィンドウを閉じると、同じエディターと取り消し履歴のままシーンがメインウィンドウに表示されます。メインウィンドウで別のプロジェクトに切り替えるとシーンのウィンドウは隠れ、戻すと再び表示されます。シーンの削除やプロジェクトを閉じる操作では、そのウィンドウも閉じます。このコマンドにも既定のキーはありません。
- **ウィンドウの復元**: どのシーンにウィンドウがあったか、どこにあったかは、プロジェクトの表示状態（`.beutl` フォルダー）に記憶され、プロジェクトを開くと元に戻ります。クラッシュした後の復元の確認では、各ウィンドウのプロジェクトごとにチェックボックスが並び、それぞれ独立したウィンドウで復元されます。シーンのウィンドウは、クラッシュでは保存されないため、プロジェクトを最後に閉じたときの状態に戻ります。

## ソース

- [`EditorHostFallback.axaml`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Views/EditorHostFallback.axaml.cs)
- [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl/ViewModels/WindowCommands.Menu.cs) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx)（ウィンドウ）
- [`ProjectDiskDeletion.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectDiskDeletion.cs) / [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/ProjectListViewModel.cs)（読み込まれたプロジェクトの削除）
- [`ProjectListView.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/ProjectListView.axaml)（サイドバーの **プロジェクト** の一覧）
- [`MainViewModel.Menu.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/MainViewModel.Menu.cs)（**ファイル** メニュー）
- [`CreateNewProject.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Views/Dialogs/CreateNewProject.axaml) / [`CreateNewProjectViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/CreateNewProjectViewModel.cs)
- [`ProjectTemplateItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Dialogs/ProjectTemplateItem.cs) / [`ProjectTemplateLibrary.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Services/ProjectTemplateLibrary.cs)（テンプレート）
- [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs)（ドックレイアウト）
- [`EditViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/ViewModels/EditViewModel.cs)
- [`OutputViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/Tools/OutputViewModel.cs)
- [`ProjectDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/ProjectDiskRename.cs) / [`SceneDiskRename.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Services/SceneDiskRename.cs) / [`WindowCommands.Menu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/WindowCommands.Menu.cs)（名前の変更）
- [`ProjectListViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/ViewModels/ProjectListViewModel.cs)（サイドバーの幅） / [`BuiltInDockLayout.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/DockLayoutTab/BuiltInDockLayout.cs)（レイアウトとプロジェクト一覧）
- [`EditorHostFallback.Repositories.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl/Views/EditorHostFallback.Repositories.cs) / [`RecentProjectItem.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/RecentProjectItem.cs)（スタート画面のBeutlリポジトリ）

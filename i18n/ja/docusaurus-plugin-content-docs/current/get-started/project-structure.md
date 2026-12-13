---
title: プロジェクトの構造
description: Beutlのプロジェクトで生成されるファイルについて説明します。
sidebar_position: 3
---

`MyProject` というプロジェクトを作成すると、次のフォルダー構成が生成されます。

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

プロジェクト・シーン・要素のデータはJSONです。メディアとGitの管理データにはそれぞれの形式があります。

## `MyProject.bep`

プロジェクトに含まれるシーンを記録します。

## `MyProject.palettes.json` {/* #palettes-file */}

**このプロジェクトに保存** を選んだ[カラーパレット](../reference/tool-tabs/element-property.md#色の選択とパレット)を記録します。プロジェクトファイルには描画結果に関わる内容だけを保存するので、パレットはプロジェクトファイルの隣にあるこのファイルに分けています。最初のパレットを保存したときに作られ、最後のパレットを削除すると消えます。

## `MyProject.scene`

シーンのサイズ、フレームレート、サンプルレート、[スピーカー配置](./multichannel-audio.md)、時間の設定、マスター音量、タイムライン上の要素を保存します。フレームレート、サンプルレート、スピーカー配置は、プロジェクト内のシーンごとに持ちます。

## `*.belm`

要素ごとに、タイムライン上の位置、長さ、レイヤー、名前、描画・音声・エフェクトの設定を保存します。

## `.beutl`

ドックの配置やエディターの表示状態など、ローカルのUI状態を保存します。スタート画面に表示するプロジェクトのサムネイルも `.beutl/thumbnails` に保存します。

プロジェクトを閉じると、そのとき選択していたシーンを `.beutl/view-state/<プロジェクトファイル名>.config` に記録し、次に開いたときはそのシーンを表示します。記録がないときや、そのシーンがプロジェクトにもうないときは、最後のシーンを表示します。記録はプロジェクトを閉じたときにだけ書き込まれるので、クラッシュした後は、最後に正常に閉じたときのシーンで開きます。

## Gitの管理ファイル

[バージョン管理](../reference/tool-tabs/version-control.md)を有効にすると、通常のGitリポジトリを使用します。プロジェクト用に作成されたリポジトリには `.git` ディレクトリがあり、既存のリポジトリ内にあるプロジェクトは親リポジトリを使用できます。

`.beutl` に保存されるローカルのUI状態は、プロジェクトの履歴から除外されます。バージョンの記録と復元については[バージョン管理](../reference/tool-tabs/version-control.md)を参照してください。

## Beutl の外で変更されたファイル {/* #changed-on-disk */}

プロジェクトを読み込んでいる間に、Git、同期ツール、AI エージェント自身のツールなど、ほかのプログラムがシーンや要素のファイルを書き換えることがあります。Beutlは、プロジェクトを再び表示するときと、自動保存を含む保存の前にこれを確認します。

- プロジェクトを再び表示したときに、シーンに未保存の編集がなければ、ファイルを読み直して通知します。この読み直しは1回の操作で取り消せます。
- シーンに未保存の編集がある場合、ファイルを読み込めない場合、変更がロックされた要素に及ぶ場合は、**ディスク上で変更されました** の警告で **読み直す** か **上書きする** を選びます。ほかの変更を上書きすることになる保存は行われず、同じ警告が表示されます。

プロジェクトファイル（`.bep`）とそのシーンの一覧は読み直しません。

## バージョン間の互換性 {/* #version-compatibility */}

**2.0.0-preview.17 以降で保存したプロジェクトを開くには、2.0.0-preview.17 以降が必要です。** preview.16 以前で開く必要がある場合は、更新前にプロジェクトフォルダー全体をバックアップしてください。

- **preview.20（最低対応バージョン: 2.0.0-preview.17）**: 最低対応バージョンは変わっていないため、preview.20 で保存したプロジェクトも preview.17 で開けます。preview.20 より前のバージョンでは、[押し出し](../reference/library/3d-objects/extrusion.md)の **輪郭の取得方法** は無視され、図形とテキストだけが押し出されます。
- **preview.18（最低対応バージョン: 2.0.0-preview.17）**: 最低対応バージョンは変わっていないため、preview.18 で保存したプロジェクトも preview.17 で開けます。ただし preview.17 では、[押し出し](../reference/library/3d-objects/extrusion.md)の新しいベベルと 2D の描画の設定は無視され、[自分自身を表示する](../reference/library/references/scene-reference-video.md#参照するシーン-referencedscene)シーンは描画できません。
- **preview.17（最低対応バージョン: 2.0.0-preview.17）**: フレームレート・サンプルレート・スピーカー配置がプロジェクト単位からシーン単位へ移行しました。preview.16 以前はこれらをプロジェクトファイルから読み込む仕様のため、preview.17 以降のプロジェクトをそのまま開くと全シーンが 30 fps・44.1 kHz・ステレオで再生されてしまうことから、最低対応バージョンが引き上げられています。旧バージョンのプロジェクトを preview.17 で開くと独自設定のないシーンがプロジェクト設定を引き継ぎ、初回保存時にプロジェクトファイルのバージョン情報が更新されます。
- **preview.16（最低対応バージョン: 2.0.0-preview.15）**: 分離した成分の式で `Value` や `ValueAtTime` を使用できるようになり、preview.14 以前では保存時にそれらの式が失われるため最低対応バージョンが引き上げられました。詳しくは[成分ごとにアニメーションする](./keyframe.md#separate-components)を参照してください。
- **preview.11〜preview.15（最低対応バージョン: 2.0.0-preview.11）**: 移動の X・Y のように複数値を 1 行にまとめた行の式が新しい形式で保存されるようになり、旧バージョンでの保存による式消失を防ぐため最低対応バージョンが引き上げられました。該当の式を使っていなくても、preview.11 以降で保存したすべてのプロジェクトに適用されます。詳しくは[1 行にまとめて表示される値](./keyframe.md#joined-rows)を参照してください。
- **preview.10**: [アウトライン](../reference/library/filter-effects/stroke.md)エフェクトの描画順が `Style` プロパティからペンの **重ね順** へ移行しました。保存済みの `Style` は読み込み時に自動変換されますが、旧バージョンでは新設定が無視されストロークが内容の上に描画されます。なお、**重ね順** はアニメーション非対応のため、キーフレームや式が設定されていた `Style` は基準値で読み込まれます。
- **preview.9**: タイムラインとメディアの時刻が内部的に整数の flick 数で保存されるようになりました（従来の時刻文字列は読み込み時に変換され、エディター上では引き続き読みやすい時刻形式で表示）。preview.9〜preview.16 ではフレームレートとサンプルレートがプロジェクト設定として保存され、分数のフレームレートは有理数のまま保持されていました。

## 関連ドキュメント

- [プロジェクトを作成する](./create-project.md)
- [バージョン管理](../reference/tool-tabs/version-control.md)
- [破損した要素の復旧](./edit-element.md#破損した要素の復旧)

## ソース

- [`ProjectService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectService.cs)
- [`Project.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Project.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`EditorConstants.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/EditorConstants.cs)
- [`GitCliVersionControlService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/VersionControl/GitCliVersionControlService.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`ProjectViewState.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/ProjectViewState.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ProjectColorPaletteFile.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl.Core/ProjectColorPaletteFile.cs) / [`ProjectColorPaletteHost.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl/Services/ProjectColorPaletteHost.cs) / [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`StrokeEffect.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/FilterEffects/StrokeEffect.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Serialization/FileFormat.cs)
- [`EditViewModel.DiskChanges.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/ViewModels/EditViewModel.DiskChanges.cs)

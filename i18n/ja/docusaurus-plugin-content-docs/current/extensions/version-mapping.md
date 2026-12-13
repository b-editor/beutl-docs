---
title: バージョンの対応表
description: Beutlのバージョンとその依存フレームワーク、ライブラリのバージョンを列挙します。
---

Beutlのバージョンとその依存フレームワーク、ライブラリのバージョンを列挙します。

| Beutl            | .NET | [Avalonia](https://github.com/AvaloniaUI/Avalonia) | FFmpeg |
| ---------------- | ---- | -------------------------------------------------- | ------ |
| 2.0.0-preview.20 | 11.0 | 12.2.1                                             | 8.x    |
| 2.0.0-preview.19 | 11.0 | 12.2.1                                             | 8.x    |
| 2.0.0-preview.18 | 11.0 | 12.2.1                                             | 8.x    |
| 2.0.0-preview.17 | 11.0 | 12.2.0                                             | 8.x    |
| 2.0.0-preview.16 | 11.0 | 12.2.0                                             | 8.x    |
| 2.0.0-preview.15 | 11.0 | 12.1.6                                             | 8.x    |
| 2.0.0-preview.14 | 11.0 | 12.1.6                                             | 8.x    |
| 2.0.0-preview.13 | 11.0 | 12.1.6                                             | 8.x    |
| 2.0.0-preview.12 | 11.0 | 12.1.6                                             | 8.x    |
| 2.0.0-preview.11 | 10.0 | 12.1.5                                             | 8.x    |
| 2.0.0-preview.10 | 10.0 | 12.1.4                                             | 8.x    |
| 2.0.0-preview.9  | 10.0 | 12.1.4                                             | 8.x    |
| 2.0.0-preview.8  | 10.0 | 12.1.3                                             | 8.0    |
| 2.0.0-preview.4  | 10.0 | 11.3.17                                            | 8.0    |
| 2.0.0-preview.3  | 10.0 | 11.3.13                                            | 8.0    |
| 2.0.0-preview.2  | 10.0 | 11.3.13                                            | 8.0    |
| 2.0.0-preview.1  | 10.0 | 11.3.13                                            | 8.0    |
| 1.1.0            | 10.0 | 11.3.9                                             | 8.0    |
| 1.0.7            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.6            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.5            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.4            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.3            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.2            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.1            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.0            | 9.0  | 11.1.4                                             | 6.0    |
| 1.0.0-preview.10 | 8.0  | 11.1.3                                             | 6.0    |
| 1.0.0-preview.9  | 8.0  | 11.1.3                                             | 6.0    |
| 1.0.0-preview.8  | 8.0  | 11.0.11                                            | 6.0    |
| 1.0.0-preview.7  | 8.0  | 11.0.10                                            | 6.0    |
| 1.0.0-preview.6  | 8.0  | 11.0.10                                            | 6.0    |
| 1.0.0-preview.5  | 8.0  | 11.0.9                                             | 6.0    |
| 1.0.0-preview.4  | 8.0  | 11.0.5                                             | 6.0    |
| 1.0.0-preview.3  | 7.0  | 11.0.4                                             | 6.0    |
| 1.0.0-preview.2  | 7.0  | 11.0.4                                             | 6.0    |
| 1.0.0-preview.1  | 7.0  | 11.0.4                                             | 6.0    |

preview.9 から preview.20 は FFmpeg 8 系を使用します。`FFmpeg.AutoGen.Bindings.DynamicallyLoaded` のバージョンは `8.1.0` で、インストーラーは FFmpeg 8 系の共有ライブラリを選びます。

`FileFormat.Floor` は、Beutl が書き出したファイルを読み込める最も古いバージョンを示します。

- **preview.17〜preview.20（下限: `2.0.0-preview.17`）**: preview.17 以降で保存したプロジェクトは preview.17 以降でのみ開け、preview.16 以前では開けません。preview.17 ではフレームレート・サンプルレート・チャンネル構成がプロジェクトから各シーンへ移動したため、以前のバージョンではすべてのシーンが 30 fps、44.1 kHz、ステレオで再生されてしまいます。
- **preview.16（下限: `2.0.0-preview.15`）**: preview.16 で保存したプロジェクトは preview.15 以降で開けます。preview.15 以降、1 行にまとめたプロパティの一部（移動の X など）の式を編集すると `CombinedValueExpression` が保存されることがあり、preview.14 以前は保存時にこれを失うため下限を引き上げました。
- **preview.11〜preview.15（下限: `2.0.0-preview.11`）**: preview.11 以降で保存したプロジェクトは preview.10 以前では開けません。preview.11 で 1 行にまとめたプロパティを 1 つの式で駆動できるようになり、古いバージョンでは保存時にその式が失われるため下限を引き上げました。

## ソース

- [`Directory.Build.props`](https://github.com/b-editor/beutl/blob/main/Directory.Build.props)
- [`Directory.Packages.props`](https://github.com/b-editor/beutl/blob/main/Directory.Packages.props)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/Serialization/FileFormat.cs)
- [`FFmpegInstallService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.cs)
- [`FFmpegInstallService.BtbN.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.BtbN.cs) / [`FFmpegInstallService.Homebrew.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.Homebrew.cs)

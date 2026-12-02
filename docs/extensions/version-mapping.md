---
title: Version Compatibility Table
description: >-
  List of Beutl versions and their corresponding dependencies, frameworks, and
  library versions.
---

This table lists the versions of Beutl along with their corresponding dependencies, frameworks, and library versions.

| Beutl            | .NET | [Avalonia](https://github.com/AvaloniaUI/Avalonia) | FFmpeg |
| ---------------- | ---- | -------------------------------------------------- | ------ |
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

preview.9 to preview.17 use FFmpeg 8.x. The `FFmpeg.AutoGen.Bindings.DynamicallyLoaded` package is `8.1.0`; the installer selects FFmpeg 8.x shared libraries.

`FileFormat.Floor`, the oldest version that can read what Beutl writes, is `2.0.0-preview.17` in preview.17, so a project saved by preview.17 opens only in preview.17 and later, and preview.16 and earlier refuse it. preview.17 moved the frame rate, the sample rate and the channel layout from the project to each scene, and an earlier version, which reads them from the project, would play every scene at 30 fps, 44.1 kHz and stereo. In preview.16 the floor was `2.0.0-preview.15`, so a project saved by preview.16 opens in preview.15 and later. Since preview.15, editing the expression of one property in a joined row, such as the X of a translation, can save a new type of expression, `CombinedValueExpression`, which preview.14 and earlier drop when they save, so preview.16 raised the floor. From preview.11 to preview.15 the floor was `2.0.0-preview.11`. A project saved by preview.11 or later does not open in preview.10 or earlier: preview.11 raised the floor because one expression can now drive the properties that share a row, and an older version would drop that new type of expression when it saves.

## Source

- [`Directory.Build.props`](https://github.com/b-editor/beutl/blob/main/Directory.Build.props)
- [`Directory.Packages.props`](https://github.com/b-editor/beutl/blob/main/Directory.Packages.props)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/Serialization/FileFormat.cs)
- [`FFmpegInstallService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.cs)
- [`FFmpegInstallService.BtbN.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.BtbN.cs) / [`FFmpegInstallService.Homebrew.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.Homebrew.cs)

---
title: Version Compatibility Table
description: >-
  List of Beutl versions and their corresponding dependencies, frameworks, and
  library versions.
---

This table lists the versions of Beutl along with their corresponding dependencies, frameworks, and library versions.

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

preview.9 to preview.20 use FFmpeg 8.x. The `FFmpeg.AutoGen.Bindings.DynamicallyLoaded` package is `8.1.0`; the installer selects FFmpeg 8.x shared libraries.

`FileFormat.Floor` defines the oldest Beutl version that can read files written by a given release:

- **preview.17–preview.20 (`2.0.0-preview.17`)**: Projects saved in preview.17 or later open only in preview.17 or later; preview.16 and earlier reject them. preview.17 moved frame rate, sample rate, and channel layout from the project to each scene, so older versions reading those values from the project would play every scene at 30 fps, 44.1 kHz, and stereo.
- **preview.16 (`2.0.0-preview.15`)**: Projects saved in preview.16 open in preview.15 or later. Since preview.15, editing an expression on a single property in a joined row (such as the X axis of a translation) can save a `CombinedValueExpression`, which preview.14 and earlier drop when saving.
- **preview.11–preview.15 (`2.0.0-preview.11`)**: Projects saved in preview.11 or later do not open in preview.10 or earlier. preview.11 introduced expressions that drive multiple properties sharing a row, which older versions drop when saving.

## Source

- [`Directory.Build.props`](https://github.com/b-editor/beutl/blob/main/Directory.Build.props)
- [`Directory.Packages.props`](https://github.com/b-editor/beutl/blob/main/Directory.Packages.props)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/Serialization/FileFormat.cs)
- [`FFmpegInstallService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.cs)
- [`FFmpegInstallService.BtbN.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.BtbN.cs) / [`FFmpegInstallService.Homebrew.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensions.FFmpeg/FFmpegInstallService.Homebrew.cs)

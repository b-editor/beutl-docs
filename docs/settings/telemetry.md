---
title: Privacy
description: Control the collection of desktop usage and diagnostic information.
---

Open **Settings → Privacy** and use the switches under **Telemetry** to control what usage and diagnostic data Beutl collects.

![Telemetry switches with collection disabled](_images/telemetry-settings.png)

## Application

Controls collection of detailed desktop usage data, including session starts and runtime, project and export outcomes, tool tabs and features used, committed edit counts, edited property names, and active effect types.

It never collects project or file names, paths, URLs, prompts, search terms, command parameters, property values, or media content. You can turn **Application** off at any time.

## Logging

Enabling **Logging** automatically turns on the application, package-management, and API-client telemetry switches. To disable those switches individually, turn **Logging** off first.

## Source

- [`PrivacySettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PrivacySettingsPage.axaml)
- [`PrivacySettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/PrivacySettingsPageViewModel.cs)
- [`UsageTelemetry.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/Services/UsageTelemetry.cs)
- [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.resx)

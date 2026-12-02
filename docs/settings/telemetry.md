---
title: Privacy
description: Control the collection of desktop usage and diagnostic information.
---

Open **Settings → Privacy** to choose which information Beutl collects. The switches are in its **Telemetry** section.

![Telemetry switches with collection disabled](_images/telemetry-settings.png)

## Application

The **Application** switch controls detailed desktop usage collection. This includes session starts and running time, project and export outcomes, tool tabs and features used, committed edits and edited property names, and enabled effect types.

Detailed usage excludes project and file names, paths, URLs, prompts, search terms, command parameters, property values, and media content. You can stop this collection at any time by turning **Application** off.

## Logging

Enabling **Logging** also enables the application, package-management, and API-client telemetry switches. Turn logging off before disabling those switches individually.

## Source

- [`PrivacySettingsPage.axaml`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/Pages/SettingsPages/PrivacySettingsPage.axaml)
- [`PrivacySettingsPageViewModel.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl/ViewModels/SettingsPages/PrivacySettingsPageViewModel.cs)
- [`UsageTelemetry.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/Services/UsageTelemetry.cs)
- [`SettingsStrings.resx`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Language/SettingsStrings.resx)

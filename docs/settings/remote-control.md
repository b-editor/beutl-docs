---
title: Control from a phone
description: Allow the Beutl app on your phone to control Beutl on this computer.
---

**Control from a phone** lets the Beutl app on a phone signed in to your Beutl account control Beutl on this computer through Beutl Web.

:::note

The Beutl mobile app is still in development and is not distributed yet. This page describes the desktop setting.

:::

This is separate from the [Mobile Preview](../reference/tool-tabs/mobile-preview.md) tab, which shows the preview in a phone's web browser after you enter a connection code.

## Turn it on {/* #turn-on */}

Open **Settings → Account**, sign in, and turn on **Control from a phone**. While it is on and you stay signed in, Beutl keeps a connection to Beutl Web and shows **Ready for your phones**. It tries again by itself when it cannot reach Beutl Web. While it is off, Beutl refuses every phone, including approved ones.

## Approve a phone {/* #approve */}

Each phone needs your approval once. When a new phone asks to connect, Beutl shows a notification with **Allow** and **Deny**, and lists the phone under **Waiting for your approval**. Allow it only if it is your phone and the key shown in the notification matches. **Deny** refuses the phone until Beutl restarts.

:::caution

An approved phone can use every remote control action. There are no per-action permissions.

:::

**Approved phones** lists the phones you allowed. **Remove** forgets a phone and disconnects it at once.

This computer's key and the list of approved phones are stored in the `remote-control` folder in Beutl's home folder (`~/.beutl` by default). [Settings sync](./settings-sync.md) does not copy them, so approve phones on each computer.

## Source

- [`RemoteControlSection.axaml`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/Pages/SettingsPages/RemoteControlSection.axaml)
- [`RemoteControlService.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/Services/RemoteControlService.cs)
- [`RemoteDesktopHost.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl.RemoteControl/RemoteDesktopHost.cs)
- [`README.md`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/docs/remote-control/README.md)

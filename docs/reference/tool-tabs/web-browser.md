---
title: "Browser"
description: "Browse websites and download files inside the editor."
sidebar_position: 20
---

# Browser

Browse websites in a dockable tab, bookmark pages, and download files for your project.

## Tab characteristics

- **Open by default**: No
- **Allow multiple instances**: Yes

## How to open

Open **View → Tools → Browser**. Each instance can show a different page. If the browser engine is unavailable, follow the runtime-installation guidance shown in the tab.

## Navigation and page tools

Enter an HTTP/HTTPS URL or search terms in the address bar. Use back, forward, and reload. When a page takes longer than 200 ms to load, the tab's header shows a spinning ring in place of its globe icon until the load finishes, stops, or fails, also while the tab is in the background. On a new tab’s blank page, choose **Add bookmark** to register a URL and name. The tab menu includes **New Tab**, **Find in Page…**, zoom, **Open in Default Browser**, and **Print…**.

While viewing a web page, the tab menu's **Add bookmark** saves its current URL and page title directly to your bookmarks.

A page's `window.open()` and links that open a new window open in a new tab. That tab sends the opening page's origin as its referrer, so material sites that refuse hotlinks accept the request. It sends none when the page or the link asks for no referrer, or when an HTTPS page opens an HTTP one. Tabs that are not shown keep their pages, so switching back does not reload them (except with WPE WebKit on Linux). On Linux, cookies are kept across restarts.

- **`Ctrl + F`** (**`Cmd + F`** on macOS): Find in page. `Enter` moves to the next match, `Shift + Enter` to the previous match, and `Esc` closes the search.
- **`Ctrl + +` / `Ctrl + -`** (**`Cmd`** on macOS): Zoom. **`Ctrl + 0`** (**`Cmd + 0`** on macOS) resets to 100%. Zoom ranges from 50% to 200%.

## Downloads

The download options open as a popup below the address bar, centered and up to 600 pixels wide, so the page is neither replaced nor resized. Banners such as errors, agent notices, download progress, and find float in the same way. `Esc` or a click outside dismisses the options as a decline. Switching to another tab only hides them without declining, and they reappear when you return to the tab.

Downloads offer a destination in the project (`resources/downloads`), the shared **Materials** folder, or **Other folder**. **Other folder** opens the folder picker from **Browse…**, and the folder you chose is shown in the card; it also receives the file when you add it to the timeline or drag the **Download** button out. Confirming with **Other folder** selected and no folder chosen opens the picker first, and canceling the picker leaves the options open and downloads nothing. Beutl offers the last folder you chose again for the next download in the same session, but the selection itself still starts on the project or the shared folder. Any file can be saved, such as a ZIP of sound effects, fonts, or LUTs. The one exception is a web page served in place of the file, for example a sign-in page. Supported image, video, and audio files can also be added to the timeline.

The **Download** button can also be dragged: dragging it starts the download into the chosen folder, and dropping it on the timeline or the preview adds the file there once it is saved.

A download that a page asks for, such as a click on a download link, opens the download options at once. It waits in a notification on the bar instead while another browser panel is open, such as bookmark editing, and when an extension takes the file over (see below). Files a page sends while the options are open wait in the notification after you cancel or close them. While a file downloads or waits in the notification, a click on another download link can be ignored. If you cancel the options a page opened twice in a row, Beutl ignores that page's download requests, along with the files it queued, until the page reloads. **Ignore download requests until this page is reloaded** in the notification does the same, except that while more files wait, it moves on to the next one. Until the page reloads or you close it, the notification says **Ignoring download requests from this page until it is reloaded**.

On Windows and macOS, every file the tab saves is marked as downloaded from the internet before it appears: a `Zone.Identifier` stream on Windows, with the address it came from, and the `com.apple.quarantine` attribute on macOS. SmartScreen, Protected View, and Gatekeeper then check it as they check a file a web browser downloaded. A volume that cannot hold the mark, such as FAT, leaves the file unmarked, and Linux has no such mark.

Files a page generates in script (`blob:` and `data:` URLs) are offered on the same bar, with the name the page gave them. The bar and the history credit the file to the page, or to another site when the browser engine names one as its creator.

On macOS, when a form you submit answers with a file, the tab saves the response it has already received, so the form is not sent again.

An installed extension can take over a file that a page offers, such as speech generated on a voice site, and place it in its own way. The bar then shows the extension's description in place of the file name, which moves to the tooltip. Nothing is added until you confirm. The file is then saved to the project's `resources/downloads` without the download options, and the extension adds it to the scene. If the extension declines the file, it is added as one element, as usual. Extensions are offered files only while the scene and its project are saved. Retrying from the download history keeps the download options.

**Download File…** in the tab menu downloads the current page. On a web page, an installed extension that downloads media, such as a video downloader, gets the page first, at the address the page shows at that moment. While the extension downloads, the bar shows it, and you can cancel it there. When no extension takes the page, the download options open for it as usual.

Open **Download History** from the tab menu to open a downloaded media file or the folder of any file, import supported media, retry a download, or remove a history entry. Only media files can be opened from the history, because opening other files could run a downloaded program. A generated file, or a file saved from a form's response on Windows or macOS, cannot be retried, because a retry would request the address again without the form's data. Removing an entry leaves the downloaded file on disk. Files in the history can be dragged like any file, onto the timeline or the preview, or into another application.

## Search and privacy

Open **Search and Privacy…** from the tab menu, or open the browser settings page:

| Setting | Default |
|---------|---------|
| Search engine | Google (Bing is also available) |
| Search suggestions | On |
| Keep download history | On |
| Block ads | Off |
| Filter list | EasyList |
| Let agents use the browser | Off |

For ad blocking, enter HTTPS filter URLs, one per line, then use **Update filters**. EasyList is supported with some rule limitations. A list that was downloaded more than a day ago is used as it is and refreshed in the background when filters load, such as when you open a tab or toggle ad blocking, so loading a page never waits for it. If a refresh fails, the cached rules keep blocking and a later load tries again. **Update filters** still updates at once.

You can clear local download history and delete browser cookies. Cookie deletion asks for confirmation because it signs you out of websites, and is available while a **Browser** tab is open, on Linux as well.

## Agents in the browser {/* #agents */}

[AI agents](../../advanced/ai-agents.md#browser-tab) connected to Beutl can open, read, and act on pages in Browser tabs, for example to find a sound effect or a stock clip, and save files to the project's `resources/downloads` folder. Because the tab shares your sign-ins, it asks **Let agents use the browser?** the first time an agent uses it:

- **Don't Allow**: Refuses.
- **Allow Once**: Allows until Beutl closes.
- **Always Allow**: Allows from now on.

One answer covers every site, for reading and acting alike. **Let agents use the browser** on the browser settings page is on while either allow is in effect, and turning it off takes both back.

While an agent works in a tab, the tab says **An agent is operating this tab.** and offers **Stop**. After **Stop**, the agent's next call asks again. An agent can work in a tab that is behind other tabs without bringing it to the front. The tools that type and fill in forms refuse password, sign-in code, and payment card fields, so that an agent does not type a secret by mistake. This is no protection from an agent that means to: a script it runs in the page can still read and fill those fields, and a screenshot of the page shows a card number or sign-in code in full. Its clicks and keys are script events, which a few sites ignore. On macOS, your typing stays in the editor while an agent works in a tab.

Before an agent gives files to a page, such as for an upload, the tab asks **Let the agent send files to (site)?** and lists the full path of every file. **Send** gives that site those files only, and there is no way to allow it always. Images, videos, and sounds in the project's `resources` folder go without a question and are not listed, also when the agent sends them together with files that are.

## Related documents

- [Files](./file-browser.md)
- [Materials and templates](../../get-started/packages.md)

## Source

- [`WebBrowserTabExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/WebBrowserTabExtension.cs)
- [`WebBrowserTabViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/ViewModels/WebBrowserTabViewModel.cs)
- [`WebBrowserTabView.PageTools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.PageTools.cs)
- [`WebBrowserTabView.Tools.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Tools.cs)
- [`BrowserProfile.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/WebBrowserTab/BrowserProfile.cs)
- [`BrowserSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Pages/SettingsPages/BrowserSettingsPage.axaml)
- [`BrowserMediaDownload.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/WebBrowserTab/BrowserMediaDownload.cs)
- [`BrowserDownloadHistoryItem.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadHistoryItem.cs)
- [`BrowserDownloadProvenance.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/WebBrowserTab/BrowserDownloadProvenance.cs)
- [`BrowserDownloadExtension.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Extensibility/BrowserDownloadExtension.cs) / [`WebBrowserTabView.Downloads.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Downloads.cs)
- [`WebBrowserTabView.Downloads.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Downloads.cs) / [`BrowserDownloadExtension.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Extensibility/BrowserDownloadExtension.cs) (**Download File…** and extensions)
- [`BrowserDownloadOptionsView.axaml`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadOptionsView.axaml) / [`Strings.resx`](https://github.com/b-editor/beutl/blob/043b8ec4842660e3dc0cc40e64d20c1cb0083023/src/Beutl.Language/Strings.resx) (**Other folder**, ad-block refresh note)
- [`BrowserDownloadNavigation.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/BrowserDownloadNavigation.cs) / [`BrowserDownloadHistoryItem.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadHistoryItem.cs) (form responses on macOS)
- [`BeutlToolDockable.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl/ViewModels/Dock/BeutlToolDockable.cs) (the loading indicator) / [`BrowserMediaDownload.cs`](https://github.com/b-editor/beutl/blob/4ca0cc18507a50d94678d11a386fd477dd75125e/src/Beutl.Editor.Components/WebBrowserTab/BrowserMediaDownload.cs) (referrer policies)
- [`WindowsBrowserDownloadHandler.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/WindowsBrowserDownloadHandler.cs) / [`BrowserProfile.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/BrowserProfile.cs) (form responses on Windows)
- [`BrowserWebViewRegistry.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/BrowserWebViewRegistry.cs) / [`LinuxWebKitCookies.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/WebBrowserTab/LinuxWebKitCookies.cs) (cookie deletion)
- [`BrowserDownloadDragBehavior.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/Views/BrowserDownloadDragBehavior.cs) (dragging downloads)
- [`WebBrowserTabView.Agent.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Agent.cs) / [`BrowserTabAgent.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/BrowserTabAgent.cs) / [`BrowserAgentUpload.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/WebBrowserTab/BrowserAgentUpload.cs) / [`BrowserSettingsPage.axaml`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl/Pages/SettingsPages/BrowserSettingsPage.axaml) (agents)

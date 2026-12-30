using System.Collections;
using System.Globalization;
using System.Reactive.Linq;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Beutl.Api;
using Beutl.Api.Services;
using Beutl.Configuration;
using Beutl.Editor.Components.WebBrowserTab;
using Beutl.Language;
using Beutl.Pages.SettingsPages;
using Beutl.RemoteControl;
using Beutl.Services;
using Beutl.Testing.Headless;
using Beutl.ViewModels.SettingsPages;
using Reactive.Bindings;
using static Beutl.Docs.Screenshots.Scenarios;

namespace Beutl.Docs.Screenshots;

// Whole pages of the Settings dialog. The ones that show one section or need more setup are in Scenarios.
internal static class SettingsScreenshots
{
    private static GlobalConfiguration Configuration => ScreenshotApp.Instance.Configuration;

    public static IReadOnlyDictionary<string, Func<string, Task>> All { get; } = new Dictionary<string, Func<string, Task>>
    {
        ["preview-settings-page"] = async output =>
        {
            // With the guides on, the rows below them can be read.
            using var guides = SampleProject.Set(Configuration.EditorConfig.IsPreviewGuideEnabled, true);
            var model = new PreviewSettingsPageViewModel(Configuration.EditorConfig);
            await Capture(new PreviewSettingsPage { DataContext = model }, model, 1300, output);
        },
        ["version-control-settings"] = output =>
        {
            var model = new VersionControlSettingsPageViewModel(Configuration.VersionControlConfig);
            return Capture(new VersionControlSettingsPage { DataContext = model }, model, 760, output);
        },
        ["browser-settings"] = output =>
        {
            // Cookies can be deleted once a browser engine runs, which a headless desktop has none of.
            object profile = DesktopInternals.Type(typeof(WebBrowserTabExtension).Assembly, "Beutl.Editor.Components.WebBrowserTab.BrowserProfile")
                .GetProperty("Default", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
            var model = DesktopInternals.Create<BrowserSettingsPageViewModel>(profile, (Func<Func<Task>?>)(() => () => Task.CompletedTask));
            return Capture(new BrowserSettingsPage { DataContext = model }, model as IDisposable, 1000, output);
        },
        ["terminal-settings"] = output =>
        {
            var page = new TerminalSettingsPage { DataContext = new TerminalSettingsPageViewModel(Configuration.TerminalConfig) };
            // The shell of the user who runs this.
            page.FindControl<TextBox>("ShellPathBox")!.PlaceholderText = "/bin/bash";
            return Capture(page, null, 760, output);
        },
        ["ai-agent-settings"] = AiAgents,
        ["remote-control-settings"] = RemoteControl,
        ["settings-sync-section"] = SettingsSync,
    };

    private static async Task Capture(Control page, IDisposable? model, int height, string output)
    {
        using (model)
        {
            using var host = new CaptureHost(page, 960, height);
            await host.WaitUntilStableAsync();
            var rows = page.GetVisualDescendants().OfType<StackPanel>().First(panel => panel.Parent is ScrollViewer).Children;
            await host.SaveAsync(output, () => new Rect(0, 0, 960, CaptureHost.Bounds(rows[^1], host.Window).Bottom + 24));
        }
    }

    // The part that installs the integration into an agent, below the providers of this computer.
    private static async Task AiAgents(string output)
    {
        // A source build has no server beside it.
        using var command = SampleProject.Set(Configuration.AiAgentConfig.StdioCommand, "/opt/beutl/Beutl.AgentToolkit.McpServer");
        using var model = DesktopInternals.Create<AiAgentSettingsPageViewModel>(Configuration.AiAgentConfig, (Action)(() => { }), false, null, null);
        var page = new AiAgentSettingsPage { DataContext = model };
        using var host = new CaptureHost(page, 960, 2400);
        await host.WaitUntilStableAsync();
        var installTo = page.FindControl<Controls.OptionsDisplayItem>("ExternalInstallTo")
            ?? throw new InvalidOperationException("The agent settings have no install row.");
        installTo.IsExpanded = true;
        Settle();
        await host.WaitUntilStableAsync();
        var agents = page.FindControl<Control>("ExternalAgentList")
            ?? throw new InvalidOperationException("The agent settings have no list of agents.");
        await host.SaveAsync(output, () =>
        {
            double top = CaptureHost.Bounds(agents, host.Window).Top - 56;
            return new Rect(0, top, 960, CaptureHost.Bounds(installTo, host.Window).Bottom + 12 - top);
        });
    }

    // The sections of the Account page need an account and a server, so the sample values are set where the running
    // services would set them.
    private static async Task RemoteControl(string output)
    {
        await using var api = new BeutlApiApplication(new HttpClient(), new ExtensionProvider(Configuration.ExtensionConfig),
            Configuration.ViewConfig, Configuration.UpdateConfig);
        object service = DesktopInternals.Create(DesktopInternals.Type("Beutl.Services.RemoteControlService"), api, ScreenshotApp.Instance.Notifications,
            Path.Combine(BeutlHomeIsolation.CurrentHome!, "remote-control-sample"), null, null, null, null, null, null, null, null);
        await using var stop = (IAsyncDisposable)service;
        using var model = DesktopInternals.Create<RemoteControlSectionViewModel>(service, new ReactivePropertySlim<bool>(true));
        var section = new RemoteControlSection { DataContext = model, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top };
        using var host = new CaptureHost(new Border { Padding = new Thickness(24), Child = section }, 960, 460);
        Settle();
        // Turning the switch on would connect to Beutl Web.
        DesktopInternals.SetField(model, "_updating", true);
        model.AllowControl.Value = true;
        model.StatusText.Value = SettingsStrings.RemoteControl_Status_Online;
        model.ThisComputerKey.Value = string.Format(SettingsStrings.RemoteControl_ThisComputer, "7C1E 40B9");
        // The base point of P-256 and its double stand in for the keys of two phones.
        foreach ((string name, string platform, string point) in new[]
        {
            ("Pixel 9", "Android 16", "BGsX0fLhLEJH-Lzm5WOkQPJ3A32BLeszoPShOUXYmMKWT-NC4v4af5uO5-tKfA-eFivOM1drMV7Oy7ZAaDe_UfU"),
            ("iPhone 17", "iOS 26", "BHzyexiNA09-ilI4AwS1GsPAiWnid_IbNaYLSPxHZpl4B3dVENuO0EApPZrGn3Qw27p9reY86YIpngS3nSJ4c9E")
        })
        {
            if (!RemotePublicKey.TryParse(point, out RemotePublicKey? key)) throw new InvalidOperationException("The sample key is not valid.");
            model.Devices.Add(DesktopInternals.Create<RemoteApprovedDeviceViewModel>(service, key, new RemoteTrustedDevice(point, name, platform, DateTimeOffset.UnixEpoch)));
        }
        model.HasNoDevices.Value = false;
        foreach (var item in section.GetVisualDescendants().OfType<Controls.OptionsDisplayItem>()) item.IsExpanded = true;
        Settle();
        await host.WaitUntilStableAsync();
        await host.SaveAsync(output, () => CaptureHost.Bounds(section, host.Window).Inflate(12));
    }

    private static async Task SettingsSync(string output)
    {
        const string Models = "Beutl.ViewModels.SettingsPages.";
        Type sectionType = DesktopInternals.Type(Models + "SettingsSyncSectionViewModel");
        object model = DesktopInternals.Create(sectionType, null, Observable.Return(true));
        using (model as IDisposable)
        {
            Type categoryType = DesktopInternals.Type(Models + "SettingsSyncCategoryViewModel");
            string[] names =
            [
                Strings.Settings, SettingsStrings.Keymap, SettingsStrings.ColorPalette, SettingsStrings.SettingsSync_PinnedItems, Strings.WebBrowser,
                SettingsStrings.SettingsSync_Category_DockLayouts, SettingsStrings.SettingsSync_Category_OutputPresets, Strings.Templates, SettingsStrings.SettingsSync_ExtensionSettings
            ];
            Array categories = Array.CreateInstance(categoryType, names.Length);
            for (int i = 0; i < names.Length; i++)
            {
                object category = DesktopInternals.Create(categoryType, names[i], names[i]);
                DesktopInternals.Property<ReactivePropertySlim<bool>>(category, "IsOn").Value = true;
                categories.SetValue(category, i);
            }
            DesktopInternals.SetField(model, "<Categories>k__BackingField", categories);
            var environments = DesktopInternals.Property<IList>(model, "Environments");
            var sync = new DateTime(2026, 1, 1, 14, 20, 0);
            foreach ((string name, string system, bool here) in new[] { ("Desktop", "Windows", true), ("MacBook", "macOS", false) })
            {
                object environment = DesktopInternals.Create(DesktopInternals.Type(Models + "SettingsSyncEnvironmentViewModel"), name, here);
                DesktopInternals.Property<ReactivePropertySlim<string>>(environment, "Name").Value = name;
                DesktopInternals.Property<ReactivePropertySlim<string>>(environment, "Details").Value =
                    $"{system} · {string.Format(SettingsStrings.SettingsSync_LastSynced, sync.ToString("g", CultureInfo.CurrentCulture))}";
                environments.Add(environment);
            }
            object state = DesktopInternals.Property<object>(model, "State");
            state.GetType().GetProperty("Value")!.SetValue(state, Enum.Parse(DesktopInternals.Type(Models + "SettingsSyncSectionState"), "On"));
            DesktopInternals.Property<ReactivePropertySlim<string>>(model, "StatusText").Value =
                string.Format(SettingsStrings.SettingsSync_LastSynced, sync.ToString("g", CultureInfo.CurrentCulture));
            var section = new SettingsSyncSection { DataContext = model, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top };
            using var host = new CaptureHost(new Border { Padding = new Thickness(24), Child = section }, 960, 620);
            foreach (var item in section.GetVisualDescendants().OfType<Controls.OptionsDisplayItem>()) item.IsExpanded = true;
            Settle();
            await host.WaitUntilStableAsync();
            await host.SaveAsync(output, () => CaptureHost.Bounds(section, host.Window).Inflate(12));
        }
    }
}

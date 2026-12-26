using System.Globalization;
using System.Text.Json;
using Avalonia.Headless;
using Beutl.Testing.Headless;

namespace Beutl.Docs.Screenshots;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        try
        {
            if (args.Length != 1)
                throw new ArgumentException("Expected a screenshot request JSON file.");
            var request = JsonSerializer.Deserialize<Request>(File.ReadAllText(args[0]),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new ArgumentException("Invalid screenshot request.");
            var culture = CultureInfo.GetCultureInfo(request.Culture);
            CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.CurrentUICulture = CultureInfo.DefaultThreadCurrentUICulture = culture;

            var failed = new List<string>();
            BeutlHomeIsolation.Begin("beutl-docs-screenshots");
            try
            {
                // Dispatch may complete its task inline on the UI thread. Async disposal lets that
                // thread finish the dispatch before waiting for the session loop to stop.
                await using var session = HeadlessUnitTestSession.StartNew(typeof(ScreenshotApp),
                    AvaloniaTestIsolationLevel.PerAssembly);
                // Recording a locale's videos takes minutes of frame-by-frame rendering and encoding.
                using var timeout = new CancellationTokenSource(
                    TimeSpan.FromMinutes(request.Videos is { Length: > 0 } ? 20 : 2) + request.Captures.Length * TimeSpan.FromSeconds(10));
                await session.Dispatch(async () =>
                {
                    foreach (var capture in request.Captures)
                        await Run("Rendering", capture.Id, () => Scenarios.Render(capture.Id, capture.Output));
                    foreach (var video in request.Videos ?? [])
                    {
                        // Reduced motion makes UiMotion settle in place instead of travelling:
                        // fractional offsets rasterize differently per run, in-place fades do not.
                        ((ScreenshotApp)Avalonia.Application.Current!).Configuration.ViewConfig.ReduceMotion.Value = true;
                        await Run("Recording", video.Id, () => VideoScenarios.Record(video.Id, video.Output));
                    }
                    ((ScreenshotApp)Avalonia.Application.Current!).Stop();
                    return 0;

                    // The scenarios do not depend on each other, so one run finds every one that needs a fix.
                    async Task Run(string activity, string id, Func<Task> scenario)
                    {
                        Console.WriteLine($"{activity} {request.Culture}/{id}");
                        try
                        {
                            await scenario();
                        }
                        catch (Exception exception)
                        {
                            Console.Error.WriteLine(exception);
                            failed.Add(id);
                        }
                    }
                }, timeout.Token);
            }
            finally
            {
                BeutlHomeIsolation.End();
            }
            if (failed.Count > 0)
                throw new InvalidOperationException($"Failed scenarios in {request.Culture}: {string.Join(", ", failed)}");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private sealed record Request(string Culture, Capture[] Captures, Capture[]? Videos);
    private sealed record Capture(string Id, string Output);
}

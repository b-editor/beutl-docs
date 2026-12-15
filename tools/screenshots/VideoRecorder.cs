using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Beutl.Testing.Headless;

namespace Beutl.Docs.Screenshots;

// Frame-counted recording of the headless editor window, following beutl-demos' HeadlessVideoRecorder:
// scenarios advance the pointer in fixed frame steps and the animation clock is held still between
// frames, so the same scenario on the same Beutl revision encodes to the same MP4 bytes. A simple
// arrow cursor is drawn at the pointer position; the headless window has no native cursor to capture.
internal sealed class VideoRecorder : IAsyncDisposable
{
    private readonly Window _window;
    private readonly VideoEncoder _encoder;
    private readonly byte[] _pixels;
    private readonly PixelFormat _pixelFormat;
    private readonly int _width;
    private readonly int _height;
    private readonly Func<Point> _pointer;
    private readonly FrameClock _clock;

    public VideoRecorder(Window window, string output, Func<Point> pointer, int frameRate = 30)
    {
        Dispatcher.UIThread.VerifyAccess();
        if (frameRate is < 1 or > 60) throw new ArgumentOutOfRangeException(nameof(frameRate));
        using WriteableBitmap frame = window.CaptureRenderedFrame()
            ?? throw new InvalidOperationException("The headless editor did not render a frame.");
        _window = window;
        _width = frame.PixelSize.Width;
        _height = frame.PixelSize.Height;
        if (_width % 2 != 0 || _height % 2 != 0)
            throw new InvalidOperationException("H.264 recording requires even window dimensions.");
        using (ILockedFramebuffer pixels = frame.Lock()) _pixelFormat = pixels.Format;
        string format = _pixelFormat == PixelFormat.Bgra8888 ? "bgra"
            : _pixelFormat == PixelFormat.Rgba8888 ? "rgba"
            : throw new NotSupportedException($"Unsupported headless pixel format: {_pixelFormat}");
        FrameRate = frameRate;
        _pixels = new byte[checked(_width * _height * 4)];
        _pointer = pointer;
        _clock = new FrameClock(window);
        _encoder = new VideoEncoder(output, _width, _height, frameRate, format);
    }

    public static string FfmpegExecutable =>
        Environment.GetEnvironmentVariable("BEUTL_DOCS_FFMPEG") ?? "ffmpeg";

    public int FrameRate { get; }
    public int FrameCount { get; private set; }
    public int Width => _width;
    public int Height => _height;

    // Advances held UI motion off-record (used while waiting for a preview render to settle).
    public void PumpClock(int frames = 1)
    {
        for (int i = 0; i < frames; i++) _clock.NextFrame();
    }

    public async Task FrameAsync()
    {
        Dispatcher.UIThread.VerifyAccess();
        // Controls created after the window showed (flyout presenters, picker items, new editors)
        // carry their own transitions; disabling them every frame snaps those to their end state
        // instead of recording a fade whose start tick varies between runs.
        Scenarios.DisableWindowAnimations(_window);
        foreach (var marquee in _window.GetVisualDescendants().OfType<Beutl.Controls.MarqueeTextBlock>())
        {
            if (marquee.IsMarqueeActive) marquee.IsMarqueeActive = false;
        }
        // One recorded frame at 30 fps is two 60 Hz motion ticks, however long drawing takes.
        _clock.Advance(TimeSpan.FromSeconds(1d / FrameRate));
        using WriteableBitmap frame = _window.CaptureRenderedFrame()
            ?? throw new InvalidOperationException("Headless frame capture returned null.");
        if (frame.PixelSize.Width != _width || frame.PixelSize.Height != _height)
            throw new InvalidOperationException("Window dimensions changed during recording.");
        using (ILockedFramebuffer buffer = frame.Lock())
        {
            if (buffer.Format != _pixelFormat) throw new InvalidOperationException("Pixel format changed during recording.");
            for (int y = 0; y < _height; y++)
                Marshal.Copy(buffer.Address + y * buffer.RowBytes, _pixels, y * _width * 4, _width * 4);
        }
        DrawCursor(_pixels, _pixelFormat, _pointer(), _width, _height);
        await _encoder.WriteAsync(_pixels);
        FrameCount++;
    }

    public async Task HoldAsync(double seconds)
    {
        int count = (int)Math.Round(seconds * FrameRate);
        for (int i = 0; i < count; i++) await FrameAsync();
    }

    private bool _completed;

    public async Task CompleteAsync()
    {
        if (_completed) return;
        if (FrameCount == 0) throw new InvalidOperationException("Cannot publish an empty recording.");
        await _encoder.CompleteAsync();
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        // Scenarios end by disposing the session; publish the recording then if it was not completed.
        // Cleanup must run even when publishing fails: a failed encode must still stop the held
        // animation clock and kill FFmpeg, or later scenarios in this process inherit both.
        Exception? failure = null;
        try
        {
            if (!_completed && FrameCount > 0) await CompleteAsync();
        }
        catch (Exception exception)
        {
            failure = exception;
        }
        _clock.Dispose();
        try
        {
            await _encoder.DisposeAsync();
        }
        catch (Exception exception)
        {
            failure ??= exception;
        }
        if (failure != null) throw failure;
    }

    // The classic arrow pointer, filled white with a black outline, its tip at the pointer position.
    private static readonly (double X, double Y)[] CursorPolygon =
    [
        (0, 0), (0, 17), (4.6, 13), (7.2, 19), (9.8, 17.8), (7.2, 12.2), (11.5, 12.2)
    ];

    private static void DrawCursor(byte[] pixels, PixelFormat format, Point pointer, int width, int height)
    {
        int x0 = Math.Max(0, (int)Math.Floor(pointer.X) - 2);
        int y0 = Math.Max(0, (int)Math.Floor(pointer.Y) - 2);
        int x1 = Math.Min(width - 1, (int)Math.Ceiling(pointer.X) + 14);
        int y1 = Math.Min(height - 1, (int)Math.Ceiling(pointer.Y) + 22);
        bool Inside(double x, double y)
        {
            bool inside = false;
            for (int i = 0, j = CursorPolygon.Length - 1; i < CursorPolygon.Length; j = i++)
            {
                (double xi, double yi) = CursorPolygon[i];
                (double xj, double yj) = CursorPolygon[j];
                if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
            }
            return inside;
        }

        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                double localX = x - pointer.X;
                double localY = y - pointer.Y;
                if (!Inside(localX, localY)) continue;
                bool edge = !Inside(localX - 1, localY) || !Inside(localX + 1, localY)
                    || !Inside(localX, localY - 1) || !Inside(localX, localY + 1);
                int offset = (y * width + x) * 4;
                if (format == PixelFormat.Bgra8888)
                {
                    pixels[offset] = pixels[offset + 1] = pixels[offset + 2] = edge ? (byte)0 : (byte)255;
                }
                else
                {
                    pixels[offset] = pixels[offset + 1] = pixels[offset + 2] = edge ? (byte)0 : (byte)255;
                }
                pixels[offset + 3] = 255;
            }
        }
    }
}

// Streams raw frames to FFmpeg and publishes the MP4 only when encoding succeeded. Encoding flags are
// fixed (single-threaded x264, bitexact, no creation timestamp) so unchanged UI yields unchanged bytes
// on the same FFmpeg version; the version is recorded in videos/generated.json.
internal sealed class VideoEncoder : IAsyncDisposable
{
    private readonly Process _process;
    private readonly Task<string> _errors;
    private readonly string _partialPath;
    private readonly string _outputPath;
    private bool _completed;

    public VideoEncoder(string outputPath, int width, int height, int frameRate, string pixelFormat)
    {
        _outputPath = Path.GetFullPath(outputPath);
        if (File.Exists(_outputPath)) throw new IOException($"Output already exists: {_outputPath}");
        Directory.CreateDirectory(Path.GetDirectoryName(_outputPath)!);
        _partialPath = Path.Combine(Path.GetDirectoryName(_outputPath)!, $".{Guid.NewGuid():N}.partial.mp4");
        var start = new ProcessStartInfo(VideoRecorder.FfmpegExecutable)
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        foreach (string arg in new[]
        {
            "-hide_banner", "-loglevel", "error", "-f", "rawvideo", "-pixel_format", pixelFormat,
            "-video_size", $"{width}x{height}", "-framerate", frameRate.ToString(), "-i", "pipe:0",
            "-vf", "scale=in_range=pc:out_range=tv:out_color_matrix=bt709",
            "-an", "-c:v", "libx264", "-preset", "medium", "-crf", "20", "-pix_fmt", "yuv420p",
            "-colorspace", "bt709", "-color_trc", "bt709", "-color_primaries", "bt709",
            "-threads", "1", "-flags", "+bitexact", "-movflags", "+faststart",
            "-metadata", "creation_time=1970-01-01T00:00:00Z", "-y", _partialPath
        }) start.ArgumentList.Add(arg);
        _process = Process.Start(start) ?? throw new InvalidOperationException("Could not start FFmpeg.");
        _errors = _process.StandardError.ReadToEndAsync();
    }

    public async Task WriteAsync(byte[] pixels)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try
        {
            await _process.StandardInput.BaseStream.WriteAsync(pixels, timeout.Token);
        }
        catch (IOException ex)
        {
            throw new IOException($"FFmpeg stopped accepting frames: {await _errors.WaitAsync(timeout.Token)}", ex);
        }
    }

    public async Task CompleteAsync()
    {
        _process.StandardInput.Close();
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        await _process.WaitForExitAsync(timeout.Token);
        if (_process.ExitCode != 0) throw new InvalidOperationException($"FFmpeg failed: {await _errors}");
        File.Move(_partialPath, _outputPath);
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (!_process.HasExited) _process.Kill(entireProcessTree: true);
        await _process.WaitForExitAsync().ConfigureAwait(false);
        _process.Dispose();
        if (!_completed && File.Exists(_partialPath)) File.Delete(_partialPath);
    }
}

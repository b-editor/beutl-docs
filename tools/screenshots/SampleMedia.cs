using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using Beutl.Audio;
using Beutl.Media;
using Beutl.Media.Decoding;
using Beutl.Media.Source;

namespace Beutl.Docs.Screenshots;

// The media files of the sample projects. Like the pictures, they are made here: a sound is a synthesized WAV file,
// which the engine decodes itself, and a video is a text file that names its picture, which SampleVideoDecoder
// draws frame by frame. No FFmpeg is needed.
internal static class SampleMedia
{
    public const int SampleRate = 44100;
    private const string VideoHeader = "beutl-docs-sample-video";

    public static string WriteVideo(string folder, string name, SamplePicture picture, double seconds,
        int width = 1920, int height = 1080, long fileSize = 0)
    {
        string path = Prepare(folder, name);
        File.WriteAllText(path, string.Create(CultureInfo.InvariantCulture,
            $"{VideoHeader} {picture} {seconds} {width} {height}\n"));
        // For the places that show the size of a file.
        if (fileSize > 0)
        {
            using var file = File.OpenWrite(path);
            file.SetLength(fileSize);
        }
        return path;
    }

    public static string WritePicture(string folder, string name, SamplePicture picture, int width = 1280, int height = 720)
    {
        string path = Prepare(folder, name);
        SamplePictures.Save(picture, width, height, path);
        return path;
    }

    // Two bars of four chords at 120 BPM, with bass, an arpeggio that moves between the sides, a kick and a hi-hat.
    // It covers the whole spectrum and has a stereo image, which the audio tools need to show anything.
    public static string WriteMusic(string folder, string name, double seconds)
    {
        double[][] chords = [[220, 261.63, 329.63], [174.61, 220, 261.63], [261.63, 329.63, 392], [196, 246.94, 293.66]];
        var noise = new Random(4);
        return WriteSound(folder, name, seconds, time =>
        {
            double[] chord = chords[(int)(time / 2) % chords.Length];
            double beat = time % 0.5;
            double left = 0, right = 0;
            foreach (double note in chord)
            {
                for (int harmonic = 1; harmonic <= 9; harmonic++)
                {
                    double level = 0.075 / Math.Pow(harmonic, 1.25);
                    left += level * Math.Sin(Math.Tau * note * 0.998 * harmonic * time);
                    right += level * Math.Sin(Math.Tau * note * 1.002 * harmonic * time + 0.7);
                }
            }

            double bass = 0.2 * Math.Sin(Math.Tau * chord[0] / 2 * time) * Math.Exp(-beat * 2.2);
            double step = time % 0.125;
            int index = (int)(time / 0.125);
            double arpeggio = chord[index % 3] * (index % 4 < 2 ? 4 : 8);
            double pluck = 0.17 * Math.Exp(-step * 22) * (Math.Sin(Math.Tau * arpeggio * time)
                + 0.45 * Math.Sin(Math.Tau * arpeggio * 2 * time) + 0.2 * Math.Sin(Math.Tau * arpeggio * 3 * time));
            double pan = 0.5 + 0.42 * Math.Sin(index * 0.9);
            double kick = 0.5 * Math.Exp(-beat * 26) * Math.Sin(Math.Tau * (48 + 90 * Math.Exp(-beat * 42)) * beat);
            double hat = (noise.NextDouble() * 2 - 1) * 0.12 * Math.Exp(-((time + 0.25) % 0.5) * 48);
            return (left + bass + pluck * (1 - pan) * 1.4 + kick + hat, right + bass + pluck * pan * 1.4 + kick + hat * 0.8);
        });
    }

    // Short taps, two seconds apart.
    public static string WriteTaps(string folder, string name, double seconds) => WriteSound(folder, name, seconds, time =>
    {
        double beat = (time + 1.75) % 2;
        double sample = 0.8 * Math.Exp(-beat * 22) * Math.Sin(Math.Tau * 220 * beat);
        return (sample, sample);
    });

    // A steady tone.
    public static string WriteTone(string folder, string name, double seconds, double frequency) => WriteSound(folder, name, seconds, time =>
    {
        double sample = 0.6 * Math.Sin(Math.Tau * frequency * time);
        return (sample, sample);
    });

    // Phrases of syllables with pauses between them, for the tools that look for silence.
    public static string WriteNarration(string folder, string name, double seconds, double noise = 0)
    {
        var random = new Random(12);
        var syllables = new List<(double Start, double Length, double Pitch, double Level)>();
        for (double time = 0.25; time < seconds;)
        {
            int count = random.Next(5, 11);
            for (int i = 0; i < count && time < seconds; i++)
            {
                double length = 0.09 + random.NextDouble() * 0.15;
                syllables.Add((time, length, 118 + random.NextDouble() * 46, 0.34 + random.NextDouble() * 0.36));
                time += length + 0.015 + random.NextDouble() * 0.04;
            }
            time += 0.55 + random.NextDouble() * 0.75;
        }

        int current = 0;
        return WriteSound(folder, name, seconds, time =>
        {
            double hiss = noise * (random.NextDouble() * 2 - 1);
            while (current < syllables.Count && time > syllables[current].Start + syllables[current].Length) current++;
            if (current == syllables.Count || time < syllables[current].Start) return (hiss, hiss);
            (double start, double length, double pitch, double level) = syllables[current];
            double envelope = Math.Pow(Math.Sin(Math.PI * (time - start) / length), 0.6) * level;
            double voice = 0;
            for (int harmonic = 1; harmonic <= 12; harmonic++)
                voice += Math.Sin(Math.Tau * pitch * harmonic * time) / harmonic * (harmonic is 4 or 5 ? 1.6 : 0.8);
            double sample = envelope * voice * 0.5 + hiss;
            return (sample, sample);
        });
    }

    private static string WriteSound(string folder, string name, double seconds, Func<double, (double Left, double Right)> synthesize)
    {
        string path = Prepare(folder, name);
        int frames = (int)(seconds * SampleRate);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream, Encoding.ASCII);
        writer.Write("RIFF"u8);
        writer.Write(36 + frames * 4);
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)2);
        writer.Write(SampleRate);
        writer.Write(SampleRate * 4);
        writer.Write((short)4);
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(frames * 4);
        for (int i = 0; i < frames; i++)
        {
            (double left, double right) = synthesize(i / (double)SampleRate);
            writer.Write((short)(Math.Clamp(left, -1, 1) * short.MaxValue));
            writer.Write((short)(Math.Clamp(right, -1, 1) * short.MaxValue));
        }
        return path;
    }

    private static string Prepare(string folder, string name)
    {
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, name);
    }

    // Registered only while a sample project is open, so that the decoder settings list the desktop's decoders alone.
    public sealed class VideoDecoder : IDecoderInfo
    {
        public string Name => "Documentation sample";

        public IEnumerable<string> VideoExtensions() => [".mp4", ".mov"];

        public IEnumerable<string> AudioExtensions() => [];

        public MediaReader? Open(string file, MediaOptions options)
        {
            if (!options.StreamsToLoad.HasFlag(MediaMode.Video)) return null;
            string[] parts = (File.ReadLines(file).FirstOrDefault() ?? "").Split(' ');
            if (parts is not [VideoHeader, var picture, var seconds, var width, var height]) return null;
            return new VideoReader(Enum.Parse<SamplePicture>(picture),
                double.Parse(seconds, CultureInfo.InvariantCulture),
                new PixelSize(int.Parse(width, CultureInfo.InvariantCulture), int.Parse(height, CultureInfo.InvariantCulture)),
                options.VideoThumbnailHeight);
        }
    }

    private sealed class VideoReader(SamplePicture picture, double seconds, PixelSize size, int thumbnailHeight) : MediaReader
    {
        private const int FrameRate = 30;

        public override VideoStreamInfo VideoInfo { get; } =
            new("H.264", (long)(seconds * FrameRate), size, new Rational(FrameRate));

        public override AudioStreamInfo AudioInfo => throw new NotSupportedException();

        public override bool HasVideo => true;

        public override bool HasAudio => false;

        public override bool ReadVideo(int frame, [NotNullWhen(true)] out Ref<Bitmap>? image)
        {
            PixelSize output = thumbnailHeight > 0 && thumbnailHeight < size.Height
                ? new PixelSize(Math.Max(1, size.Width * thumbnailHeight / size.Height), thumbnailHeight)
                : size;
            image = Ref<Bitmap>.Create(new Bitmap(
                SamplePictures.Render(picture, output.Width, output.Height, frame / (double)FrameRate)));
            return true;
        }

        public override bool ReadAudio(int start, int length, [NotNullWhen(true)] out AudioBuffer? sound)
        {
            sound = null;
            return false;
        }
    }
}

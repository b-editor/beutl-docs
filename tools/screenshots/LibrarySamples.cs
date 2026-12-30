using Beutl.Audio;
using Beutl.Audio.Effects;
using Beutl.Editor.Services;
using Beutl.Engine;
using Beutl.Graphics;
using Beutl.Graphics.AudioVisualizers;
using Beutl.Graphics.Effects;
using Beutl.Graphics.Particles;
using Beutl.Graphics.Shapes;
using Beutl.Graphics.Transformation;
using Beutl.Graphics.Transitions;
using Beutl.Media;
using Beutl.Media.Source;
using Beutl.ProjectSystem;
using SkiaSharp;
using static Beutl.Docs.Screenshots.SampleProject;

namespace Beutl.Docs.Screenshots;

// What the items of the library draw: frames of a scene without any of the desktop's interface. The pictures hold no
// words of an interface language, so one picture serves every language.
internal static partial class LibrarySamples
{
    // The colors of the filter effect previews on the site.
    private const uint Teal = 0xFF5FE0D8, Pink = 0xFFFF7EB6, Sky = 0xFF66B7FF, Sand = 0xFFFFC46B, Ivory = 0xFFF8FAFC, Night = 0xFF1E1541;

    public static IReadOnlyDictionary<string, Func<string, Task>> All { get; } = new Dictionary<string, Func<string, Task>>
    {
        ["shape-rectangle"] = output => Cells(output,
            new RectShape { Width = { Value = 280 }, Height = { Value = 190 }, Fill = { Value = Solid(Teal) } },
            new RectShape { Width = { Value = 280 }, Height = { Value = 190 }, Fill = { Value = null }, Pen = { Value = Line(Pink, 12) } },
            new RectShape { Width = { Value = 280 }, Height = { Value = 190 }, Fill = { Value = Sun() }, Pen = { Value = Line(Ivory, 6) } }),
        ["shape-rounded-rectangle"] = output => Cells(output,
            Rounded(24, 0, Teal), Rounded(105, 0, Pink), Rounded(new CornerRadius(90, 0, 90, 0), 0, Sand), Rounded(60, 0, Sky), Rounded(60, 100, Sky)),
        ["shape-ellipse"] = output => Cells(output,
            new EllipseShape { Width = { Value = 210 }, Height = { Value = 210 }, Fill = { Value = Solid(Teal) } },
            new EllipseShape { Width = { Value = 320 }, Height = { Value = 170 }, Fill = { Value = Sun() } },
            new EllipseShape { Width = { Value = 190 }, Height = { Value = 190 }, Fill = { Value = null }, Pen = { Value = Line(Pink, 24) } }),
        ["shape-geometry"] = output => Cells(output,
            Path("M100 5 L128 72 L200 78 L145 125 L162 195 L100 157 L38 195 L55 125 L0 78 L72 72 Z", Sun()),
            Path("M100 190 C-30 110 10 0 100 55 C190 0 230 110 100 190 Z", Solid(Pink)),
            Path("M30 10 H210 A30 30 0 0 1 240 40 V120 A30 30 0 0 1 210 150 H110 L60 200 V150 H30 A30 30 0 0 1 0 120 V40 A30 30 0 0 1 30 10 Z", Solid(Teal)),
            Path("M0 100 Q45 -20 90 100 T180 100 T270 100", null, Line(Sky, 16, StrokeCap.Round))),
        ["shape-text"] = output => Cells(output,
            Word("Beutl", 80),
            Word("Beutl", 60, FontWeight.Light, spacing: 14),
            Stroked("Beutl", 80),
            Vertical("縦書き", 84),
            Word("<#FF7EB6>Be</color><#66B7FF>u</color><size=110>tl</size>", 72)),
        ["transform-overview"] = TransformOverview,
        ["transform-translate"] = output => Render(output, 1280, 420, async project =>
        {
            ImageSource picture = await PictureAsync(project);
            await AddAsync(project, At(Card(picture, 30), -190, -60), At(Path("M0 0 L380 120", null, new Pen
            {
                Thickness = { Value = 4 }, Brush = { Value = Solid(Ivory) }, DashArray = { Value = [3, 3] }, StrokeCap = { Value = StrokeCap.Round }
            }), 0, 0), At(Card(picture), 190, 60));
        }),
        ["transform-rotation"] = output => Transformed(output, Rotated(15), Rotated(45), Rotated(-30), Rotated(90)),
        ["transform-scale"] = output => Transformed(output,
            new ScaleTransform { Scale = { Value = 60 } }, new ScaleTransform { Scale = { Value = 125 } },
            new ScaleTransform { ScaleX = { Value = 60 }, ScaleY = { Value = 125 } }, new ScaleTransform { ScaleX = { Value = -100 } }),
        ["transform-skew"] = output => Transformed(output,
            new SkewTransform { SkewX = { Value = 20 } }, new SkewTransform { SkewX = { Value = -20 } },
            new SkewTransform { SkewY = { Value = 15 } }, new SkewTransform { SkewX = { Value = 15 }, SkewY = { Value = 15 } }),
        ["transform-rotation-3d"] = output => Transformed(output,
            new Rotation3DTransform { RotationX = { Value = 50 } }, new Rotation3DTransform { RotationY = { Value = 50 } },
            new Rotation3DTransform { RotationY = { Value = 50 }, Depth = { Value = 200 } },
            new Rotation3DTransform { RotationX = { Value = 35 }, RotationY = { Value = 35 }, RotationZ = { Value = 20 } }),
        ["container-group-decorator"] = Containers,
        ["source-backdrop"] = Backdrop,
        ["common-fill"] = Fills,
        ["common-stroke"] = Strokes,
        ["common-transform-origin"] = output => Render(output, 1280, 420, async project =>
        {
            ImageSource picture = await PictureAsync(project);
            RelativePoint[] origins = [RelativePoint.Center, RelativePoint.TopLeft, RelativePoint.BottomRight];
            for (int i = 0; i < origins.Length; i++)
            {
                double x = (i - 1) * 400;
                Drawable turned = Card(picture);
                turned.TransformOrigin.Value = origins[i];
                turned.Transform.Value = Rotated(25);
                var dot = new EllipseShape { Width = { Value = 20 }, Height = { Value = 20 }, Fill = { Value = Solid(Pink) }, Pen = { Value = Line(Ivory, 3) } };
                await AddAsync(project, At(Card(picture, 30), x), At(turned, x),
                    At(dot, x + (origins[i].Point.X - 0.5) * 256, (origins[i].Point.Y - 0.5) * 144));
            }
        }),
        ["common-blend-mode"] = BlendModes,
        ["visualizer-waveform"] = output => Visualizers(output, 6.04,
            new AudioWaveformDrawable { Shape = { Value = new LineWaveformShape { Thickness = { Value = 3 } } }, WindowSeconds = { Value = 0.04f } },
            new AudioWaveformDrawable { Shape = { Value = new FilledMirrorWaveformShape { BarWidth = { Value = 5 } } }, BarCount = { Value = 40 }, WindowSeconds = { Value = 4 } },
            new AudioWaveformDrawable { Shape = { Value = new RadialWaveformShape { InnerRadius = { Value = 70 }, BarWidth = { Value = 5 } } }, BarCount = { Value = 72 }, WindowSeconds = { Value = 2 } }),
        ["visualizer-spectrum"] = output => Visualizers(output, 6.04,
            new AudioSpectrumDrawable { Shape = { Value = new BarSpectrumShape { BarWidth = { Value = 6 } } }, BarCount = { Value = 36 } },
            new AudioSpectrumDrawable { Shape = { Value = new FilledAreaSpectrumShape { Smoothness = { Value = 100 } } }, BarCount = { Value = 36 } },
            new AudioSpectrumDrawable { Shape = { Value = new RadialSpectrumShape { InnerRadius = { Value = 70 }, BarWidth = { Value = 5 } } }, BarCount = { Value = 72 } }),
        ["visualizer-spectrogram"] = output => Visualizers(output, 7.5, new AudioSpectrogramDrawable { WindowSeconds = { Value = 6 }, FloorDb = { Value = -55 } }),
        ["particle-emitter"] = Particles,
        ["script-drawing"] = ScriptDrawing,
        ["audio-compressor"] = output => AudioEffect(output, folder => SampleMedia.WriteNarration(folder, "Narration.wav", 8), CreateCompressor()),
        ["audio-delay"] = output => AudioEffect(output, folder => SampleMedia.WriteTaps(folder, "Taps.wav", 8),
            new DelayEffect { DelayTime = { Value = 300 }, Feedback = { Value = 55 }, WetMix = { Value = 70 } }),
        ["audio-fade"] = output => AudioEffect(output, folder => SampleMedia.WriteMusic(folder, "Music.wav", 8),
            new FadeEffect { FadeIn = { Value = MediaTime.FromSeconds(2.5) }, FadeOut = { Value = MediaTime.FromSeconds(2.5) } }),
        ["audio-gate"] = output => AudioEffect(output, folder => SampleMedia.WriteNarration(folder, "Narration.wav", 8, 0.05),
            new GateEffect { Threshold = { Value = -24 } }),
        ["audio-limiter"] = output => AudioEffect(output, folder => SampleMedia.WriteMusic(folder, "Music.wav", 8),
            new LimiterEffect { Threshold = { Value = -6 }, MakeupGain = { Value = 6 } }),
        ["audio-noise-reduction"] = output => AudioEffect(output, folder => SampleMedia.WriteNarration(folder, "Narration.wav", 8, 0.05),
            new NoiseReductionEffect { Reduction = { Value = 24 } }),
        ["audio-time-stretch"] = output => AudioEffect(output, folder => SampleMedia.WriteNarration(folder, "Narration.wav", 8),
            new TimeStretchEffect { Speed = { Value = 200 } }),
        ["audio-pitch-shift"] = output => AudioEffect(output, folder => SampleMedia.WriteTone(folder, "Tone.wav", 8, 1000), new PitchShiftEffect { Semitones = { Value = 12 } }, spectrogram: true),
        ["audio-ring-modulator"] = output => AudioEffect(output, folder => SampleMedia.WriteTone(folder, "Tone.wav", 8, 1000), new RingModulatorEffect { Frequency = { Value = 440 } }, spectrogram: true),
        ["audio-vibrato"] = output => AudioEffect(output, folder => SampleMedia.WriteTone(folder, "Tone.wav", 8, 1000), new VibratoEffect { Rate = { Value = 2 }, Depth = { Value = 20 } }, spectrogram: true),
        ["transition-cross-dissolve"] = output => Transition(output, new CrossDissolveTransition()),
        ["transition-fade"] = output => Transition(output, new FadeTransition(), 0.38),
        ["transition-dip-to-color"] = output => Transition(output, new DipToColorTransition(), 0.38),
        ["transition-wipe"] = output => Transition(output, new WipeTransition()),
        ["transition-iris"] = output => Transition(output, new IrisTransition()),
        ["transition-split"] = output => Transition(output, new SplitTransition()),
        ["transition-blinds"] = output => Transition(output, new BlindsTransition()),
        ["transition-checkerboard"] = output => Transition(output, new CheckerboardTransition()),
        ["transition-push"] = output => Transition(output, new PushTransition()),
        ["transition-slide"] = output => Transition(output, new SlideTransition()),
        ["transition-cross-zoom"] = output => Transition(output, new ZoomTransition()),
        ["transition-zoom-blur"] = output => Transition(output, new ZoomBlurTransition(), 0.4),
        ["transition-whip-pan"] = output => Transition(output, new WhipPanTransition(), 0.35),
        ["transition-glitch"] = output => Transition(output, new GlitchTransition()),
        ["transition-light-leak"] = output => Transition(output, new LightLeakTransition()),
        ["object-cube"] = output => Objects(output, Cube(200, 200, 200, Teal), Cube(300, 120, 200, Sand), Cube(110, 230, 110, Pink)),
        ["object-sphere"] = output => Objects(output, Sphere(110, 32, 16, Teal), Sphere(110, 10, 6, Sand), Sphere(110, 32, 16, Pink, metallic: 1)),
        ["object-cone"] = output => Objects(output, Cone(100, 220, 32, true, Teal), Cone(120, 200, 4, true, Sand), Cone(100, 220, 32, false, Pink)),
        ["object-cylinder"] = output => Objects(output, Cylinder(90, 200, 32, true, Teal), Cylinder(100, 180, 6, true, Sand), Cylinder(90, 200, 32, false, Pink)),
        ["object-capsule"] = output => Objects(output, Capsule(55, 220, Teal), Capsule(90, 240, Sand), Capsule(35, 260, Pink)),
        ["object-torus"] = output => Objects(output, Torus(90, 22, 48, Teal), Torus(75, 42, 48, Sand), Torus(90, 24, 6, Pink)),
        ["object-plane"] = Plane,
        ["object-drawable"] = DrawableObject,
        ["object-extrusion"] = Extrusions,
        ["object-model"] = Model,
        ["object-overview"] = AllObjects,
        ["scene-skybox"] = SkyboxScene,
        ["scene-depth-of-field"] = DepthOfField,
        ["scene-ambient-occlusion"] = AmbientOcclusion,
        ["light-directional"] = output => Lights(output, 0),
        ["light-point"] = output => Lights(output, 1),
        ["light-spot"] = output => Lights(output, 2),
    };

    // Renders one frame of a scene of the given size, on the background of the filter effect previews.
    private static async Task Render(string output, int width, int height, Func<SampleProject, Task> build, double seconds = 1, bool background = true)
    {
        await using var project = await SampleProject.Create();
        project.Scene.FrameSize.Value = new PixelSize(width, height);
        if (background)
        {
            await AddAsync(project, new RectShape
            {
                Width = { Value = width }, Height = { Value = height }, Fill = { Value = Solid(Night) }
            });
        }
        await build(project);
        project.Editor.HistoryManager.Commit();
        project.Seek(seconds);
        Scenarios.Settle();
        using Bitmap frame = await project.Editor.Player.DrawFrameAtFullScale();
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output)!);
        using Bitmap converted = frame.Convert(BitmapColorType.Bgra8888, BitmapAlphaType.Premul, BitmapColorSpace.Srgb);
        converted.Save(output, EncodedImageFormat.Png);
    }

    private static async Task AddAsync(SampleProject project, params EngineObject[] items)
    {
        foreach (EngineObject item in items)
            await project.AddObjectAsync(item, item.GetType().Name, 0, 8, project.Scene.Children.Count);
    }

    // Items side by side at even distances.
    private static Task Cells(string output, params Drawable[] items) => Render(output, 1280, 340, project => CellsAsync(project, 1280, items));

    private static Task CellsAsync(SampleProject project, double width, params Drawable[] items)
        => AddAsync(project, [.. items.Select((item, index) => At(item, (index - (items.Length - 1) / 2d) * (width - 40) / items.Length))]);

    // Moves an item from the center of the frame, after its own transform.
    private static Drawable At(Drawable item, double x, double y = 0)
    {
        var place = new TranslateTransform { X = { Value = (float)x }, Y = { Value = (float)y } };
        var group = new TransformGroup();
        group.Children.Add(place);
        if (item.Transform.Value is TransformGroup own) foreach (Transform child in own.Children.ToArray()) { own.Children.Remove(child); group.Children.Add(child); }
        else if (item.Transform.Value is { } transform) { item.Transform.Value = null; group.Children.Add(transform); }
        item.Transform.Value = group;
        return item;
    }

    private static SolidColorBrush Solid(uint color) => new(color);

    private static LinearGradientBrush Sun() => Gradient(0xFFFFE27A, 0xFFFF7B5C);

    private static LinearGradientBrush Gradient(params uint[] colors) => WithStops(new LinearGradientBrush(), colors);

    private static T WithStops<T>(T brush, params uint[] colors) where T : GradientBrush
    {
        for (int i = 0; i < colors.Length; i++)
            brush.GradientStops.Add(new GradientStop(Color.FromUInt32(colors[i]), i / (float)Math.Max(1, colors.Length - 1)));
        return brush;
    }

    private static Pen Line(uint color, float thickness, StrokeCap cap = StrokeCap.Flat, StrokeJoin join = StrokeJoin.Miter)
        => new() { Brush = { Value = Solid(color) }, Thickness = { Value = thickness }, StrokeCap = { Value = cap }, StrokeJoin = { Value = join } };

    private static RoundedRectShape Rounded(CornerRadius radius, float smoothing, uint color) => new()
    {
        Width = { Value = 210 }, Height = { Value = 210 }, CornerRadius = { Value = radius }, Smoothing = { Value = smoothing }, Fill = { Value = Solid(color) }
    };

    private static RoundedRectShape Rounded(float radius, float smoothing, uint color) => Rounded(new CornerRadius(radius), smoothing, color);

    private static GeometryShape Path(string data, Brush? fill, Pen? pen = null)
        => new() { Data = { Value = PathGeometry.Parse(data) }, Fill = { Value = fill }, Pen = { Value = pen } };

    private static TextBlock Word(string text, float size, FontWeight weight = FontWeight.Bold, float spacing = 0)
    {
        TextBlock block = CreateText(text, size);
        block.FontWeight.Value = weight;
        block.LetterSpacing.Value = spacing * 100 / size; // LetterSpacing is a percent of the size
        block.Fill.Value = Solid(Ivory);
        return block;
    }

    private static TextBlock Stroked(string text, float size)
    {
        TextBlock block = Word(text, size);
        block.Fill.Value = null;
        block.Pen.Value = Line(Teal, 4);
        return block;
    }

    private static TextBlock Vertical(string text, float size)
    {
        TextBlock block = Word(text, size);
        block.WritingMode.Value = WritingMode.VerticalRl;
        block.Fill.Value = Sun();
        return block;
    }

    private static RotationTransform Rotated(float degrees) => new() { Rotation = { Value = degrees } };

    private static Task<ImageSource> PictureAsync(SampleProject project, SamplePicture picture = SamplePicture.Meadow)
    {
        var source = new ImageSource();
        source.ReadFrom(new Uri(SampleMedia.WritePicture(project.MediaFolder, $"{picture}.png", picture)));
        return Task.FromResult(source);
    }

    // A picture on a card, which shows how far something turned, moved or bent it.
    private static RoundedRectShape Card(ImageSource picture, float opacity = 100, float width = 256) => new()
    {
        Width = { Value = width }, Height = { Value = width * 9 / 16 }, CornerRadius = { Value = new CornerRadius(12) }, Opacity = { Value = opacity },
        Fill = { Value = new ImageBrush { Source = { Value = picture }, Stretch = { Value = Stretch.Fill } } }
    };

    // One card per transform, over a faint one that shows where it was.
    private static Task Transformed(string output, params Transform[] transforms) => Render(output, 1280, 420, async project =>
    {
        ImageSource picture = await PictureAsync(project);
        double step = 1240d / transforms.Length;
        for (int i = 0; i < transforms.Length; i++)
        {
            double x = (i - (transforms.Length - 1) / 2d) * step;
            Drawable card = Card(picture, width: 220);
            card.Transform.Value = transforms[i];
            await AddAsync(project, At(Card(picture, 30, 220), x), At(card, x));
        }
    });

    private static Task TransformOverview(string output) => Transformed(output,
        new TranslateTransform { X = { Value = 26 }, Y = { Value = -70 } }, Rotated(25), new ScaleTransform { Scale = { Value = 65 } },
        new SkewTransform { SkewX = { Value = 20 } }, new Rotation3DTransform { RotationY = { Value = 50 } });

    // The same three children in a group, which turns them as one, and in a decorator, which turns each by itself.
    private static Task Containers(string output) => Render(output, 1280, 420, async project =>
    {
        await AddAsync(project, At(Fill(new DrawableGroup { Opacity = { Value = 25 } }), -310), At(Fill(new DrawableGroup { Transform = { Value = Rotated(30) } }), -310),
            At(Fill(new DrawableGroup { Opacity = { Value = 25 } }), 310), At(Fill(new DrawableDecorator { Transform = { Value = Rotated(30) } }), 310));

        static Drawable Fill(Drawable container)
        {
            IListProperty<Drawable> children = container is DrawableGroup group ? group.Children : ((DrawableDecorator)container).Children;
            uint[] colors = [Teal, Sand, Pink];
            for (int i = 0; i < colors.Length; i++)
                children.Add(At(new RectShape { Width = { Value = 110 }, Height = { Value = 110 }, Fill = { Value = Solid(colors[i]) } }, (i - 1) * 150));
            return container;
        }
    });

    // A backdrop above a picture, blurred and cut to a panel: frosted glass.
    private static Task Backdrop(string output) => Render(output, 1280, 540, async project =>
    {
        ImageSource picture = await PictureAsync(project, SamplePicture.Lake);
        var effects = new FilterEffectGroup();
        effects.Children.Add(new Blur { Sigma = { Value = new Size(18, 18) } });
        effects.Children.Add(new Clipping { Left = { Value = Side(340) }, Right = { Value = Side(340) }, Top = { Value = Side(150) }, Bottom = { Value = Side(150) } });
        await AddAsync(project,
            new RectShape { Width = { Value = 1280 }, Height = { Value = 540 }, Fill = { Value = new ImageBrush { Source = { Value = picture }, Stretch = { Value = Stretch.UniformToFill } } } },
            new SourceBackdrop { FilterEffect = { Value = effects } },
            new RectShape { Width = { Value = 600 }, Height = { Value = 240 }, Fill = { Value = Solid(0x30FFFFFF) }, Pen = { Value = Line(0x80FFFFFF, 2) } },
            Word("Beutl", 110));

        // The blur makes the picture three sigmas larger on every side.
        static float Side(float inset) => inset + 3 * 18;
    }, background: false);

    private static Task Fills(string output) => Render(output, 1280, 340, async project =>
    {
        Brush[] brushes =
        [
            Solid(Teal), Sun(), WithStops(new RadialGradientBrush(), Ivory, Pink, 0xFF6D28D9), WithStops(new ConicGradientBrush(), Teal, Sky, Pink, Sand, Teal),
            new ImageBrush { Source = { Value = await PictureAsync(project) }, Stretch = { Value = Stretch.UniformToFill } },
            new PerlinNoiseBrush { BaseFrequencyX = { Value = 1.5f }, BaseFrequencyY = { Value = 1.5f }, Octaves = { Value = 4 } }
        ];
        await CellsAsync(project, 1280, [.. brushes.Select(brush => (Drawable)new RoundedRectShape
        {
            Width = { Value = 180 }, Height = { Value = 180 }, CornerRadius = { Value = new CornerRadius(28) }, Fill = { Value = brush }
        })]);
    });

    // Caps, joins, dashes, the side of the outline, and a trimmed outline.
    private static Task Strokes(string output) => Render(output, 1280, 460, async project =>
    {
        const string Corner = "M0 100 L70 0 L140 100";
        StrokeCap[] caps = [StrokeCap.Flat, StrokeCap.Round, StrokeCap.Square];
        StrokeJoin[] joins = [StrokeJoin.Miter, StrokeJoin.Round, StrokeJoin.Bevel];
        StrokeAlignment[] sides = [StrokeAlignment.Inside, StrokeAlignment.Center, StrokeAlignment.Outside];
        for (int i = 0; i < 3; i++)
        {
            double x = (i - 1) * 200;
            await AddAsync(project,
                At(Path("M0 0 H120", null, Line(Teal, 28, caps[i])), x - 330, -115), At(Path("M0 0 H120", null, Line(0xFF134E4A, 2)), x - 330, -115),
                At(Path(Corner, null, Line(Sand, 28, StrokeCap.Flat, joins[i])), x + 330, -115),
                At(new RectShape { Width = { Value = 110 }, Height = { Value = 110 }, Fill = { Value = Solid(0xFF3B2F73) }, Pen = { Value = Side(sides[i]) } }, x - 330, 90));
        }
        Pen dashes = Line(Sky, 10, StrokeCap.Round), trimmed = Line(Sky, 14, StrokeCap.Round);
        dashes.DashArray.Value = [2, 2];
        trimmed.TrimEnd.Value = 65;
        await AddAsync(project, At(new EllipseShape { Width = { Value = 160 }, Height = { Value = 160 }, Fill = { Value = null }, Pen = { Value = dashes } }, 200, 90),
            At(new EllipseShape { Width = { Value = 160 }, Height = { Value = 160 }, Fill = { Value = null }, Pen = { Value = trimmed } }, 460, 90));

        static Pen Side(StrokeAlignment side)
        {
            Pen pen = Line(Pink, 16);
            pen.StrokeAlignment.Value = side;
            return pen;
        }
    });

    // Two rows of four, in the order the page lists them.
    private static Task BlendModes(string output) => Render(output, 1280, 480, async project =>
    {
        ImageSource picture = await PictureAsync(project);
        BlendMode[] modes = [BlendMode.SrcOver, BlendMode.Multiply, BlendMode.Screen, BlendMode.Overlay, BlendMode.Darken, BlendMode.Lighten, BlendMode.ColorDodge, BlendMode.Difference];
        for (int i = 0; i < modes.Length; i++)
        {
            double x = (i % 4 - 1.5) * 310, y = i < 4 ? -115 : 115;
            var disc = new EllipseShape { Width = { Value = 130 }, Height = { Value = 130 }, Fill = { Value = Gradient(Pink, Sand) }, BlendMode = { Value = modes[i] } };
            await AddAsync(project, At(Card(picture, width: 280), x, y), At(disc, x, y));
        }
    });

    private static Task Visualizers(string output, double seconds, params AudioVisualizerDrawable[] items) => Render(output, 1280, 380, async project =>
    {
        var source = new SoundSource();
        source.ReadFrom(new Uri(SampleMedia.WriteMusic(project.MediaFolder, "Music.wav", 8)));
        uint[] colors = [Teal, Sand, Pink];
        for (int i = 0; i < items.Length; i++)
        {
            items[i].Source.Value = new SourceSound { Source = { Value = source } };
            items[i].Fill.Value = items.Length == 1 ? Solid(Sand) : Solid(colors[i]);
            bool radial = items.Length > 1 && i == 2;
            items[i].Width.Value = items.Length == 1 ? 1180 : radial ? 320 : 380;
            items[i].Height.Value = items.Length == 1 ? 300 : radial ? 320 : 200;
        }
        await CellsAsync(project, 1280, items);
    }, seconds);

    internal static CompressorEffect CreateCompressor()
        => new() { Threshold = { Value = -26 }, Ratio = { Value = 8 }, MakeupGain = { Value = 9 } };

    // The same sound without an effect, above, and with it, below.
    private static Task AudioEffect(string output, Func<string, string> write, AudioEffect effect, bool spectrogram = false) => Render(output, 1280, 400, async project =>
    {
        var source = new SoundSource();
        source.ReadFrom(new Uri(write(project.MediaFolder)));
        await AddAsync(project, At(Draw(null, Teal), 0, -98), At(Draw(effect, Sand), 0, 98),
            new RectShape { Width = { Value = 1200 }, Height = { Value = 2 }, Fill = { Value = Solid(0x40FFFFFF) } });

        AudioVisualizerDrawable Draw(AudioEffect? applied, uint color)
        {
            AudioVisualizerDrawable picture = spectrogram
                ? new AudioSpectrogramDrawable { WindowSeconds = { Value = 4 }, FftSize = { Value = 2048 }, FloorDb = { Value = -50 } }
                : new AudioWaveformDrawable { Shape = { Value = new FilledMirrorWaveformShape { BarWidth = { Value = 3 } } }, BarCount = { Value = 240 }, WindowSeconds = { Value = 8 } };
            picture.Source.Value = new SourceSound { Source = { Value = source }, Effect = { Value = applied } };
            picture.Width.Value = 1200;
            picture.Height.Value = 160;
            picture.Fill.Value = Solid(color);
            return picture;
        }
    }, 4);

    // The script of the example on the page.
    private static Task ScriptDrawing(string output) => Render(output, 1280, 480, project => AddAsync(project, new CSharpScriptDrawable
    {
        Script =
        {
            Value = """
                var count = 48;
                Canvas.Translate(Width / 2, Height / 2);
                Canvas.LineWidth = 10;
                Canvas.LineCap = StrokeCap.Round;
                for (int i = 0; i < count; i++)
                {
                    var wave = 0.5f + 0.5f * (float)Math.Sin(i * 0.8 + Time * 4);
                    Canvas.StrokeStyle = i % 2 == 0 ? Colors.Turquoise : Colors.HotPink;
                    Canvas.BeginPath();
                    Canvas.MoveTo(0, -90);
                    Canvas.LineTo(0, -110 - 90 * wave);
                    Canvas.Stroke();
                    Canvas.Rotate(2 * Math.PI / count);
                }
                """
        }
    }));

    // Sparks, confetti and snow.
    private static Task Particles(string output) => Render(output, 1280, 480, async project =>
    {
        var sparks = new ParticleEmitter
        {
            EmissionRate = { Value = 160 }, Lifetime = { Value = 1.6f }, LifetimeRandom = { Value = 0.5f }, Speed = { Value = 420 }, SpeedRandom = { Value = 120 },
            Spread = { Value = 40 }, Gravity = { Value = 420 }, ParticleSize = { Value = 8 }, SizeRandom = { Value = 5 }, ParticleDrawable = { Value = Dot(16) },
            ParticleColor = { Value = Color.FromUInt32(0xFFFFE27A) }, UseEndColor = { Value = true }, EndColor = { Value = Color.FromUInt32(0xFFFF5A3C) },
            EndSizeMultiplier = { Value = 0.3f }
        };
        var confetti = new ParticleEmitter
        {
            EmitterShape = { Value = EmitterShape.Line }, EmitterWidth = { Value = 330 }, EmissionRate = { Value = 45 }, Lifetime = { Value = 3 }, Speed = { Value = 140 }, SpeedRandom = { Value = 60 },
            Direction = { Value = 90 }, Spread = { Value = 30 }, Gravity = { Value = 20 }, ParticleSize = { Value = 9 }, SizeRandom = { Value = 3 },
            ParticleDrawable = { Value = new RectShape { Width = { Value = 24 }, Height = { Value = 14 }, Fill = { Value = Solid(Ivory) } } },
            InitialRotationRandom = { Value = 360 }, AngularVelocity = { Value = 180 }, ParticleColor = { Value = Color.FromUInt32(Pink) }, EndOpacityMultiplier = { Value = 0.8f },
            PrewarmDuration = { Value = MediaTime.FromSeconds(3) }
        };
        var snow = new ParticleEmitter
        {
            EmitterShape = { Value = EmitterShape.Box }, EmitterWidth = { Value = 330 }, EmitterHeight = { Value = 380 }, EmissionRate = { Value = 40 }, Lifetime = { Value = 4 },
            Speed = { Value = 30 }, SpeedRandom = { Value = 20 }, Direction = { Value = 90 }, Spread = { Value = 60 }, Gravity = { Value = 6 },
            TurbulenceStrength = { Value = 30 }, ParticleSize = { Value = 8 }, SizeRandom = { Value = 6 }, ParticleDrawable = { Value = Dot(14) }, EndOpacityMultiplier = { Value = 0.2f },
            PrewarmDuration = { Value = MediaTime.FromSeconds(4) }
        };
        await AddAsync(project, At(sparks, -420, 200), At(confetti, 0, -220), At(snow, 420));

        static EllipseShape Dot(float size) => new() { Width = { Value = size }, Height = { Value = size }, Fill = { Value = Solid(0xFFFFFFFF) } };
    }, 2);

    // Halfway through a transition from a night city to a meadow.
    private static async Task Transition(string output, ClipTransition transition, double progress = 0.5)
    {
        await using var project = await SampleProject.Create();
        project.Scene.FrameSize.Value = new PixelSize(480, 270);
        // Shows wherever the transition makes both clips transparent.
        await AddAsync(project, new RectShape { Width = { Value = 480 }, Height = { Value = 270 }, Fill = { Value = Solid(Night) } });
        Element outgoing = await AddClipAsync(SamplePicture.City, 0), incoming = await AddClipAsync(SamplePicture.Meadow, 4);
        var attributes = project.Service<IElementAttributeService>();
        attributes.ApplyTransition(incoming, ElementEdge.Start, transition.GetType());
        attributes.SetTransitionDuration(outgoing, ElementEdge.End, MediaTime.FromSeconds(1));
        attributes.SetTransitionDuration(incoming, ElementEdge.Start, MediaTime.FromSeconds(1));
        project.Editor.HistoryManager.Commit();
        project.Seek(3 + progress * 2);
        Scenarios.Settle();
        using Bitmap frame = await project.Editor.Player.DrawFrameAtFullScale();
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output)!);
        using Bitmap converted = frame.Convert(BitmapColorType.Bgra8888, BitmapAlphaType.Premul, BitmapColorSpace.Srgb);
        converted.Save(output, EncodedImageFormat.Png);

        async Task<Element> AddClipAsync(SamplePicture picture, double start) => await project.AddObjectAsync(new RectShape
        {
            Width = { Value = 480 }, Height = { Value = 270 },
            Fill = { Value = new ImageBrush { Source = { Value = await PictureAsync(project, picture) }, Stretch = { Value = Stretch.Fill } } }
        }, picture.ToString(), start, 4, 1);
    }
}

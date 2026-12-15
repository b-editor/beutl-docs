using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Beutl;
using Beutl.Animation;
using Beutl.Animation.Animators;
using Beutl.Animation.Easings;
using Beutl.Composition;
using Beutl.Configuration;
using Beutl.Engine;
using Beutl.Graphics;
using Beutl.Graphics.Effects;
using Beutl.Graphics.Rendering;
using Beutl.Graphics.Rendering.Requests;
using Beutl.Graphics.Shapes;
using Beutl.Graphics.Transformation;
using Beutl.Media;
using Beutl.Media.Source;
using Beutl.NodeGraph;
using Beutl.NodeGraph.Nodes;
using Beutl.Threading;
using SkiaSharp;

namespace Beutl.Docs.EffectPreview;

internal static class Program
{
    private const int Width = 480;
    private const int Height = 270;

    public static int Main()
    {
        var utf8 = new UTF8Encoding(false);
        using var stdin = new StreamReader(Console.OpenStandardInput(), utf8);
        using var stdout = Console.OpenStandardOutput();
        byte[] ready = Encoding.ASCII.GetBytes("READY\n");
        stdout.Write(ready);
        stdout.Flush();

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            try
            {
                Console.Error.WriteLine(e.ExceptionObject);
            }
            catch
            {
                // Nothing useful can be done if stderr is gone.
            }
        };

        string? line;
        while ((line = stdin.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string id = "0";
            try
            {
                using JsonDocument doc = JsonDocument.Parse(line);
                JsonElement root = doc.RootElement;
                id = root.TryGetProperty("id", out JsonElement idElement)
                    ? idElement.ToString()
                    : "0";
                if (root.TryGetProperty("image", out JsonElement imageElement))
                {
                    string? base64 = imageElement.ValueKind == JsonValueKind.Null
                        ? null
                        : imageElement.GetString() ?? throw new ArgumentException("Invalid image payload.");
                    RenderThread.Dispatcher.Invoke(() => SetImage(base64));
                    byte[] imageHeader = Encoding.ASCII.GetBytes($"OK {id} 0 0 0\n");
                    stdout.Write(imageHeader);
                    stdout.Flush();
                    continue;
                }

                string effectName = root.GetProperty("effect").GetString()
                    ?? throw new ArgumentException("Missing effect name.");
                bool gpu = root.TryGetProperty("gpu", out JsonElement gpuElement)
                    && gpuElement.ValueKind == JsonValueKind.True;
                string sceneName = root.TryGetProperty("scene", out JsonElement sceneElement)
                    && sceneElement.ValueKind == JsonValueKind.String
                    ? sceneElement.GetString() ?? "default"
                    : "default";
                double timeSeconds = root.TryGetProperty("time", out JsonElement timeElement)
                    && timeElement.ValueKind == JsonValueKind.Number
                    ? timeElement.GetDouble()
                    : 0;
                double frameRate = root.TryGetProperty("frameRate", out JsonElement rateElement)
                    && rateElement.ValueKind == JsonValueKind.Number
                    ? rateElement.GetDouble()
                    : 24;
                Dictionary<string, JsonElement> parameters = [];
                if (root.TryGetProperty("params", out JsonElement paramsElement))
                {
                    foreach (JsonProperty property in paramsElement.EnumerateObject())
                        parameters[property.Name] = property.Value.Clone();
                }

                byte[] pixels = RenderFrame(effectName, parameters, gpu, sceneName, timeSeconds, frameRate);
                byte[] header = Encoding.ASCII.GetBytes(
                    $"OK {id} {Width} {Height} {pixels.Length}\n");
                stdout.Write(header);
                stdout.Write(pixels);
                stdout.Flush();
            }
            catch (Exception ex)
            {
                string message = ex.GetBaseException().Message.Replace('\r', ' ').Replace('\n', ' ');
                byte[] payload = Encoding.UTF8.GetBytes(message);
                string header = $"ERR {id} {Convert.ToBase64String(payload)}\n";
                byte[] bytes = Encoding.ASCII.GetBytes(header);
                stdout.Write(bytes);
                stdout.Flush();
            }
        }

        return 0;
    }

    private const string UploadedImagePath = "/tmp/beutl-preview-image.png";
    private const string SampleLutPath = "/tmp/beutl-preview-lut.cube";
    private static readonly Dictionary<string, Scene> s_scenes = [];
    private static bool s_hasUploadedImage;
    private static int s_imageVersion;
    private static FontManager? s_fontManager;
    private static Renderer? s_gpuRenderer;

    private sealed class Scene
    {
        public required string Name { get; init; }
        public required DrawableGroup Root { get; init; }
        public required Drawable EffectOwner { get; init; }
        public required DrawableGroup UploadParent { get; init; }
        public required IReadOnlyList<Drawable> SampleElements { get; init; }
        public SourceImage? UploadedImage { get; set; }
        public int AppliedImageVersion { get; set; } = -1;
    }

    private static void SetImage(string? base64Png)
    {
        if (base64Png is null)
        {
            s_hasUploadedImage = false;
        }
        else
        {
            byte[] bytes = Convert.FromBase64String(base64Png);
            File.WriteAllBytes(UploadedImagePath, bytes);
            s_hasUploadedImage = true;
        }

        s_imageVersion++;
    }

    private static Scene EnsureScene(string sceneName)
    {
        string key = string.IsNullOrWhiteSpace(sceneName) ? "default" : sceneName;
        if (!s_scenes.TryGetValue(key, out Scene? scene))
        {
            scene = CreateScene(key);
            s_scenes[key] = scene;
        }

        ApplyImageState(scene);
        return scene;
    }

    private static void ApplyImageState(Scene scene)
    {
        if (scene.AppliedImageVersion == s_imageVersion)
            return;

        scene.AppliedImageVersion = s_imageVersion;
        bool useUpload = s_hasUploadedImage;
        foreach (Drawable sample in scene.SampleElements)
        {
            sample.IsEnabled.Value = !useUpload;
        }

        if (!useUpload)
        {
            if (scene.UploadedImage is not null)
                scene.UploadedImage.IsEnabled.Value = false;
            return;
        }

        if (scene.UploadedImage is not null)
            scene.UploadParent.Children.Remove(scene.UploadedImage);

        var source = new ImageSource();
        source.ReadFrom(new Uri($"file://{UploadedImagePath}"));
        var image = new SourceImage
        {
            Source = { Value = source },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
        };
        scene.UploadParent.Children.Add(image);
        scene.UploadedImage = image;
    }

    private static Scene CreateScene(string name)
    {
        DrawableGroup root = CreateRoot();
        switch (name)
        {
            case "motion":
            {
                DrawableGroup effectHost = CreateGroup();
                DrawableGroup motionGroup = CreateGroup();
                motionGroup.Transform.Value = BuildMotionTransform();
                DrawableGroup artwork = CreateArtworkGroup();
                motionGroup.Children.Add(artwork);
                effectHost.Children.Add(motionGroup);
                root.Children.Add(effectHost);
                return new Scene
                {
                    Name = name,
                    Root = root,
                    EffectOwner = effectHost,
                    UploadParent = motionGroup,
                    SampleElements = [artwork],
                };
            }
            case "parts":
            {
                DrawableGroup partsGroup = CreateGroup();
                BuildPartsScene(partsGroup);
                root.Children.Add(partsGroup);
                return new Scene
                {
                    Name = name,
                    Root = root,
                    EffectOwner = partsGroup,
                    UploadParent = partsGroup,
                    SampleElements = partsGroup.Children.ToArray(),
                };
            }
            case "text":
            {
                TextBlock text = BuildTextSample();
                root.Children.Add(text);
                return new Scene
                {
                    Name = name,
                    Root = root,
                    EffectOwner = text,
                    UploadParent = root,
                    SampleElements = [text],
                };
            }
            default:
            {
                DrawableGroup effectHost = CreateGroup();
                DrawableGroup artwork = CreateArtworkGroup();
                effectHost.Children.Add(artwork);
                root.Children.Add(effectHost);
                return new Scene
                {
                    Name = "default",
                    Root = root,
                    EffectOwner = effectHost,
                    UploadParent = effectHost,
                    SampleElements = [artwork],
                };
            }
        }
    }

    private static DrawableGroup CreateRoot()
    {
        var root = CreateGroup();
        root.Children.Add(BuildBackdrop());
        return root;
    }

    private static DrawableGroup CreateGroup() => new()
    {
        AlignmentX = { Value = AlignmentX.Left },
        AlignmentY = { Value = AlignmentY.Top },
    };

    private static DrawableGroup CreateArtworkGroup()
    {
        // The artwork lives in an inner group that is recorded as one isolated layer. The effect host
        // wraps that layer, so effects that work on a single input target (clipping, shadows, custom
        // effects) see the whole artwork instead of each shape separately.
        var artwork = new DrawableGroup
        {
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
            Opacity = { Value = 99.9f },
        };
        BuildArtwork(artwork);
        return artwork;
    }

    private static Transform BuildMotionTransform()
    {
        var translate = new TranslateTransform();
        var animation = new KeyFrameAnimation<float>();
        animation.KeyFrames.Add(new KeyFrame<float>
        {
            KeyTime = { Value = MediaTime.Zero },
            Value = { Value = -40f },
            Easing = { Value = new LinearEasing() },
        }, out _);
        animation.KeyFrames.Add(new KeyFrame<float>
        {
            KeyTime = { Value = MediaTime.FromSeconds(1.2) },
            Value = { Value = 40f },
            Easing = { Value = new LinearEasing() },
        }, out _);
        translate.X.SetKeyFrameAnimation(animation);
        return translate;
    }

    private static void BuildPartsScene(DrawableGroup subject)
    {
        Color[] colors =
        [
            Color.FromRgb(255, 126, 176),
            Color.FromRgb(255, 208, 76),
            Color.FromRgb(102, 232, 255),
            Color.FromRgb(48, 211, 199),
            Color.FromRgb(160, 160, 255),
            Color.FromRgb(244, 122, 92),
            Color.FromRgb(120, 224, 150),
            Color.FromRgb(255, 179, 77),
        ];
        for (int i = 0; i < colors.Length; i++)
        {
            float x = 32 + (i % 4) * 108;
            float y = i < 4 ? 42 : 148;
            Drawable shape = i % 2 == 0
                ? new EllipseShape
                {
                    Width = { Value = 78 },
                    Height = { Value = 78 },
                    Fill = { Value = new SolidColorBrush(colors[i]) },
                    AlignmentX = { Value = AlignmentX.Left },
                    AlignmentY = { Value = AlignmentY.Top },
                    Transform = { Value = new TranslateTransform(x, y) },
                }
                : new RectShape
                {
                    Width = { Value = 78 },
                    Height = { Value = 78 },
                    Fill = { Value = new SolidColorBrush(colors[i]) },
                    AlignmentX = { Value = AlignmentX.Left },
                    AlignmentY = { Value = AlignmentY.Top },
                    Transform = { Value = new TranslateTransform(x, y) },
                };
            subject.Children.Add(shape);
        }
    }

    private static TextBlock BuildTextSample() => new()
    {
        Text = { Value = "MOTION" },
        Size = { Value = 68 },
        FontFamily = { Value = new FontFamily("Roboto") },
        Fill = { Value = new SolidColorBrush(Color.FromArgb(255, 255, 244, 225)) },
        SplitByCharacters = { Value = true },
        TextAlignment = { Value = TextAlignment.Center },
        AlignmentX = { Value = AlignmentX.Left },
        AlignmentY = { Value = AlignmentY.Top },
    };

    private static FontManager GetFontManager()
    {
        if (s_fontManager is null)
        {
            var config = new FontConfig();
            config.FontDirectories.Clear();
            config.FontDirectories.Add("/mnt/app");
            s_fontManager = new FontManager(config);
        }

        return s_fontManager;
    }

    private static byte[] RenderFrame(
        string effectName,
        Dictionary<string, JsonElement> parameters,
        bool gpu,
        string sceneName,
        double timeSeconds,
        double frameRate)
    {
        return RenderThread.Dispatcher.Invoke(() =>
        {
            Scene scene = EnsureScene(sceneName);
            FilterEffect effect = CreateEffect(effectName);
            ApplyParameters(effect, parameters);
            scene.EffectOwner.FilterEffect.Value = effect;

            MediaTime time = MediaTime.FromSeconds(timeSeconds);
            long rate = (long)Math.Round(frameRate);
            Rational rationalRate = new(rate > 0 ? rate : 24, 1);
            if (gpu)
                return RenderGpuFrame(scene, time, rationalRate);

            var context = new CompositionContext(time) { FrameRate = rationalRate };
            if (scene.Name == "text")
                context.Fonts = GetFontManager();

            using var resource = (Drawable.Resource)scene.Root.ToResource(context);
            using var target = new CpuRenderTarget(Width, Height);
            using var canvas = new ImmediateCanvas(target, RenderIntent.Delivery, 1f,
                logicalSize: new Size(Width, Height));
            canvas.Clear(Colors.Transparent);

            using var node = new DrawableRenderNode(resource);
            using (var graphics = new GraphicsContext2D(node, new Size(Width, Height), 1f))
            {
                resource.Render(graphics);
            }

            using var renderer = new RenderNodeRenderer(node, new RenderNodeRenderRequest
            {
                Intent = RenderIntent.Delivery,
                TargetDomain = new Rect(0, 0, Width, Height),
                OutputScale = 1f,
                CacheOptions = Beutl.Graphics.Rendering.Cache.RenderCacheOptions.Disabled,
                Purpose = RenderRequestPurpose.Auxiliary,
            }, new CpuTargetFactory());
            renderer.Render(canvas);

            using Bitmap rendered = target.Snapshot();
            using Bitmap converted = rendered.Convert(BitmapColorType.Rgba8888, BitmapAlphaType.Unpremul,
                BitmapColorSpace.Srgb);
            byte[] pixels = new byte[Width * Height * 4];
            converted.GetPixelSpan().CopyTo(pixels);
            return pixels;
        });
    }

    private static byte[] RenderGpuFrame(Scene scene, MediaTime time, Rational frameRate)
    {
        var context = new CompositionContext(time) { FrameRate = frameRate };
        if (scene.Name == "text")
            context.Fonts = GetFontManager();
        using var resource = (Drawable.Resource)scene.Root.ToResource(context);
        s_gpuRenderer ??= new Renderer(Width, Height, RenderIntent.Delivery, 1f);
        var frame = new CompositionFrame(
            ImmutableArray.Create((EngineObject.Resource)resource),
            new TimeRange(time, MediaTime.FromSeconds(1)),
            new PixelSize(Width, Height),
            null);
        s_gpuRenderer.UpdateFrame(frame);
        s_gpuRenderer.Render(frame);
        using Bitmap rendered = s_gpuRenderer.Snapshot();
        using Bitmap converted = rendered.Convert(BitmapColorType.Rgba8888, BitmapAlphaType.Unpremul,
            BitmapColorSpace.Srgb);
        byte[] pixels = new byte[Width * Height * 4];
        converted.GetPixelSpan().CopyTo(pixels);
        return pixels;
    }

    private static FilterEffect CreateDelayAnimation()
    {
        var effect = new DelayAnimationEffect();
        var opacity = new OpacityEffect();
        var animation = new KeyFrameAnimation<float>();
        animation.KeyFrames.Add(new KeyFrame<float>
        {
            KeyTime = { Value = MediaTime.Zero },
            Value = { Value = 0f },
            Easing = { Value = new LinearEasing() },
        }, out _);
        animation.KeyFrames.Add(new KeyFrame<float>
        {
            KeyTime = { Value = MediaTime.FromSeconds(0.8) },
            Value = { Value = 100f },
            Easing = { Value = new LinearEasing() },
        }, out _);
        opacity.Opacity.SetKeyFrameAnimation(animation);
        effect.Effect.Value = opacity;
        return effect;
    }

    private static GraphModel BuildNodeGraph(float blurSigma)
    {
        var graph = new GraphModel();
        var input = new FilterEffectInputNode();
        var node = new FilterEffectNode<Blur>();
        var output = new OutputNode();
        if (node.Object.Value is Blur blur)
            blur.Sigma.Value = new Size(blurSigma, blurSigma);
        graph.Nodes.Add(input);
        graph.Nodes.Add(node);
        graph.Nodes.Add(output);
        graph.Connect((IInputPort)node.Items[1], input.Output);
        graph.Connect(output.InputPort, (IOutputPort)node.Items[0]);
        return graph;
    }

    private static void ApplyParameters(FilterEffect effect, Dictionary<string, JsonElement> parameters)
    {
        if (effect is Blur blur && parameters.TryGetValue("Amount", out JsonElement blurAmount))
        {
            float sigma = MathF.Max(blurAmount.GetSingle(), 0f);
            blur.Sigma.Value = new Size(sigma, sigma);
        }

        switch (effect)
        {
            case SKSLScriptEffect sksl:
                sksl.Script.Value = BuildSkslScript(GetFloatParameter(parameters, "Amount", 80f));
                return;
            case GLSLScriptEffect glsl:
                glsl.FragmentShader.Value = BuildGlslScript(GetFloatParameter(parameters, "Amount", 80f));
                return;
            case NodeGraphFilterEffect nodeGraph:
                nodeGraph.Model.Value = BuildNodeGraph(GetFloatParameter(parameters, "Blur", 6f));
                return;
            case StrokeEffect stroke:
                ApplyStroke(stroke, parameters);
                break;
            case TransformEffect transform:
                ApplyTransformEffect(transform, parameters);
                break;
            case DisplacementMapEffect displacement:
                ApplyDisplacementMap(displacement, parameters);
                break;
            case Puppet puppet:
                ApplyPuppet(puppet, parameters);
                break;
            case PathFollowEffect pathFollow:
                pathFollow.Geometry.Value = PathGeometry.Parse("M0 0 C14 -6 30 -2 42 12");
                break;
            case TextOnPathEffect textOnPath:
                textOnPath.Path.Value = PathGeometry.Parse("M24 188 C112 30 368 30 456 188");
                break;
            case LutEffect lut:
                ApplyLut(lut);
                break;
        }

        foreach ((string name, JsonElement value) in parameters)
        {
            if (IsSyntheticParameter(effect, name))
                continue;

            IProperty? property = effect.Properties.FirstOrDefault(p => p.Name == name);
            if (property is null)
                throw new ArgumentException($"Unknown property '{name}' for {effect.GetType().Name}.");

            property.Value = property.ValueType == typeof(CurveMap)
                ? BuildCurveMap(name, value.GetSingle())
                : ConvertValue(value, property.ValueType);
        }

        if (effect is MeshWarp meshWarp)
        {
            int rows = Math.Clamp(meshWarp.Rows.Value, 1, 32);
            int columns = Math.Clamp(meshWarp.Columns.Value, 1, 32);
            float deform = GetFloatParameter(parameters, "Deform", 55f);
            meshWarp.Mesh.Value = BuildWarpMesh(rows, columns, deform);
        }
    }

    private static bool IsSyntheticParameter(FilterEffect effect, string name) => effect switch
    {
        StrokeEffect => name is "PenColor" or "PenThickness" or "PenOrder",
        TransformEffect => name is "TranslateX" or "TranslateY" or "Rotation" or "Scale",
        DisplacementMapEffect => name is "Transform",
        Puppet => name is "Pin1" or "Pin2",
        MeshWarp => name is "Deform",
        Blur => name is "Amount",
        _ => false,
    };

    private static float GetFloatParameter(Dictionary<string, JsonElement> parameters, string name, float fallback)
        => parameters.TryGetValue(name, out JsonElement value) && value.ValueKind == JsonValueKind.Number
            ? value.GetSingle()
            : fallback;

    private static Point GetNormalizedPoint(Dictionary<string, JsonElement> parameters, string name, Point fallback)
    {
        if (!parameters.TryGetValue(name, out JsonElement value))
            return fallback;

        if (value.ValueKind == JsonValueKind.Array)
        {
            float[] values = value.EnumerateArray().Select(item => item.GetSingle()).ToArray();
            return values.Length >= 2 ? new Point(values[0], values[1]) : fallback;
        }

        float x = value.TryGetProperty("x", out JsonElement xe) ? xe.GetSingle() : fallback.X * 100f;
        float y = value.TryGetProperty("y", out JsonElement ye) ? ye.GetSingle() : fallback.Y * 100f;
        string unit = value.TryGetProperty("unit", out JsonElement ue) ? ue.GetString() ?? "percent" : "percent";
        return unit == "relative" ? new Point(x, y) : new Point(x / 100f, y / 100f);
    }

    private static void ApplyStroke(StrokeEffect stroke, Dictionary<string, JsonElement> parameters)
    {
        Pen pen = stroke.Pen.Value ??= new Pen();
        if (parameters.TryGetValue("PenColor", out JsonElement colorValue) && colorValue.ValueKind == JsonValueKind.String)
            pen.Brush.Value = new SolidColorBrush(ParseColor(colorValue.GetString() ?? "#FFFFFFFF"));
        pen.Thickness.Value = GetFloatParameter(parameters, "PenThickness", 5f);
        if (parameters.TryGetValue("PenOrder", out JsonElement orderValue) && orderValue.ValueKind == JsonValueKind.String)
            pen.StrokeOrder.Value = Enum.Parse<StrokeOrder>(orderValue.GetString() ?? "AboveFill", ignoreCase: true);
    }

    private static void ApplyTransformEffect(TransformEffect effect, Dictionary<string, JsonElement> parameters)
    {
        float tx = GetFloatParameter(parameters, "TranslateX", 18f);
        float ty = GetFloatParameter(parameters, "TranslateY", -8f);
        float rotation = GetFloatParameter(parameters, "Rotation", 12f);
        float scale = GetFloatParameter(parameters, "Scale", 85f);
        Matrix matrix = Matrix.CreateRotation(MathF.PI * rotation / 180f)
                        * Matrix.CreateScale(scale / 100f, scale / 100f)
                        * Matrix.CreateTranslation(tx, ty);
        effect.Transform.Value = new MatrixTransform(matrix);
    }

    private static void ApplyDisplacementMap(DisplacementMapEffect effect, Dictionary<string, JsonElement> parameters)
    {
        if (!parameters.TryGetValue("Transform", out JsonElement value) || value.ValueKind != JsonValueKind.Array)
            return;
        float[] values = value.EnumerateArray().Select(item => item.GetSingle()).ToArray();
        if (values.Length < 2)
            return;
        var transform = new DisplacementMapTranslateTransform();
        transform.X.Value = values[0];
        transform.Y.Value = values[1];
        effect.Transform.Value = transform;
    }

    private static void ApplyPuppet(Puppet puppet, Dictionary<string, JsonElement> parameters)
    {
        Point pin1 = GetNormalizedPoint(parameters, "Pin1", new Point(0.43f, 0.63f));
        Point pin2 = GetNormalizedPoint(parameters, "Pin2", new Point(0.57f, 0.37f));
        foreach ((float x, float y) in new[] { (0f, 0f), (1f, 0f), (1f, 1f), (0f, 1f) })
        {
            var anchor = new Point(x, y);
            puppet.Pins.Add(new PuppetPin
            {
                RestPosition = { Value = anchor },
                Position = { Value = anchor },
            });
        }
        puppet.Pins.Add(new PuppetPin
        {
            RestPosition = { Value = new Point(0.34f, 0.54f) },
            Position = { Value = pin1 },
        });
        puppet.Pins.Add(new PuppetPin
        {
            RestPosition = { Value = new Point(0.66f, 0.46f) },
            Position = { Value = pin2 },
        });
    }

    private static void ApplyLut(LutEffect lut)
    {
        if (!File.Exists(SampleLutPath))
            File.WriteAllText(SampleLutPath, BuildSampleLut());
        var source = new CubeSource();
        source.ReadFrom(new Uri($"file://{SampleLutPath}"));
        lut.Source.Value = source;
    }

    private static string BuildSampleLut()
    {
        const int size = 256;
        var builder = new StringBuilder();
        builder.AppendLine("TITLE \"Beutl preview grade\"");
        builder.AppendLine("LUT_1D_SIZE 256");
        builder.AppendLine("DOMAIN_MIN 0 0 0");
        builder.AppendLine("DOMAIN_MAX 1 1 1");
        for (int i = 0; i < size; i++)
        {
            float x = i / (float)(size - 1);
            float r = MathF.Pow(x, 0.86f);
            float g = MathF.Pow(x, 1.0f);
            float b = MathF.Pow(x, 1.22f);
            builder.Append(r.ToString("0.#####", CultureInfo.InvariantCulture)).Append(' ')
                .Append(g.ToString("0.#####", CultureInfo.InvariantCulture)).Append(' ')
                .AppendLine(b.ToString("0.#####", CultureInfo.InvariantCulture));
        }
        return builder.ToString();
    }

    private static CurveMap BuildCurveMap(string name, float value)
    {
        if (name == "HueVsHue")
        {
            float mid = Math.Clamp(0.5f + value / 200f, 0f, 1f);
            return new CurveMap([
                new CurveControlPoint(0f, 0.5f),
                new CurveControlPoint(0.5f, mid),
                new CurveControlPoint(1f, 0.5f),
            ]);
        }

        if (name is "HueVsSaturation" or "HueVsLuminance" or "LuminanceVsSaturation" or "SaturationVsSaturation")
        {
            float y = Math.Clamp(0.5f + value / 200f, 0f, 1f);
            return new CurveMap([
                new CurveControlPoint(0f, y),
                new CurveControlPoint(1f, y),
            ]);
        }

        float midpoint = Math.Clamp(0.5f + value / 200f, 0.03f, 0.97f);
        return new CurveMap([
            new CurveControlPoint(0f, 0f),
            new CurveControlPoint(0.5f, midpoint),
            new CurveControlPoint(1f, 1f),
        ]);
    }

    private static MeshWarpGrid BuildWarpMesh(int rows, int columns, float deform)
    {
        float amount = deform / 100f;
        var points = new List<Point>((rows + 1) * (columns + 1));
        for (int row = 0; row <= rows; row++)
        {
            for (int column = 0; column <= columns; column++)
            {
                float u = column / (float)columns;
                float v = row / (float)rows;
                float x = u + amount * 0.13f * MathF.Sin(v * MathF.PI * 2f);
                float y = v + amount * 0.09f * MathF.Sin(u * MathF.PI);
                points.Add(new Point(x, y));
            }
        }
        return new MeshWarpGrid(rows, columns, points);
    }

    private static string BuildSkslScript(float amount)
    {
        float opacity = Math.Clamp(amount / 100f, 0f, 1f);
        string value = opacity.ToString("0.###", CultureInfo.InvariantCulture);
        return $$"""
                 uniform shader src;

                 half4 main(float2 fragCoord) {
                     half4 c = src.eval(fragCoord);
                     half luma = dot(c.rgb, half3(0.2126, 0.7152, 0.0722));
                     half3 sepia = half3(luma * 1.18, luma * 0.96, luma * 0.72);
                     return half4(mix(c.rgb, sepia, {{value}}), c.a);
                 }
                 """;
    }

    private static string BuildGlslScript(float amount)
    {
        float opacity = Math.Clamp(amount / 100f, 0f, 1f);
        string value = opacity.ToString("0.###", CultureInfo.InvariantCulture);
        return $$"""
                 #version 450
                 layout(location = 0) in vec2 fragCoord;
                 layout(location = 0) out vec4 outColor;
                 layout(set = 0, binding = 0) uniform sampler2D srcTexture;
                 layout(push_constant) uniform PushConstants {
                     float progress;
                     float duration;
                     float time;
                     float width;
                     float height;
                     float scale;
                 } pc;
                 void main() {
                     vec4 c = texture(srcTexture, fragCoord);
                     float luma = dot(c.rgb, vec3(0.2126, 0.7152, 0.0722));
                     vec3 sepia = vec3(luma * 1.18, luma * 0.96, luma * 0.72);
                     outColor = vec4(mix(c.rgb, sepia, {{value}}), c.a);
                 }
                 """;
    }

    private static Color ParseColor(string text)
        => Color.TryParse(text, out Color color)
            ? color
            : throw new FormatException($"Invalid colour '{text}'.");

    private static object? ConvertValue(JsonElement value, Type type)
    {
        if (type == typeof(float))
            return value.GetSingle();
        if (type == typeof(double))
            return value.GetDouble();
        if (type == typeof(int))
            return value.GetInt32();
        if (type == typeof(bool))
            return value.GetBoolean();
        if (type == typeof(string))
            return value.GetString();
        if (type.IsEnum)
        {
            return value.ValueKind == JsonValueKind.Number
                ? Enum.ToObject(type, value.GetInt32())
                : Enum.Parse(type, value.GetString() ?? string.Empty, ignoreCase: true);
        }

        if (typeof(Brush).IsAssignableFrom(type))
        {
            string text = value.GetString() ?? throw new FormatException("Expected a brush colour string.");
            return new SolidColorBrush(ParseColor(text));
        }

        if (type == typeof(Size))
        {
            JsonElement.ArrayEnumerator items = value.EnumerateArray();
            items.MoveNext();
            float width = items.Current.GetSingle();
            items.MoveNext();
            return new Size(width, items.Current.GetSingle());
        }

        if (type == typeof(Point))
        {
            JsonElement.ArrayEnumerator items = value.EnumerateArray();
            items.MoveNext();
            float x = items.Current.GetSingle();
            items.MoveNext();
            return new Point(x, items.Current.GetSingle());
        }

        if (type == typeof(PixelPoint))
        {
            JsonElement.ArrayEnumerator items = value.EnumerateArray();
            items.MoveNext();
            int x = (int)MathF.Round(items.Current.GetSingle());
            items.MoveNext();
            int y = (int)MathF.Round(items.Current.GetSingle());
            return new PixelPoint(x, y);
        }

        if (type == typeof(RelativePoint))
        {
            if (value.ValueKind == JsonValueKind.Array)
            {
                JsonElement.ArrayEnumerator items = value.EnumerateArray();
                items.MoveNext();
                float x = items.Current.GetSingle();
                items.MoveNext();
                float y = items.Current.GetSingle();
                return new RelativePoint(x, y, RelativeUnit.Relative);
            }

            float px = value.TryGetProperty("x", out JsonElement xe) ? xe.GetSingle() : 50f;
            float py = value.TryGetProperty("y", out JsonElement ye) ? ye.GetSingle() : 50f;
            string unit = value.TryGetProperty("unit", out JsonElement ue) ? ue.GetString() ?? "percent" : "percent";
            return unit switch
            {
                "percent" => new RelativePoint(px / 100f, py / 100f, RelativeUnit.Relative),
                "relative" => new RelativePoint(px, py, RelativeUnit.Relative),
                _ => new RelativePoint(px, py, RelativeUnit.Absolute),
            };
        }

        if (type == typeof(Color))
        {
            string text = value.GetString() ?? "#00000000";
            return ParseColor(text);
        }

        if (type == typeof(GradingColor))
        {
            JsonElement.ArrayEnumerator items = value.EnumerateArray();
            items.MoveNext();
            float r = items.Current.GetSingle();
            items.MoveNext();
            float g = items.Current.GetSingle();
            items.MoveNext();
            return new GradingColor(r, g, items.Current.GetSingle());
        }

        throw new NotSupportedException($"Unsupported property type '{type.Name}'.");
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(FloatAnimator))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(KeyFrame<float>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(KeyFrameAnimation<float>))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(BlendEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(CornerPin))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Curves))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(DelayAnimationEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(DisplacementMapEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Echo))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(FlatShadow))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LayerEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LutEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(MeshWarp))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(MotionBlur))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(PathFollowEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Puppet))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(PuppetPin))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(RangeAnimatorEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ShakeEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(PartsSplitEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(SteppedMotion))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(StrokeEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(TextOnPathEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(TransformEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(SKSLScriptEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(GLSLScriptEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(NodeGraphFilterEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Blur))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Brightness))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Gamma))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Saturate))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(HueRotate))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(HighContrast))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Invert))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Negaposi))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Threshold))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Lighting))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LumaColor))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LumaKey))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ChromaKey))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ColorKey))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ColorGrading))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(MosaicEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Vignette))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(DropShadow))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(InnerShadow))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Clipping))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(DiagonalClipping))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(OpacityEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Dilate))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Erode))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(FilmGrain))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ColorShift))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(SplitEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(PolarCoordinates))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Bloom))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Bokeh))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(EdgeDetection))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LensChromaticAberration))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(LightRays))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(PixelSortEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(RadialBlur))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(RepeatEffect))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(WaveRefraction))]
    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(Sharpen))]
    private static FilterEffect CreateEffect(string name) => name switch
    {
        "Blur" => new Blur(),
        "Brightness" => new Brightness(),
        "Gamma" => new Gamma(),
        "Saturate" => new Saturate(),
        "HueRotate" => new HueRotate(),
        "HighContrast" => new HighContrast(),
        "Invert" => new Invert(),
        "Negaposi" => new Negaposi(),
        "Threshold" => new Threshold(),
        "Lighting" => new Lighting(),
        "LumaColor" => new LumaColor(),
        "LumaKey" => new LumaKey(),
        "ChromaKey" => new ChromaKey(),
        "ColorKey" => new ColorKey(),
        "ColorGrading" => new ColorGrading(),
        "MosaicEffect" => new MosaicEffect(),
        "Vignette" => new Vignette(),
        "DropShadow" => new DropShadow(),
        "InnerShadow" => new InnerShadow(),
        "Clipping" => new Clipping(),
        "DiagonalClipping" => new DiagonalClipping(),
        "OpacityEffect" => new OpacityEffect(),
        "Dilate" => new Dilate(),
        "Erode" => new Erode(),
        "FilmGrain" => new FilmGrain(),
        "ColorShift" => new ColorShift(),
        "SplitEffect" => new SplitEffect(),
        "PolarCoordinates" => new PolarCoordinates(),
        "Bloom" => new Bloom(),
        "Bokeh" => new Bokeh(),
        "EdgeDetection" => new EdgeDetection(),
        "LensChromaticAberration" => new LensChromaticAberration(),
        "LightRays" => new LightRays(),
        "PixelSortEffect" => new PixelSortEffect(),
        "RadialBlur" => new RadialBlur(),
        "RepeatEffect" => new RepeatEffect(),
        "WaveRefraction" => new WaveRefraction(),
        "Sharpen" => new Sharpen(),
        "BlendEffect" => new BlendEffect(),
        "CornerPin" => new CornerPin(),
        "Curves" => new Curves(),
        "DelayAnimationEffect" => CreateDelayAnimation(),
        "DisplacementMapEffect" => new DisplacementMapEffect(),
        "Echo" => new Echo(),
        "FlatShadow" => new FlatShadow(),
        "LayerEffect" => new LayerEffect(),
        "LutEffect" => new LutEffect(),
        "MeshWarp" => new MeshWarp(),
        "MotionBlur" => new MotionBlur(),
        "PathFollowEffect" => new PathFollowEffect(),
        "Puppet" => new Puppet(),
        "RangeAnimatorEffect" => new RangeAnimatorEffect(),
        "ShakeEffect" => new ShakeEffect(),
        "PartsSplitEffect" => new PartsSplitEffect(),
        "SteppedMotion" => new SteppedMotion(),
        "StrokeEffect" => new StrokeEffect(),
        "TextOnPathEffect" => new TextOnPathEffect(),
        "TransformEffect" => new TransformEffect(),
        "SKSLScriptEffect" => new SKSLScriptEffect(),
        "GLSLScriptEffect" => new GLSLScriptEffect(),
        "CSharpScriptEffect" => new Blur(),
        "NodeGraphFilterEffect" => new NodeGraphFilterEffect(),
        _ => throw new ArgumentException($"Unknown effect '{name}'."),
    };

    private static Drawable BuildBackdrop()
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = { Value = new RelativePoint(0f, 0f, RelativeUnit.Relative) },
            EndPoint = { Value = new RelativePoint(1f, 1f, RelativeUnit.Relative) },
        };
        gradient.GradientStops.Add(new GradientStop(Color.FromRgb(15, 18, 46), 0f));
        gradient.GradientStops.Add(new GradientStop(Color.FromRgb(52, 24, 84), 1f));
        return new RectShape
        {
            Width = { Value = Width },
            Height = { Value = Height },
            Fill = { Value = gradient },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
        };
    }

    private static void BuildArtwork(DrawableGroup subject)
    {
        // Card behind the artwork, with a soft margin so shadows and blurs read against the backdrop.
        AddRect(subject, 38, 30, 404, 210, Color.FromArgb(238, 13, 18, 42));

        // Warm gradient sun.
        var sunFill = new LinearGradientBrush
        {
            StartPoint = { Value = new RelativePoint(0.2f, 0f, RelativeUnit.Relative) },
            EndPoint = { Value = new RelativePoint(0.8f, 1f, RelativeUnit.Relative) },
        };
        sunFill.GradientStops.Add(new GradientStop(Color.FromRgb(255, 224, 122), 0f));
        sunFill.GradientStops.Add(new GradientStop(Color.FromRgb(255, 117, 92), 1f));
        subject.Children.Add(new EllipseShape
        {
            Width = { Value = 112 },
            Height = { Value = 112 },
            Fill = { Value = sunFill },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
            Transform = { Value = new TranslateTransform(82, 54) },
        });

        // Teal planet with a translucent highlight ring.
        subject.Children.Add(new EllipseShape
        {
            Width = { Value = 78 },
            Height = { Value = 78 },
            Fill = { Value = new SolidColorBrush(Color.FromRgb(48, 211, 199)) },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
            Transform = { Value = new TranslateTransform(292, 124) },
        });
        subject.Children.Add(new EllipseShape
        {
            Width = { Value = 96 },
            Height = { Value = 96 },
            Fill = { Value = new SolidColorBrush(Color.FromArgb(70, 160, 255, 255)) },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
            Transform = { Value = new TranslateTransform(283, 115) },
        });

        // Colour bars, checkerboard, thin lines and highlights are merged into one path per colour so the
        // preview spends its time in the effect instead of in dozens of tiny drawables.
        AddPath(subject, Color.FromRgb(240, 78, 146), new[] { 0, 3, 6 }.Select(i => (64f + i * 34, 210f, 20f, 18f)));
        AddPath(subject, Color.FromRgb(255, 208, 76), new[] { 1, 4, 7 }.Select(i => (64f + i * 34, 210f, 20f, 18f)));
        AddPath(subject, Color.FromRgb(102, 232, 255), new[] { 2, 5, 8 }.Select(i => (64f + i * 34, 210f, 20f, 18f)));

        var lightChecks = new List<(float, float, float, float)>();
        var darkChecks = new List<(float, float, float, float)>();
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 7; column++)
            {
                (float, float, float, float) cell = (328 + column * 12, 48 + row * 12, 12, 12);
                ((row + column) % 2 == 0 ? lightChecks : darkChecks).Add(cell);
            }
        }
        AddPath(subject, Color.FromRgb(232, 234, 248), lightChecks);
        AddPath(subject, Color.FromRgb(54, 62, 104), darkChecks);

        AddPath(subject, Color.FromRgb(230, 236, 255),
            Enumerable.Range(0, 7).Select(i => (64f + i * 20, 164f, 12f, 3f)));

        var highlights = new List<(float, float, float, float)>();
        var random = new Random(17);
        for (int i = 0; i < 26; i++)
        {
            float x = 54 + random.Next(0, 360);
            float y = 42 + random.Next(0, 102);
            float size = i % 5 == 0 ? 3 : 2;
            highlights.Add((x, y, size, size));
        }
        AddPath(subject, Color.FromArgb(215, 236, 240, 255), highlights);

        // A tilted accent bar, translated as a group and rotated around its own centre.
        var accentTranslate = new DrawableGroup
        {
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
            Transform = { Value = new TranslateTransform(176, 152) },
        };
        accentTranslate.Children.Add(new RectShape
        {
            Width = { Value = 118 },
            Height = { Value = 9 },
            Fill = { Value = new SolidColorBrush(Color.FromRgb(255, 126, 176)) },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
            TransformOrigin = { Value = new RelativePoint(0.5f, 0.5f, RelativeUnit.Relative) },
            Transform = { Value = new RotationTransform(-18) },
        });
        subject.Children.Add(accentTranslate);
    }

    private static void AddRect(DrawableGroup group, float x, float y, float width, float height, Color color)
    {
        group.Children.Add(new RectShape
        {
            Width = { Value = width },
            Height = { Value = height },
            Fill = { Value = new SolidColorBrush(color) },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
            Transform = { Value = new TranslateTransform(x, y) },
        });
    }

    private static void AddPath(
        DrawableGroup group,
        Color color,
        IEnumerable<(float X, float Y, float Width, float Height)> rects)
    {
        var builder = new StringBuilder();
        foreach ((float x, float y, float width, float height) in rects)
        {
            builder.Append(CultureInfo.InvariantCulture, $"M{x} {y}h{width}v{height}h{-width}Z");
        }

        if (builder.Length == 0)
            return;

        group.Children.Add(new GeometryShape
        {
            Data = { Value = PathGeometry.Parse(builder.ToString()) },
            Fill = { Value = new SolidColorBrush(color) },
            AlignmentX = { Value = AlignmentX.Left },
            AlignmentY = { Value = AlignmentY.Top },
        });
    }

    private sealed class CpuRenderTarget(PixelSize size)
        : RenderTarget(
            SKSurface.Create(new SKImageInfo(
                size.Width,
                size.Height,
                SKColorType.RgbaF16,
                SKAlphaType.Premul,
                SKColorSpace.CreateSrgbLinear()))
            ?? throw new InvalidOperationException("Could not create a CPU surface."),
            size.Width,
            size.Height)
    {
        public CpuRenderTarget(int width, int height) : this(new PixelSize(width, height))
        {
        }
    }

    private sealed class CpuTargetFactory : IRenderTargetFactory
    {
        public RenderTarget? Create(RenderTargetAllocationDescriptor allocation)
            => new CpuRenderTarget(allocation.DeviceSize);
    }
}

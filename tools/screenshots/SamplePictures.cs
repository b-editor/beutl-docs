using SkiaSharp;

namespace Beutl.Docs.Screenshots;

internal enum SamplePicture
{
    Lake,
    City,
    Meadow
}

// The landscapes that stand in for photos and footage. They are drawn here instead of checked in, so there is no
// license to track, and the same picture and time always give the same pixels. Time pans the layers at different
// speeds, which makes the frames of a sample video differ.
internal static class SamplePictures
{
    public static SKBitmap Render(SamplePicture picture, int width, int height, double time = 0)
    {
        var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul,
            SKColorSpace.CreateSrgb()));
        using var canvas = new SKCanvas(bitmap);
        // Every picture is laid out on 1280 x 720 and covers the requested size.
        float scale = Math.Max(width / 1280f, height / 720f);
        canvas.Translate((width - 1280 * scale) / 2, (height - 720 * scale) / 2);
        canvas.Scale(scale);
        switch (picture)
        {
            case SamplePicture.Lake: DrawLake(canvas, (float)time); break;
            case SamplePicture.City: DrawCity(canvas, (float)time); break;
            case SamplePicture.Meadow: DrawMeadow(canvas, (float)time); break;
            default: throw new ArgumentOutOfRangeException(nameof(picture));
        }
        return bitmap;
    }

    public static void Save(SamplePicture picture, int width, int height, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var bitmap = Render(picture, width, height);
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.Create(path);
        encoded.SaveTo(stream);
    }

    // Sunset over a mountain lake: saturated warm and cool areas, and a sun that is close to clipping.
    private static void DrawLake(SKCanvas canvas, float time)
    {
        const float Horizon = 440;
        const float SunX = 580;
        void Above(SKCanvas target)
        {
            FillVertical(target, new SKRect(0, 0, 1280, Horizon),
                (0, 0xFF16215E), (0.42f, 0xFF63458F), (0.72f, 0xFFD9647C), (1, 0xFFFFC078));
            var sun = new SKPoint(SunX, 322);
            FillGlow(target, sun, 420, 0xA0FFD9A0);
            using (var paint = new SKPaint { Color = new SKColor(0xFFFFF3D6), IsAntialias = true })
                target.DrawCircle(sun, 46, paint);
            DrawCloudBand(target, 11, 150 + time * 14, 176, 0x70FF9E9E);
            DrawCloudBand(target, 12, 760 + time * 14, 244, 0x80FFB48E);
            DrawCloudBand(target, 13, 1100 + time * 14, 118, 0x4CE08AB4);
            FillRidge(target, 3, 330, 92, Horizon, time * 6, 0xFF7A568F, 0xFF9A6A92);
            FillRidge(target, 8, 372, 70, Horizon, time * 12, 0xFF46397A, 0xFF5B4683);
            FillRidge(target, 21, 410, 40, Horizon, time * 20, 0xFF241F52, 0xFF2D2659);
        }

        Above(canvas);
        // The lake mirrors everything above it, squeezed and darker toward the viewer.
        canvas.Save();
        canvas.ClipRect(new SKRect(0, Horizon, 1280, 720));
        canvas.Translate(0, Horizon);
        canvas.Scale(1, -0.72f);
        canvas.Translate(0, -Horizon);
        Above(canvas);
        canvas.Restore();
        FillVertical(canvas, new SKRect(0, Horizon, 1280, 720), (0, 0x30141A4C), (1, 0xC00B1036));

        var random = new Random(5);
        using (var glitter = new SKPaint { IsAntialias = true, StrokeCap = SKStrokeCap.Round })
        {
            for (int i = 0; i < 150; i++)
            {
                float depth = (float)Math.Pow(random.NextDouble(), 1.4);
                float y = Horizon + 6 + depth * 260;
                float spread = 26 + depth * 210;
                float x = SunX + (float)(random.NextDouble() - 0.5) * 2 * spread + MathF.Sin(time * 2 + i) * 5;
                glitter.StrokeWidth = 1.4f + depth * 2.4f;
                glitter.Color = new SKColor(0xFFFFDDA6).WithAlpha((byte)(210 - depth * 120));
                float half = 6 + depth * 26;
                canvas.DrawLine(x - half, y, x + half, y, glitter);
            }
        }

        // Pines on both shores frame the picture.
        for (int i = 0; i < 9; i++)
            DrawPine(canvas, -30 + i * 44 - time * 26, 730, 250 - i * 21 + (i % 3) * 26, 0xFF0C0E26);
        for (int i = -8; i < 8; i++)
            DrawPine(canvas, 1320 - i * 42 - time * 26, 730, 300 - i * 27 + (i & 1) * 24, 0xFF0C0E26);
    }

    // A waterfront at the blue hour: many small bright areas on a dark picture.
    private static void DrawCity(SKCanvas canvas, float time)
    {
        const float Water = 520;
        FillVertical(canvas, new SKRect(0, 0, 1280, Water),
            (0, 0xFF050B22), (0.5f, 0xFF12316A), (0.82f, 0xFF3B6FA8), (1, 0xFFE59A78));
        var stars = new Random(2);
        using (var paint = new SKPaint { IsAntialias = true })
        {
            for (int i = 0; i < 90; i++)
            {
                paint.Color = SKColors.White.WithAlpha((byte)(60 + stars.Next(150)));
                canvas.DrawCircle(stars.Next(1280), stars.Next(260), 0.7f + (float)stars.NextDouble() * 1.1f, paint);
            }
            FillGlow(canvas, new SKPoint(1010, 130), 150, 0x60CFE2FF);
            paint.Color = new SKColor(0xFFF2F6FF);
            canvas.DrawCircle(1010, 130, 34, paint);
        }

        void Skyline(SKCanvas target)
        {
            DrawBuildings(target, 31, 300, Water, 46, 92, -time * 8, 0xFF16264F, 0x00000000);
            DrawBuildings(target, 47, 210, Water, 58, 120, -time * 18, 0xFF0A132E, 0xFFFFD27A);
        }

        Skyline(canvas);
        FillVertical(canvas, new SKRect(0, Water, 1280, 720), (0, 0xFF2C4F80), (0.35f, 0xFF122A55), (1, 0xFF040A1E));
        using (var blur = SKImageFilter.CreateBlur(5, 9))
        using (var layer = new SKPaint { ImageFilter = blur, Color = SKColors.White.WithAlpha(150) })
        {
            canvas.Save();
            canvas.ClipRect(new SKRect(0, Water, 1280, 720));
            canvas.SaveLayer(layer);
            canvas.Translate(0, Water);
            canvas.Scale(1, -0.62f);
            canvas.Translate(0, -Water);
            Skyline(canvas);
            canvas.Restore();
            canvas.Restore();
        }
        FillVertical(canvas, new SKRect(0, Water - 2, 1280, Water + 3), (0, 0xFF060C20), (1, 0xFF060C20));
    }

    // A meadow by day, with a hot-air balloon: greens, blues and one clean red.
    private static void DrawMeadow(SKCanvas canvas, float time)
    {
        FillVertical(canvas, new SKRect(0, 0, 1280, 500), (0, 0xFF2C7FD0), (0.6f, 0xFF7DBDEB), (1, 0xFFDDF0F7));
        DrawCumulus(canvas, 190 + time * 10, 150, 1.15f);
        DrawCumulus(canvas, 690 + time * 10, 92, 0.8f);
        DrawCumulus(canvas, 1120 + time * 10, 190, 1);
        FillRidge(canvas, 14, 420, 60, 720, time * 5, 0xFF8FB8C9, 0xFFA9CBD2);
        FillRidge(canvas, 27, 462, 46, 720, time * 11, 0xFF5E9C6A, 0xFF7DB378);
        DrawBalloon(canvas, 830 + time * 16, 220 - time * 7, 1);
        FillRidge(canvas, 35, 520, 38, 720, time * 20, 0xFF3F8A4C, 0xFF57A052);
        FillRidge(canvas, 52, 600, 26, 720, time * 34, 0xFF2C6E3B, 0xFF1F5530);
        var random = new Random(9);
        SKColor[] petals = [new(0xFFFFE066), new(0xFFFFFFFF), new(0xFFFF8FB1), new(0xFFFFB347)];
        using var paint = new SKPaint { IsAntialias = true };
        for (int i = 0; i < 260; i++)
        {
            float depth = (float)Math.Sqrt(random.NextDouble());
            float x = (float)(random.NextDouble() * 1480) - time * 34 * (0.6f + depth);
            paint.Color = petals[random.Next(petals.Length)];
            canvas.DrawCircle(x, 622 + depth * 96, 1.6f + depth * 3.6f, paint);
        }
    }

    // Drawn on its own for scenarios that need a picture with a transparent background.
    public static void DrawBalloon(SKCanvas canvas, float x, float y, float scale)
    {
        canvas.Save();
        canvas.Translate(x, y);
        canvas.Scale(scale);
        using var outline = new SKPathBuilder();
        outline.MoveTo(-20, 92);
        outline.CubicTo(-34, 62, -72, 34, -72, -14);
        outline.CubicTo(-72, -56, -40, -86, 0, -86);
        outline.CubicTo(40, -86, 72, -56, 72, -14);
        outline.CubicTo(72, 34, 34, 62, 20, 92);
        outline.Close();
        using var envelope = outline.Detach();
        using var paint = new SKPaint { IsAntialias = true, Color = new SKColor(0xFFE23B3B) };
        canvas.DrawPath(envelope, paint);
        canvas.Save();
        canvas.ClipPath(envelope, SKClipOperation.Intersect, true);
        paint.Color = new SKColor(0xFFFFF4E0);
        canvas.DrawOval(new SKRect(-46, -90, -16, 104), paint);
        canvas.DrawOval(new SKRect(16, -90, 46, 104), paint);
        using (var shade = SKShader.CreateLinearGradient(new SKPoint(-72, 0), new SKPoint(72, 0),
            [new SKColor(0x30FFFFFF), new SKColor(0x00000000), new SKColor(0x5A1A0A2A)], [0, 0.45f, 1], SKShaderTileMode.Clamp))
        using (var shadePaint = new SKPaint { Shader = shade })
            canvas.DrawRect(new SKRect(-80, -90, 80, 100), shadePaint);
        canvas.Restore();
        paint.Color = new SKColor(0xFF5A3A22);
        paint.StrokeWidth = 2;
        canvas.DrawLine(-18, 92, -12, 116, paint);
        canvas.DrawLine(18, 92, 12, 116, paint);
        canvas.DrawRoundRect(new SKRect(-15, 114, 15, 136), 4, 4, paint);
        canvas.Restore();
    }

    private static void FillVertical(SKCanvas canvas, SKRect rect, params (float Position, uint Color)[] stops)
    {
        using var shader = SKShader.CreateLinearGradient(new SKPoint(0, rect.Top), new SKPoint(0, rect.Bottom),
            [.. stops.Select(stop => new SKColor(stop.Color))], [.. stops.Select(stop => stop.Position)],
            SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader, IsDither = true };
        canvas.DrawRect(rect, paint);
    }

    private static void FillGlow(SKCanvas canvas, SKPoint center, float radius, uint color)
    {
        var inner = new SKColor(color);
        using var shader = SKShader.CreateRadialGradient(center, radius,
            [inner, inner.WithAlpha((byte)(inner.Alpha / 3)), inner.WithAlpha(0)], [0, 0.35f, 1], SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader, IsDither = true };
        canvas.DrawCircle(center, radius, paint);
    }

    private static void FillRidge(SKCanvas canvas, int seed, float top, float amplitude, float bottom, float pan,
        uint topColor, uint bottomColor)
    {
        var random = new Random(seed);
        float[] phases = [.. Enumerable.Range(0, 5).Select(_ => (float)(random.NextDouble() * Math.Tau))];
        using var outline = new SKPathBuilder();
        outline.MoveTo(0, bottom);
        for (int x = 0; x <= 1280; x += 4)
        {
            float position = (x + pan) / 1280f * MathF.Tau;
            float height = 0;
            for (int octave = 0; octave < phases.Length; octave++)
                height += MathF.Sin(position * (1.3f + octave * 1.9f) + phases[octave]) / (1 + octave * 1.35f);
            outline.LineTo(x, top - height * amplitude * 0.5f);
        }
        outline.LineTo(1280, bottom);
        outline.Close();
        using var path = outline.Detach();
        using var shader = SKShader.CreateLinearGradient(new SKPoint(0, top - amplitude), new SKPoint(0, bottom),
            [new SKColor(topColor), new SKColor(bottomColor)], SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader, IsAntialias = true, IsDither = true };
        canvas.DrawPath(path, paint);
    }

    private static void DrawCloudBand(SKCanvas canvas, int seed, float x, float y, uint color)
    {
        var random = new Random(seed);
        using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 9);
        using var paint = new SKPaint { Color = new SKColor(color), MaskFilter = blur, IsAntialias = true };
        for (int i = 0; i < 7; i++)
        {
            float half = 60 + (float)random.NextDouble() * 130;
            float offset = (float)(random.NextDouble() - 0.5) * 260;
            float top = y + (float)(random.NextDouble() - 0.5) * 34;
            canvas.DrawOval(new SKRect(x + offset - half, top - 7, x + offset + half, top + 7), paint);
        }
    }

    private static void DrawCumulus(SKCanvas canvas, float x, float y, float scale)
    {
        (float X, float Y, float Radius)[] puffs =
            [(-86, 14, 34), (-46, -8, 46), (4, -24, 58), (56, -6, 46), (98, 14, 32), (10, 16, 48), (-30, 18, 38), (58, 20, 36)];
        using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 5 * scale);
        using var paint = new SKPaint { MaskFilter = blur, IsAntialias = true };
        foreach ((uint color, float shift) in new[] { (0xFFC4DAEAu, 12f), (0xFFFFFFFFu, 0f) })
        {
            paint.Color = new SKColor(color);
            foreach ((float px, float py, float radius) in puffs)
                canvas.DrawCircle(x + px * scale, y + (py + shift) * scale, radius * scale, paint);
        }
    }

    private static void DrawPine(SKCanvas canvas, float x, float bottom, float height, uint color)
    {
        using var outline = new SKPathBuilder();
        outline.MoveTo(x, bottom - height);
        const int Tiers = 5;
        for (int i = 1; i <= Tiers; i++)
        {
            float y = bottom - height + height * i / Tiers;
            float half = height * 0.055f * (i + 0.6f);
            outline.LineTo(x + half, y);
            outline.LineTo(x + half * 0.45f, y - height * 0.03f);
        }
        for (int i = Tiers; i >= 1; i--)
        {
            float y = bottom - height + height * i / Tiers;
            float half = height * 0.055f * (i + 0.6f);
            outline.LineTo(x - half * 0.45f, y - height * 0.03f);
            outline.LineTo(x - half, y);
        }
        outline.Close();
        using var path = outline.Detach();
        using var paint = new SKPaint { Color = new SKColor(color), IsAntialias = true };
        canvas.DrawPath(path, paint);
    }

    private static void DrawBuildings(SKCanvas canvas, int seed, float top, float bottom, int minWidth, int maxWidth,
        float pan, uint color, uint light)
    {
        var random = new Random(seed);
        using var wall = new SKPaint { Color = new SKColor(color), IsAntialias = true };
        using var window = new SKPaint();
        SKColor[] lights = [new(light), new(0xFFFFF0C2), new(0xFF9FD8FF)];
        for (float x = -120; x < 1440;)
        {
            float width = random.Next(minWidth, maxWidth);
            float roof = top + (float)Math.Pow(random.NextDouble(), 0.8) * (bottom - top - 60);
            var body = new SKRect(x + pan, roof, x + pan + width, bottom);
            canvas.DrawRect(body, wall);
            if (random.Next(4) == 0)
                canvas.DrawRect(new SKRect(body.MidX - 1.5f, roof - 34, body.MidX + 1.5f, roof), wall);
            if (light >> 24 != 0)
            {
                for (float wy = roof + 14; wy < bottom - 12; wy += 15)
                {
                    for (float wx = body.Left + 9; wx < body.Right - 11; wx += 13)
                    {
                        // Always draw the random number, so that a window keeps its light while the picture pans.
                        int roll = random.Next(100);
                        if (roll >= 46) continue;
                        window.Color = lights[roll < 30 ? 0 : roll < 41 ? 1 : 2];
                        canvas.DrawRect(new SKRect(wx, wy, wx + 6, wy + 8), window);
                    }
                }
            }
            x += width + random.Next(2, 14);
        }
    }
}

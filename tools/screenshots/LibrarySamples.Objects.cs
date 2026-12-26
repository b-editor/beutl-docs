using System.Globalization;
using System.Numerics;
using System.Text;
using Beutl.Graphics;
using Beutl.Graphics.Shapes;
using Beutl.Graphics3D;
using Beutl.Graphics3D.Camera;
using Beutl.Graphics3D.Lighting;
using Beutl.Graphics3D.Materials;
using Beutl.Graphics3D.Models;
using Beutl.Graphics3D.Primitives;
using Beutl.Graphics3D.Skyboxes;
using Beutl.Graphics3D.Textures;
using Beutl.Media;
using Beutl.Media.Source;

namespace Beutl.Docs.Screenshots;

// The 3D objects and lights, standing on a floor. One unit is a pixel, and Y points down.
internal static partial class LibrarySamples
{
    private const float Spacing = 330;

    // An object and how far its center is above what it stands on.
    private readonly record struct Standing(Object3D Object, float Height);

    private static Standing Cube(float width, float height, float depth, uint color)
        => new(new Cube3D { Width = { Value = width }, Height = { Value = height }, Depth = { Value = depth }, Material = { Value = Material(color) }, Rotation = { Value = new Vector3(0, 30, 0) } }, height / 2);

    private static Standing Sphere(float radius, int segments, int rings, uint color, float metallic = 0)
        => new(new Sphere3D { Radius = { Value = radius }, Segments = { Value = segments }, Rings = { Value = rings }, Material = { Value = Material(color, metallic, metallic > 0 ? 0.25f : 0.45f) } }, radius);

    private static Standing Cone(float radius, float height, int segments, bool capped, uint color)
        => new(Solid3D(new Cone3D { Radius = { Value = radius }, Height = { Value = height }, Segments = { Value = segments }, Capped = { Value = capped } }, color, capped, -1), capped ? height / 2 : radius);

    private static Standing Cylinder(float radius, float height, int segments, bool capped, uint color)
        => new(Solid3D(new Cylinder3D { Radius = { Value = radius }, Height = { Value = height }, Segments = { Value = segments }, Capped = { Value = capped } }, color, capped, 1), capped ? height / 2 : radius);

    private static Standing Capsule(float radius, float height, uint color)
        => new(new Capsule3D { Radius = { Value = radius }, Height = { Value = height }, Material = { Value = Material(color) } }, height / 2);

    private static Standing Torus(float radius, float tube, int segments, uint color)
        => new(new Torus3D { Radius = { Value = radius }, TubeRadius = { Value = tube }, Segments = { Value = segments }, Material = { Value = Material(color) }, Rotation = { Value = new Vector3(12, 30, 0) } }, radius + tube);

    // One without its caps lies on its side, so that the inside shows.
    private static Object3D Solid3D(Object3D item, uint color, bool capped, float side)
    {
        PBRMaterial material = Material(color);
        material.DoubleSided.Value = !capped;
        item.Material.Value = material;
        item.Rotation.Value = capped ? new Vector3(0, 15, 0) : new Vector3(62 * side, 0, 35 * side);
        return item;
    }

    private static PBRMaterial Material(uint color, float metallic = 0, float roughness = 0.45f) => PreviewScreenshots.Material(color, metallic, roughness);

    private static Task Objects(string output, params Standing[] items) => Render3D(output, 420, scene =>
    {
        for (int i = 0; i < items.Length; i++)
        {
            items[i].Object.Position.Value = new Vector3((i - (items.Length - 1) / 2f) * Spacing, -items[i].Height, 0);
            scene.Objects.Add(items[i].Object);
        }
        return Task.CompletedTask;
    });

    private static Task Render3D(string output, int height, Func<Scene3D, Task> build, bool light = true) => Render3D(output, height, (_, scene) => build(scene), light);

    private static Task Render3D(string output, int height, Func<SampleProject, Scene3D, Task> build, bool light = true) => Render(output, 1280, height, async project =>
    {
        Scene3D scene = CreateScene(1280, height);
        if (!light) scene.AmbientIntensity.Value = 0.12f;
        if (light)
            scene.Lights.Add(new DirectionalLight3D { Direction = { Value = new Vector3(0.45f, 1, 0.7f) }, Intensity = { Value = 1.1f }, CastsShadow = { Value = true }, ShadowSoftness = { Value = 3 } });
        await build(project, scene);
        await AddAsync(project, scene);
    });

    // A floor, seen from the front and a little above.
    private static Scene3D CreateScene(int width, int height, uint floor = 0xFF3A3170)
    {
        var scene = new Scene3D
        {
            RenderWidth = { Value = width }, RenderHeight = { Value = height }, AmbientIntensity = { Value = 0.35f }, ShadowResolution = { Value = ShadowResolution.High },
            Camera =
            {
                Value = new PerspectiveCamera
                {
                    Position = { Value = new Vector3(0, -620, -1150) }, Target = { Value = new Vector3(0, -85, 0) }, FieldOfView = { Value = height > 450 ? 21 : 18 }
                }
            }
        };
        scene.Objects.Add(new Plane3D { Width = { Value = 8000 }, Height = { Value = 8000 }, Material = { Value = Material(floor, 0, 0.9f) } });
        return scene;
    }

    // A plane of one color, one with a picture on it, and one standing up.
    private static Task Plane(string output) => Render3D(output, 420, async (project, scene) =>
    {
        ImageSource picture = await PictureAsync(project);
        PBRMaterial photo = Material(Ivory);
        photo.AlbedoMap.Value = new ImageTextureSource { Source = { Value = picture } };
        photo.DoubleSided.Value = true;
        scene.Objects.Add(new Plane3D { Width = { Value = 260 }, Height = { Value = 260 }, Material = { Value = Material(Teal) }, Position = { Value = new Vector3(-360, -40, 0) }, Rotation = { Value = new Vector3(0, 25, 0) } });
        scene.Objects.Add(new Plane3D { Width = { Value = 320 }, Height = { Value = 180 }, Material = { Value = photo }, Position = { Value = new Vector3(0, -110, 0) }, Rotation = { Value = new Vector3(70, 0, 0) } });
        PBRMaterial wall = Material(Pink);
        wall.DoubleSided.Value = true;
        scene.Objects.Add(new Plane3D { Width = { Value = 220 }, Height = { Value = 220 }, Material = { Value = wall }, Position = { Value = new Vector3(360, -115, 0) }, Rotation = { Value = new Vector3(-90, 35, 0) } });
    });

    // A title and a card, drawn in 2D, that stand in the 3D scene.
    private static Task DrawableObject(string output) => Render3D(output, 480, async (project, scene) =>
    {
        ImageSource picture = await PictureAsync(project);
        var card = new DrawableObject3D { Position = { Value = new Vector3(-250, -130, 60) }, Rotation = { Value = new Vector3(0, 30, 0) } };
        card.Children.Add(Card(picture, width: 400));
        var title = new DrawableObject3D { Position = { Value = new Vector3(260, -90, -60) }, Rotation = { Value = new Vector3(0, -25, 0) } };
        title.Children.Add(Word("Beutl", 150));
        scene.Objects.Add(card);
        scene.Objects.Add(title);
        scene.Objects.Add(new Sphere3D { Radius = { Value = 45 }, Position = { Value = new Vector3(20, -45, 120) }, Material = { Value = Material(Teal) } });
    });

    // A plain extrusion, and one with a round bevel and a material of its own on the sides.
    private static Task Extrusions(string output) => Render3D(output, 480, scene =>
    {
        var plain = new Extrusion3D { Depth = { Value = 60 }, Material = { Value = Material(Teal) }, Position = { Value = new Vector3(-250, -90, 0) }, Rotation = { Value = new Vector3(0, 25, 0) } };
        plain.Children.Add(Word("Beutl", 170));
        var beveled = new Extrusion3D
        {
            Depth = { Value = 70 }, BevelSize = { Value = 10 }, BevelDepth = { Value = 10 }, BevelProfile = { Value = ExtrusionBevelProfile.Round },
            Material = { Value = Material(Sand, 0.9f, 0.3f) }, SideMaterial = { Value = Material(0xFFB4532A, 0.6f, 0.4f) },
            Position = { Value = new Vector3(270, -115, 0) }, Rotation = { Value = new Vector3(0, -25, 0) }
        };
        beveled.Children.Add(Path("M100 5 L128 72 L200 78 L145 125 L162 195 L100 157 L38 195 L55 125 L0 78 L72 72 Z", Solid(Ivory)));
        scene.Objects.Add(plain);
        scene.Objects.Add(beveled);
        return Task.CompletedTask;
    });

    private static Task Model(string output) => Render3D(output, 480, (project, scene) =>
    {
        var source = new ModelSource();
        source.ReadFrom(new Uri(WriteKnot(project.MediaFolder)));
        // The file is in pixels; the default scale is for one in meters.
        scene.Objects.Add(new Model3D { Source = { Value = source }, Scale = { Value = Vector3.One }, Position = { Value = new Vector3(0, -150, 0) }, Rotation = { Value = new Vector3(0, 20, 0) } });
        return Task.CompletedTask;
    });

    private static Task AllObjects(string output) => Render3D(output, 480, async (project, scene) =>
    {
        Standing[] items = [Cube(130, 130, 130, Teal), Sphere(75, 32, 16, Sand), Cone(70, 160, 32, true, Pink), Cylinder(60, 140, 32, true, Sky), Capsule(42, 170, 0xFFB794F6), Torus(60, 20, 48, 0xFF7EE787)];
        for (int i = 0; i < items.Length; i++)
        {
            items[i].Object.Position.Value = new Vector3((i % 3 - 1) * 290 + (i < 3 ? 0 : 70), -items[i].Height, i < 3 ? -90 : 190);
            scene.Objects.Add(items[i].Object);
        }
        await Task.CompletedTask;
    });

    // Metal has the skybox to reflect, since it lights the scene.
    private static Task SkyboxScene(string output) => Render3D(output, 540, scene =>
    {
        scene.Skybox.Value = new ProceduralSkybox { LightsScene = { Value = true } };
        ((PerspectiveCamera)scene.Camera.Value!).Position.Value = new Vector3(0, -230, -1500);
        Standing[] items = [Cube(170, 170, 170, Sand), Sphere(120, 48, 24, Ivory, metallic: 1), Torus(85, 30, 48, Pink)];
        for (int i = 0; i < items.Length; i++)
        {
            items[i].Object.Position.Value = new Vector3((i - 1) * 300, -items[i].Height, 0);
            scene.Objects.Add(items[i].Object);
        }
        return Task.CompletedTask;
    });

    // A row of spheres that leads away from the camera, with the focus on the first.
    private static Task DepthOfField(string output) => Render3D(output, 540, scene =>
    {
        uint[] colors = [Pink, Teal, Sand, Sky, 0xFFB794F6, 0xFF7EE787];
        for (int i = 0; i < colors.Length; i++)
        {
            Standing item = Sphere(80, 48, 24, colors[i]);
            item.Object.Position.Value = new Vector3(-300 + i * 190, -item.Height, -300 + i * 360);
            scene.Objects.Add(item.Object);
        }
        var camera = (PerspectiveCamera)scene.Camera.Value!;
        camera.Position.Value = new Vector3(-120, -330, -1250);
        camera.Target.Value = new Vector3(-120, -80, -300);
        camera.FieldOfView.Value = 32;
        camera.DepthOfField.Value = true;
        camera.BlurRadius.Value = 40;
        return Task.CompletedTask;
    });

    // The same objects without ambient occlusion, on the left, and with it, on the right.
    private static Task AmbientOcclusion(string output) => Render(output, 1280, 420, async project =>
    {
        foreach ((float strength, double x) in new[] { (0f, -322d), (2f, 322d) })
        {
            Scene3D scene = CreateScene(636, 420, 0xFF9C93D6);
            // Without a light that casts shadows, only the ambient light separates the objects from the floor.
            scene.AmbientIntensity.Value = 0.75f;
            scene.Lights.Add(new DirectionalLight3D { Direction = { Value = new Vector3(0.45f, 1, 0.7f) }, Intensity = { Value = 0.4f } });
            scene.AmbientOcclusion.Value = strength;
            scene.AmbientOcclusionRadius.Value = 100;
            Standing[] items = [Cube(130, 130, 130, Ivory), Sphere(75, 48, 24, Ivory), Cylinder(50, 170, 32, true, Ivory)];
            float[] positions = [-150, 5, 140];
            for (int i = 0; i < items.Length; i++)
            {
                items[i].Object.Position.Value = new Vector3(positions[i], -items[i].Height, i == 1 ? -60 : 20);
                scene.Objects.Add(items[i].Object);
            }
            await AddAsync(project, At(scene, x));
        }
    });

    // The same three objects under one kind of light each time.
    private static Task Lights(string output, int kind) => Render3D(output, 480, scene =>
    {
        Standing[] items = [Cube(150, 150, 150, Ivory), Cylinder(65, 210, 32, true, Ivory), Sphere(85, 32, 16, Ivory)];
        for (int i = 0; i < items.Length; i++)
        {
            items[i].Object.Position.Value = new Vector3((i - 1) * 250, -items[i].Height, 0);
            scene.Objects.Add(items[i].Object);
        }
        scene.Lights.Add(kind switch
        {
            0 => new DirectionalLight3D { Direction = { Value = new Vector3(1, 0.75f, 0.5f) }, Color = { Value = Color.FromUInt32(0xFFFFD9A0) }, Intensity = { Value = 1.5f }, CastsShadow = { Value = true } },
            1 => new PointLight3D { Position = { Value = new Vector3(-130, -230, -130) }, Color = { Value = Color.FromUInt32(0xFFFFB347) }, Intensity = { Value = 3 }, CastsShadow = { Value = true } },
            _ => new SpotLight3D
            {
                Position = { Value = new Vector3(0, -900, -350) }, Direction = { Value = new Vector3(0, 0.93f, 0.37f) }, InnerConeAngle = { Value = 14 }, OuterConeAngle = { Value = 20 },
                Color = { Value = Color.FromUInt32(0xFFFFF1D6) }, Intensity = { Value = 6 }, CastsShadow = { Value = true }
            }
        });
        return Task.CompletedTask;
    }, light: false);

    // A trefoil knot as a Wavefront OBJ file.
    private static string WriteKnot(string folder)
    {
        const int Steps = 220, Sides = 18;
        var text = new StringBuilder("mtllib knot.mtl\nusemtl knot\n");
        for (int i = 0; i < Steps; i++)
        {
            Vector3 center = Curve(i), tangent = Vector3.Normalize(Curve(i + 1) - Curve(i - 1));
            Vector3 side = Vector3.Normalize(Vector3.Cross(tangent, Vector3.Normalize(center + new Vector3(0, 0, 500)))), up = Vector3.Cross(side, tangent);
            for (int j = 0; j < Sides; j++)
            {
                float angle = j * MathF.Tau / Sides;
                Vector3 normal = side * MathF.Cos(angle) + up * MathF.Sin(angle), point = center + normal * 26;
                text.AppendLine(string.Create(CultureInfo.InvariantCulture, $"v {point.X:F3} {point.Y:F3} {point.Z:F3}"));
                text.AppendLine(string.Create(CultureInfo.InvariantCulture, $"vn {normal.X:F4} {normal.Y:F4} {normal.Z:F4}"));
            }
        }
        for (int i = 0; i < Steps; i++)
        {
            for (int j = 0; j < Sides; j++)
            {
                int a = Index(i, j), b = Index(i + 1, j), c = Index(i + 1, j + 1), d = Index(i, j + 1);
                text.AppendLine($"f {a}//{a} {b}//{b} {c}//{c}").AppendLine($"f {a}//{a} {c}//{c} {d}//{d}");
            }
        }
        Directory.CreateDirectory(folder);
        string file = System.IO.Path.Combine(folder, "knot.obj");
        File.WriteAllText(file, text.ToString());
        File.WriteAllText(System.IO.Path.Combine(folder, "knot.mtl"), "newmtl knot\nKd 0.37 0.88 0.85\nNs 80\n");
        return file;

        static int Index(int step, int side) => step % Steps * Sides + side % Sides + 1;

        static Vector3 Curve(int step)
        {
            float t = step * MathF.Tau / Steps;
            return new Vector3(MathF.Sin(t) + 2 * MathF.Sin(2 * t), MathF.Cos(t) - 2 * MathF.Cos(2 * t), -MathF.Sin(3 * t)) * 45;
        }
    }
}

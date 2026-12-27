using Godot;
using System;
using System.Diagnostics;
using System.Linq;
using TradeJackal.Spatial;
using TradeJackal.Terrain;
using TradeJackal.Tests;
using TradeJackal.WorldDefinition;

namespace TradeJackal.Development;

public partial class TerrainLab : Node3D
{
    [Export] public int Seed { get; set; } = 42;
    [Export] public int Resolution { get; set; } = 2;
    readonly OptionButton geography = new();
    [Export] public int ChunkMeters { get; set; } = 16;
    [Export] public int Radius { get; set; } = 2;
    [Export] public int FeatureScale { get; set; } = 22;
    [Export] public float Variation { get; set; } = 6;
    [Export] public float Elevation { get; set; } = 2;
    [Export] public int MaterialPeriod { get; set; } = 64;
    [Export] public long CenterX { get; set; }
    [Export] public long CenterZ { get; set; }

    readonly Camera3D camera = new()
{
    Projection = Camera3D.ProjectionType.Orthogonal,
    Size = 18
};
    readonly VBoxContainer panel = new();
    readonly Label stats = new();
    readonly Label frames = new();
    SpinBox seed = null!, resolution = null!, scale = null!, variation = null!, height = null!, radius = null!, meters = null!;
    Node3D? terrain;
    Node3D lines = null!;
    LabCamera controls = null!;

    public override void _Ready()
    {
        try
        {
            RenderingServer.SetDebugGenerateWireframes(true);
            AddChild(camera);
            controls = new(camera, frames);
            AddChild(new DirectionalLight3D
{
    RotationDegrees = new(-45, -20, 0),
    LightEnergy = 1.15f,
    ShadowEnabled = true
});
            camera.Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color,
                BackgroundColor = new("87aabb"),
                AmbientLightSource = Godot.Environment.AmbientSource.Color,
                AmbientLightColor = Colors.White,
                AmbientLightEnergy = 0.25f
            };
            var box = new PanelContainer { Position = new(10, 10) };
            AddChild(box);
            panel.AddThemeConstantOverride("separation", 1);
            box.AddChild(panel);
            geography.AddItem("Smooth");
            geography.AddItem("Isolated hill");
            geography.AddItem("Procedural slopes");
            geography.Select(2);
            geography.TooltipText = "Geography (apply with Regenerate)";
            panel.AddChild(geography);
            seed = Field("Seed", Seed, int.MinValue, int.MaxValue);
            resolution = Field("Cells / m", Resolution, 1, 8);
            meters = Field("Chunk m", ChunkMeters, 2, 32);
            radius = Field("Radius", Radius, 0, 4);
            height = Field("Base m", Elevation, -500, 500, 0.5);
            variation = Field("Relief m", Variation, 0, 32, 0.5);
            scale = Field("Scale m", FeatureScale, 2, 128);
            var button = new Button { Text = "Regenerate   [R]" };
            button.Pressed += Generate;
            panel.AddChild(button);
            panel.AddChild(frames);
            panel.AddChild(stats);
            panel.AddChild(new Label { Text = "B   Bounds    F   Wireframe\nRMB   Orbit    MMB   Pan\nWheel   Zoom    Home   Reset" });
            Generate();
            if (OS.GetCmdlineUserArgs().Contains("--test")) Test();
        }
        catch (Exception e) { Fail(e); }
    }

    void Fail(Exception e)
    {
        GD.PushError(e.ToString());
        GetTree().Quit(1);
    }

    async void Test()
    {
        try
        {
            TerrainTests.Run();
            if (DisplayServer.GetName() != "headless")
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                GetViewport().GetTexture().GetImage().SavePng("user://terrain-test.png");
            }
            var previous = terrain;
            TerrainTests.Check(Engine.MaxFps == 0, "uncapped FPS");
            geography.Select(1);
            Generate();
            geography.Select(0);
            resolution.Value = 3;
            seed.Value++;
            Generate();
            TerrainTests.Check(previous != terrain && terrain!.GetChildCount() > 1, "regeneration");
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            var query = PhysicsRayQueryParameters3D.Create(new(0.13f, 100, 0.21f), new(0.13f, -100, 0.21f));
            TerrainTests.Check(GetWorld3D().DirectSpaceState.IntersectRay(query).Count > 0, "collision");
            GD.Print("Terrain tests passed");
            GetTree().Quit();
        }
        catch (Exception e) { Fail(e); }
    }

    SpinBox Field(string title, double value, double min, double max, double step = 1)
    {
        var row = new HBoxContainer();
        panel.AddChild(row);
        row.AddChild(new Label { Text = title, CustomMinimumSize = new(85, 0) });
        var input = new SpinBox { MinValue = min, MaxValue = max, Step = step, Value = value, CustomMinimumSize = new(145, 0) };
        row.AddChild(input);
        return input;
    }

    void Generate()
    {
        Grid grid = new((int)meters.Value, (int)resolution.Value);
        int r = (int)radius.Value;
        if ((2 * r + 1) * grid.Cells > 600)
        {
            stats.Text = "Reduce radius or resolution\n(max 600 cells across)";
            return;
        }
        var timer = Stopwatch.StartNew();
        var world = new World((int)seed.Value, height.Value, variation.Value, (int)scale.Value);
        IElevation provider = geography.Selected switch
        {
            0 => new Geography(world),
            1 => new SlopeGeography(world),
            _ => new ProceduralGeography(world)
        };
        var generator = new Generator(grid, provider);
        bool visible = terrain != null && lines.Visible;
        terrain?.Free();
        terrain = new();
        AddChild(terrain);
        lines = new() { Visible = visible };
        terrain.AddChild(lines);
        var material = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/grass.gdshader") };
        material.SetShaderParameter("period", (float)MaterialPeriod);
        int vertices = 0, triangles = 0, count = 0;
        long bytes = 0;
        double collision = 0, generation = 0;
        var watch = new Stopwatch();
        for (int i = -r; i <= r; i++)
            for (int k = -r; k <= r; k++)
            {
                watch.Restart();
                var chunks = generator.Column(checked(CenterX + i), checked(CenterZ + k));
                generation += watch.Elapsed.TotalMilliseconds;
                foreach (var (key, s) in chunks)
                {
                    var offset = new Vector3(i - 0.5f, key.Y, k - 0.5f) * grid.Meters;
                    var mesh = Presenter.Create(s, Presenter.Convert(grid.Phase(key, MaterialPeriod)), material);
                    terrain.AddChild(mesh);
                    mesh.Position = offset;
                    var bounds = Presenter.Bounds(grid.Meters);
                    lines.AddChild(bounds);
                    bounds.Position = offset;
                    watch.Restart();
                    var body = Collider.Create(s);
                    terrain.AddChild(body);
                    body.Position = offset;
                    collision += watch.Elapsed.TotalMilliseconds;
                    count++;
                    vertices += s.Points.Count;
                    triangles += s.Indices.Count / 3;
                    bytes += s.Bytes;
                }
            }
        controls.SetHeight((float)world.Base);
        stats.Text = $"Total {timer.Elapsed.TotalMilliseconds:F1} ms   CPU {generation:F1} ms\n" +
            $"Mesh incl. sampling {generator.MeshMs:F1} ms\nCollision {collision:F1} ms\n" +
            $"{count} chunks   {vertices:N0} verts\n{triangles:N0} triangles\n" +
            $"Density {generator.Evaluations:N0}\nFull {generator.Potential:N0}  ({1.0 - generator.Evaluations / (double)generator.Potential:P1} saved)\n" +
            $"Est. mesh {bytes / 1048576d:F2} MiB\nEst. samples {generator.PeakSampleBytes / 1024d:F0} KiB";
        GD.Print(stats.Text);
    }

    public override void _UnhandledInput(InputEvent e)
    {
        controls.Handle(e);
        if (e is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode)
        {
            case Key.R: Generate(); break;
            case Key.B: lines.Visible = !lines.Visible; break;
            case Key.Home: controls.Reset(new(0, (float)height.Value, 0), 18); break;
        }
    }

    public override void _Process(double delta) => controls.Update(delta);
}

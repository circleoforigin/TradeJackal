using Godot;
using System;
using System.Diagnostics;
using System.Linq;
using TradeJackal.Terrain;
using TradeJackal.Terrain.Tiled;
using TradeJackal.Tests;

namespace TradeJackal.Development;

public partial class TiledTerrainLab : Node3D
{
    readonly Camera3D camera = new() { Projection = Camera3D.ProjectionType.Orthogonal };
    readonly VBoxContainer panel = new();
    readonly OptionButton mode = new();
    readonly Label frames = new(), stats = new();
    LabCamera controls = null!;
    SpinBox width = null!, depth = null!, variation = null!, crags = null!, scale = null!, seed = null!;
    Node3D actor = null!, terrain = null!;
    MeshInstance3D? lines;
    ITiledTerrain volume = null!;
    TileMesher geometry = null!;
    Vector3 target;
    bool boundaries;

    public override void _Ready()
    {
        Engine.MaxFps = 0;
        RenderingServer.SetDebugGenerateWireframes(true);
        actor = GetNode<Node3D>("ReferenceActor");
        AddChild(camera);
        controls = new(camera, frames);
        camera.Environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new("a9c1ca"),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = Colors.White,
            AmbientLightEnergy = 0.44f
        };
        AddChild(new DirectionalLight3D { RotationDegrees = new(-48, -32, 0), LightEnergy = 1.05f });
        var box = new PanelContainer { Position = new(12, 12) };
        AddChild(box);
        box.AddChild(panel);
        panel.AddThemeConstantOverride("separation", 2);
        mode.AddItem("Binary occupancy");
        mode.AddItem("Planar slopes");
        mode.Select(0);
        panel.AddChild(mode);
        mode.ItemSelected += _ => Generate();
        TileSettings defaults = new();
        width = Field("Width", defaults.Width, 1, 160);
        depth = Field("Depth", defaults.Depth, 1, 160);
        variation = Field("Elevation variation", defaults.Variation, 0, 48);
        crags = Field("Cragginess %", defaults.Cragginess, 0, 100);
        scale = Field("Feature scale", defaults.Scale, 2, 160);
        seed = Field("Seed", defaults.Seed, int.MinValue, int.MaxValue);
        var button = new Button { Text = "Regenerate   [R]" };
        button.Pressed += Generate;
        panel.AddChild(button);
        panel.AddChild(frames);
        panel.AddChild(stats);
        panel.AddChild(new Label { Text = "B   Blocks     F   Wireframe\nT   Actor       Home   Reset\nRMB   Orbit    MMB / WASD   Pan\nWheel   Zoom" });
        Generate();
        if (OS.GetCmdlineUserArgs().Contains("--test")) Test();
    }

    SpinBox Field(string title, int value, int min, int max)
    {
        var row = new HBoxContainer();
        panel.AddChild(row);
        row.AddChild(new Label { Text = title, CustomMinimumSize = new(148, 0) });
        var input = new SpinBox
        {
            MinValue = min,
            MaxValue = max,
            Value = value,
            Rounded = true,
            CustomMinimumSize = new(140, 0)
        };
        row.AddChild(input);
        return input;
    }

    void Generate()
    {
        var settings = new TileSettings((int)width.Value, (int)depth.Value, (int)variation.Value,
            (int)crags.Value, (int)scale.Value, (int)seed.Value);
        try { settings.Validate(); }
        catch (ArgumentOutOfRangeException)
        {
            stats.Text = "Limit 600,000 blocks.\nReduce size or variation.";
            return;
        }

        var total = Stopwatch.StartNew();
        var timer = Stopwatch.StartNew();
        bool reset = volume == null || volume.Settings.Width != settings.Width ||
            volume.Settings.Depth != settings.Depth || volume.Settings.Variation != settings.Variation;
        volume = mode.Selected == 0 ? new TileVolume(settings) : new PlanarSurface(settings);
        double generation = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        terrain?.Free();
        terrain = new();
        lines = null;
        AddChild(terrain);
        geometry = volume.BuildMesh();
        Draw(geometry.Grass, "72964E");
        Draw(geometry.Dirt, "896747");
        if (boundaries) ShowLines();
        double mesh = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        terrain.AddChild(Collider.Create(geometry.Grass));
        if (geometry.Dirt.Indices.Count > 0) terrain.AddChild(Collider.Create(geometry.Dirt));
        double collision = timer.Elapsed.TotalMilliseconds;
        target = new(settings.Width / 2f, settings.Variation * 0.25f, settings.Depth / 2f);
        actor.Position = target;
        if (reset) Reset();
        PlaceActor();
        int verts = geometry.Grass.Points.Count + geometry.Dirt.Points.Count;
        long bytes = geometry.Grass.Bytes + geometry.Dirt.Bytes;
        stats.Text = $"Generation   {generation:F1} ms\nMesh   {mesh:F1} ms\nCollision   {collision:F1} ms\nTotal   {total.Elapsed.TotalMilliseconds:F1} ms\n" +
            $"{volume.Blocks:N0} blocks\n{verts:N0} vertices   {verts / 3:N0} tris\n" +
            $"Est. terrain   {volume.Bytes / 1048576d:F3} MiB\nEst. mesh   {bytes / 1048576d:F2} MiB";
        GD.Print(stats.Text);
    }

    async void PlaceActor()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
        var query = PhysicsRayQueryParameters3D.Create(target + Vector3.Up * 50, target - Vector3.Up * 50);
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count > 0) actor.Position = (Vector3)hit["position"];
    }

    void Draw(Surface surface, string color)
    {
        if (surface.Indices.Count > 0)
            terrain.AddChild(Presenter.Create(surface, new StandardMaterial3D
            {
                AlbedoColor = new Color(color),
                SpecularMode = BaseMaterial3D.SpecularModeEnum.Disabled
            }));
    }

    void ShowLines()
    {
        if (lines == null)
        {
            lines = TileBoundaries.Create(volume is PlanarSurface, geometry.Grass, geometry.Dirt);
            terrain.AddChild(lines);
        }
        lines.Visible = boundaries;
    }

    void Reset() => controls.Reset(target, Math.Clamp(Math.Max(volume.Settings.Width, volume.Settings.Depth) * 0.55f, 8, 90));
    public override void _Process(double delta) => controls.Update(delta);

    public override void _UnhandledInput(InputEvent e)
    {
        controls.Handle(e);
        if (e is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode)
        {
            case Key.R: Generate(); break;
            case Key.B: boundaries = !boundaries; ShowLines(); break;
            case Key.T: actor.Visible = !actor.Visible; break;
            case Key.Home: Reset(); break;
        }
    }

    async void Test()
    {
        try
        {
            TiledTests.Run((TileVolume)volume, geometry, terrain);
            if (DisplayServer.GetName() != "headless")
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                GetViewport().GetTexture().GetImage().SavePng("user://tiled-test.png");
            }
            var original = volume.Settings;
            mode.Select(1);
            Generate();
            TerrainTests.Check(volume.Settings == original, "same settings");
            TiledTests.Planar((PlanarSurface)volume, geometry, terrain);
            if (DisplayServer.GetName() != "headless")
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                GetViewport().GetTexture().GetImage().SavePng("user://planar-test.png");
            }
            width.Value = 31;
            depth.Value = 19;
            seed.Value = -71;
            boundaries = true;
            foreach (int index in new[] { 1, 0 })
            {
                mode.Select(index);
                Generate();
                TerrainTests.Check(volume.Settings is { Width: 31, Depth: 19, Seed: -71 }, "regeneration");
                await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
                await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
                var query = PhysicsRayQueryParameters3D.Create(target + Vector3.Up * 50, target - Vector3.Up * 50);
                TerrainTests.Check(GetWorld3D().DirectSpaceState.IntersectRay(query).Count > 0, "tiled physics");
            }
            GD.Print("Tiled tests passed");
            GetTree().Quit();
        }
        catch (Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}

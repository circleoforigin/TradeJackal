using Godot;
using System;

namespace TradeJackal.Development;

internal sealed class LabCamera(Camera3D camera, Label frames)
{
    Vector3 focus;
    float yaw = Mathf.DegToRad(45f);
    float pitch = Mathf.DegToRad(35.264f);
    bool wire;
    Vector3 Right => new(MathF.Cos(yaw), 0, -MathF.Sin(yaw));
    Vector3 Back => new(MathF.Sin(yaw), 0, MathF.Cos(yaw));

    public void Handle(InputEvent e)
    {
        if (e is InputEventMouseMotion m)
        {
            if (m.ButtonMask.HasFlag(MouseButtonMask.Right))
            {
                yaw -= m.Relative.X * 0.006f;
                pitch = Math.Clamp(pitch + m.Relative.Y * 0.006f, 0.04f, 1.55f);
            }
            if (m.ButtonMask.HasFlag(MouseButtonMask.Middle))
                focus -= (Right * m.Relative.X + camera.Basis.Y * (-m.Relative.Y)) * camera.Size / camera.GetViewport().GetVisibleRect().Size.Y;
        }
        if (e is InputEventMouseButton { Pressed: true } b)
            camera.Size = Math.Clamp(camera.Size * (b.ButtonIndex switch
            {
                MouseButton.WheelUp => 0.88f,
                MouseButton.WheelDown => 1 / 0.88f,
                _ => 1
            }), 1, 300);
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.F })
        {
            wire = !wire;
            camera.GetViewport().DebugDraw = wire ? Viewport.DebugDrawEnum.Wireframe : Viewport.DebugDrawEnum.Disabled;
        }
    }

    public void Reset(Vector3 target, float size)
    {
        focus = target;
        camera.Size = size;
        yaw = Mathf.DegToRad(45f);
        pitch = Mathf.DegToRad(35.264f);
    }

    public void SetHeight(float y) => focus.Y = y;

    public void Update(double delta)
    {
        static int Held(Key key) => Input.IsKeyPressed(key) ? 1 : 0;
        focus += (Right * (Held(Key.D) - Held(Key.A)) + Back * (Held(Key.S) - Held(Key.W))) * camera.Size * (float)delta;
        camera.Position = focus + (Back * MathF.Cos(pitch) + Vector3.Up * MathF.Sin(pitch)) * 400;
        camera.LookAt(focus);
        frames.Text = $"{Engine.GetFramesPerSecond()} FPS   {delta * 1000:F2} ms/frame";
    }
}

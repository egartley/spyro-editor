using HelixToolkit.WinUI;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Media;
using SharpDX;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Windows.System;
using Windows.UI.Core;

namespace Spyro_Editor.Rendering
{
    public class ViewportMovement
    {
        private const float SceneMoveSpeedMult = 8.0f / 60.0f;
        private const float KeyMoveFastMult = 5.0f;
        private const float LinearMoveAcceleration = 1.0f / 5.0f;
        private const float KeyMoveDrag = 0.8f;
        private const float KeyMoveThreshold = 0.1f;
        public IntPtr WindowHandle;
        private readonly Viewport3DX Viewport;
        private readonly ViewportPointerInput PointerInput;
        private readonly Func<bool> IsBlocked;
        private readonly Stopwatch MoveTimer = new();
        private float KeyMoveSpeed = 60.0f;
        private Vector3 LinearMoveDir;

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public ViewportMovement(Viewport3DX viewport, ViewportPointerInput pointerInput, Func<bool> isBlocked)
        {
            Viewport = viewport;
            PointerInput = pointerInput;
            IsBlocked = isBlocked;
        }

        public void Start()
        {
            LinearMoveDir = Vector3.Zero;
            MoveTimer.Reset();
            CompositionTarget.Rendering += CompositionTarget_Rendering;
        }

        public void Stop()
        {
            CompositionTarget.Rendering -= CompositionTarget_Rendering;
        }

        public void ChangeSpeed(int wheelDelta)
        {
            KeyMoveSpeed = Math.Clamp(KeyMoveSpeed + Math.Sign(wheelDelta) * 4.0f, 1.0f, 200.0f);
        }

        private static bool IsKeyDown(VirtualKey key)
        {
            return InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(CoreVirtualKeyStates.Down);
        }

        private static float UpdateMoveAxis(float value, bool negative, bool positive, float velocity, float cap)
        {
            if (negative)
            {
                return Math.Clamp(value - velocity, -cap, cap);
            }
            if (positive)
            {
                return Math.Clamp(value + velocity, -cap, cap);
            }
            if (Math.Abs(value) >= KeyMoveThreshold)
            {
                value *= KeyMoveDrag;
                if (Math.Abs(value) < KeyMoveThreshold)
                {
                    value = 0.0f;
                }
            }
            return value;
        }

        private void CompositionTarget_Rendering(object? sender, object e)
        {
            float frames = (float)MoveTimer.Elapsed.TotalSeconds * 60.0f;
            MoveTimer.Restart();
            bool isActive = GetForegroundWindow() == WindowHandle && !IsBlocked();
            bool isFast = isActive && IsKeyDown(VirtualKey.Shift);
            float cap = KeyMoveSpeed * (isFast ? KeyMoveFastMult : 1.0f);
            float velocity = cap * LinearMoveAcceleration;
            LinearMoveDir.Z = UpdateMoveAxis(LinearMoveDir.Z,
                isActive && (IsKeyDown(VirtualKey.S) || IsKeyDown(VirtualKey.Down)),
                isActive && (IsKeyDown(VirtualKey.W) || IsKeyDown(VirtualKey.Up) || PointerInput.AreBothButtonsPressed),
                velocity, cap);
            LinearMoveDir.X = UpdateMoveAxis(LinearMoveDir.X,
                isActive && (IsKeyDown(VirtualKey.A) || IsKeyDown(VirtualKey.Left)),
                isActive && (IsKeyDown(VirtualKey.D) || IsKeyDown(VirtualKey.Right)),
                velocity, cap);
            LinearMoveDir.Y = UpdateMoveAxis(LinearMoveDir.Y,
                isActive && IsKeyDown(VirtualKey.Q),
                isActive && IsKeyDown(VirtualKey.E),
                velocity, cap);

            // camera logic borrowed from noclip.website
            Camera camera = Viewport.Camera;
            Vector3 forward = Vector3.Normalize(camera.LookDirection);
            Vector3 right = Vector3.Normalize(Vector3.Cross(forward, camera.UpDirection));
            if (LinearMoveDir != Vector3.Zero)
            {
                Vector3 velocityVector = right * LinearMoveDir.X + forward * LinearMoveDir.Z + Vector3.UnitY * LinearMoveDir.Y;
                camera.Position += velocityVector * SceneMoveSpeedMult * Math.Min(frames, 3.0f);
            }
        }
    }
}

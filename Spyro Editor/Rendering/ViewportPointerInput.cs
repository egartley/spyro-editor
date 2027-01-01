using HelixToolkit.WinUI;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Input;
using SharpDX;
using System;

namespace Spyro_Editor.Rendering
{
    public class ViewportPointerInput
    {
        private const float MouseLookSpeed = 500.0f;
        private const double ClickThreshold = 4.0;
        public bool AreBothButtonsPressed;
        public event Action<Windows.Foundation.Point, bool>? Clicked;
        private readonly Viewport3DX Viewport;
        private Windows.Foundation.Point? LastPointerPosition;
        private Windows.Foundation.Point PressPosition;
        private bool IsClick;
        private bool IsRightClick;

        public ViewportPointerInput(Viewport3DX viewport)
        {
            Viewport = viewport;
            Viewport.PointerPressed += Viewport_PointerPressed;
            Viewport.PointerMoved += Viewport_PointerMoved;
            Viewport.PointerReleased += Viewport_PointerReleased;
            Viewport.PointerCaptureLost += Viewport_PointerCaptureLost;
        }

        private void Viewport_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            PointerPoint point = e.GetCurrentPoint(Viewport);
            Viewport.CapturePointer(e.Pointer);
            LastPointerPosition = point.Position;
            PressPosition = point.Position;
            IsClick = point.Properties.IsLeftButtonPressed != point.Properties.IsRightButtonPressed && !point.Properties.IsMiddleButtonPressed;
            IsRightClick = point.Properties.IsRightButtonPressed;
            AreBothButtonsPressed = point.Properties.IsLeftButtonPressed && point.Properties.IsRightButtonPressed;
        }

        private void Viewport_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (LastPointerPosition is not Windows.Foundation.Point last)
            {
                return;
            }
            PointerPoint point = e.GetCurrentPoint(Viewport);
            RotateCamera((float)(point.Position.X - last.X), (float)(point.Position.Y - last.Y));
            LastPointerPosition = point.Position;
            double distance = Math.Sqrt(Math.Pow(point.Position.X - PressPosition.X, 2) + Math.Pow(point.Position.Y - PressPosition.Y, 2));
            AreBothButtonsPressed = point.Properties.IsLeftButtonPressed && point.Properties.IsRightButtonPressed;
            if (distance > ClickThreshold || AreBothButtonsPressed || point.Properties.IsMiddleButtonPressed)
            {
                IsClick = false;
            }
        }

        private void Viewport_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            PointerPoint point = e.GetCurrentPoint(Viewport);
            bool isClick = IsClick;
            IsClick = false;
            AreBothButtonsPressed = false;
            if (!point.Properties.IsLeftButtonPressed && !point.Properties.IsRightButtonPressed && !point.Properties.IsMiddleButtonPressed)
            {
                Viewport.ReleasePointerCapture(e.Pointer);
                LastPointerPosition = null;
            }
            if (isClick)
            {
                Clicked?.Invoke(point.Position, IsRightClick);
            }
        }

        private void Viewport_PointerCaptureLost(object sender, PointerRoutedEventArgs e)
        {
            IsClick = false;
            AreBothButtonsPressed = false;
            LastPointerPosition = null;
        }

        // camera logic borrowed from noclip.website
        private void RotateCamera(float deltaX, float deltaY)
        {
            if (deltaX == 0.0f && deltaY == 0.0f)
            {
                return;
            }
            Camera camera = Viewport.Camera;
            float yaw = -deltaX / MouseLookSpeed;
            float pitch = -deltaY / MouseLookSpeed;
            Vector3 right = Vector3.Normalize(Vector3.Cross(camera.LookDirection, camera.UpDirection));
            SharpDX.Matrix rotation = SharpDX.Matrix.RotationAxis(right, pitch) * SharpDX.Matrix.RotationAxis(Vector3.UnitY, yaw);
            camera.LookDirection = Vector3.TransformNormal(camera.LookDirection, rotation);
            camera.UpDirection = Vector3.TransformNormal(camera.UpDirection, rotation);
        }
    }
}

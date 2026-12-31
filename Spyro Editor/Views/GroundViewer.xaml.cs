using HelixToolkit.WinUI;
using Microsoft.UI;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using SharpDX;
using Spyro_Editor.Constants;
using Spyro_Editor.Contexts;
using Spyro_Editor.Models;
using Spyro_Editor.Rendering;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Windows.System;
using Windows.UI.Core;

namespace Spyro_Editor.Views
{
    public sealed partial class GroundViewer : Page
    {
        private const float SceneMoveSpeedMult = 8.0f / 60.0f;
        private const float KeyMoveFastMult = 5.0f;
        private const float LinearMoveAcceleration = 1.0f / 5.0f;
        private const float KeyMoveDrag = 0.8f;
        private const float KeyMoveThreshold = 0.1f;
        private const float MouseLookSpeed = 500.0f;
        private const double ClickThreshold = 4.0;
        private readonly string[] LODLevels = { Enum.GetName(typeof(LODLevel), LODLevel.High)!, Enum.GetName(typeof(LODLevel), LODLevel.Low)! };
        private readonly GroundViewerModel Model;
        private readonly Stopwatch MoveTimer = new();
        private IntPtr WindowHandle;
        private float KeyMoveSpeed = 60.0f;
        private Vector3 LinearMoveDir;
        private Vector2 MouseDelta;
        private Windows.Foundation.Point? LastPointerPosition;
        private Windows.Foundation.Point PressPosition;
        private bool IsClick;
        private bool IsRightClick;
        private bool AreBothButtonsPressed;
        private bool IsClosed;

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public GroundViewer()
        {
            InitializeComponent();
            Model = new GroundViewerModel();
            LODComboBox.SelectedIndex = 0;

            Viewport.Camera = new PerspectiveCamera() { FarPlaneDistance = 1e6, NearPlaneDistance = 10 };
            Viewport.EffectsManager = new PS1EffectsManager();
            Viewport.InputController = new CameraInputController();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.Parameter is SubfileContext context)
            {
                WindowHandle = Win32Interop.GetWindowFromWindowId(context.WindowId);
                await Model.Load(context.Subfile.Level!, context.Subfile.Game);
                if (IsClosed)
                {
                    // navigated away mid-load
                    Model.Close();
                    return;
                }
                Viewport.Camera.Position = Model.Centroid;
                PartsPaneTitle.Text = $"Parts ({Model.VisibleParts.Count})";
            }
            CompositionTarget.Rendering += CompositionTarget_Rendering;
            base.OnNavigatedTo(e);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            IsClosed = true;
            CompositionTarget.Rendering -= CompositionTarget_Rendering;
            Model.Close();
            Viewport.EffectsManager.Dispose();
            base.OnNavigatedFrom(e);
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
            MouseDelta.X += (float)(point.Position.X - last.X);
            MouseDelta.Y += (float)(point.Position.Y - last.Y);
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
            if (isClick && SelectPartAt(point.Position) && IsRightClick)
            {
                ShowPartMenu(Viewport, point.Position);
            }
        }

        private void Viewport_PointerCaptureLost(object sender, PointerRoutedEventArgs e)
        {
            IsClick = false;
            AreBothButtonsPressed = false;
            LastPointerPosition = null;
        }

        private void Viewport_PointerWheelChanged(object sender, PointerRoutedEventArgs e)
        {
            int delta = e.GetCurrentPoint(Viewport).Properties.MouseWheelDelta;
            KeyMoveSpeed = Math.Clamp(KeyMoveSpeed + Math.Sign(delta) * 4.0f, 1.0f, 200.0f);
        }

        private bool SelectPartAt(Windows.Foundation.Point position)
        {
            foreach (var hit in Viewport.FindHits(position))
            {
                if (hit.ModelHit is MeshGeometryModel3D { DataContext: GroundPartMeshModel mesh })
                {
                    // part ids match list indices
                    PartListItems.Select(mesh.PartId);
                    PartListItems.StartBringItemIntoView(mesh.PartId, new BringIntoViewOptions());
                    return true;
                }
            }
            PartListItems.DeselectAll();
            return false;
        }

        private void ShowPartMenu(UIElement target, Windows.Foundation.Point position)
        {
            HidePartMenuItem.IsEnabled = PartListItems.SelectedItem is PartListItem { IsVisible: true };
            PartMenu.ShowAt(target, position);
        }

        private void CompositionTarget_Rendering(object? sender, object e)
        {
            float frames = (float)MoveTimer.Elapsed.TotalSeconds * 60.0f;
            MoveTimer.Restart();
            bool isActive = GetForegroundWindow() == WindowHandle && !PartMenu.IsOpen;
            bool isFast = isActive && IsKeyDown(VirtualKey.Shift);
            float cap = KeyMoveSpeed * (isFast ? KeyMoveFastMult : 1.0f);
            float velocity = cap * LinearMoveAcceleration;
            LinearMoveDir.Z = UpdateMoveAxis(LinearMoveDir.Z,
                isActive && (IsKeyDown(VirtualKey.S) || IsKeyDown(VirtualKey.Down)),
                isActive && (IsKeyDown(VirtualKey.W) || IsKeyDown(VirtualKey.Up) || AreBothButtonsPressed),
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

            float yaw = -MouseDelta.X / MouseLookSpeed;
            float pitch = -MouseDelta.Y / MouseLookSpeed;
            MouseDelta = Vector2.Zero;
            if (yaw != 0.0f || pitch != 0.0f)
            {
                SharpDX.Matrix rotation = SharpDX.Matrix.RotationAxis(right, pitch) * SharpDX.Matrix.RotationAxis(Vector3.UnitY, yaw);
                camera.LookDirection = Vector3.TransformNormal(camera.LookDirection, rotation);
                camera.UpDirection = Vector3.TransformNormal(camera.UpDirection, rotation);
            }
        }

        private void PartListItems_SelectionChanged(ItemsView sender, ItemsViewSelectionChangedEventArgs e)
        {
            Model.SelectPart((PartListItems.SelectedItem as PartListItem)?.Id);
        }

        private void PartListItems_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key is VirtualKey.Up or VirtualKey.Down or VirtualKey.Left or VirtualKey.Right)
            {
                e.Handled = true;
            }
        }

        private void PartListItem_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            if (sender is ItemContainer { Tag: PartListItem part } container)
            {
                PartListItems.Select(part.Id);
                ShowPartMenu(container, e.GetPosition(container));
                e.Handled = true;
            }
        }

        private void HidePartMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (PartListItems.SelectedItem is PartListItem part)
            {
                part.IsVisible = false;
                Model.UpdateMeshVisibility(part.Id, false);
            }
        }

        private void PartListItemCheckBox_Click(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox)
            {
                if (checkBox.DataContext is PartListItem part)
                {
                    Model.UpdateMeshVisibility(part.Id, part.IsVisible);
                }
            }
        }

        private void ShowAllPartsButton_Click(object sender, RoutedEventArgs e)
        {
            foreach(PartListItem item in Model.ListItems)
            {
                item.IsVisible = true;
                Model.UpdateMeshVisibility(item.Id, true);
            }
        }

        private void HideAllPartsButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (PartListItem item in Model.ListItems)
            {
                item.IsVisible = false;
                Model.UpdateMeshVisibility(item.Id, false);
            }
        }

        private void LODComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LODComboBox.SelectedIndex == 0 && Model.IsLowLOD)
            {
                Model.IsLowLOD = false;
            }
            else if (LODComboBox.SelectedIndex == 1 && !Model.IsLowLOD)
            {
                Model.IsLowLOD = true;
            }
        }
    }
}

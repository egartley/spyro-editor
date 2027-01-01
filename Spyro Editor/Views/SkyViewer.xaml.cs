using HelixToolkit.WinUI;
using Microsoft.UI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using SharpDX;
using Spyro_Editor.Contexts;
using Spyro_Editor.Models;
using Spyro_Editor.Rendering;
using System;

namespace Spyro_Editor.Views
{
    public sealed partial class SkyViewer : Page
    {
        private const float WorldSpaceDistance = 3000.0f;
        private readonly SkyViewerModel Model;
        private readonly PerspectiveCamera Camera;
        private readonly ViewportPointerInput PointerInput;
        private readonly ViewportMovement Movement;
        private bool IsClosed;

        public SkyViewer()
        {
            InitializeComponent();
            Model = new SkyViewerModel();
            PartList.Model = Model.Parts;
            PartList.SelectionChanged += Model.SelectPart;

            Camera = new PerspectiveCamera() { Position = Vector3.Zero, FarPlaneDistance = 1e6, NearPlaneDistance = 10 };
            Viewport.Camera = Camera;
            Viewport.EffectsManager = new PS1EffectsManager();
            Viewport.InputController = new CameraInputController();
            PointerInput = new ViewportPointerInput(Viewport);
            PointerInput.Clicked += PointerInput_Clicked;
            Movement = new ViewportMovement(Viewport, PointerInput, () => PartList.IsMenuOpen);
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.Parameter is SubfileContext context)
            {
                Movement.WindowHandle = Win32Interop.GetWindowFromWindowId(context.WindowId);
                try
                {
                    await Model.Load(context.Subfile.Level!);
                }
                catch (Exception)
                {
                    return;
                }
                if (IsClosed)
                {
                    // navigated away mid-load
                    Model.Close();
                    return;
                }
            }
            base.OnNavigatedTo(e);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            IsClosed = true;
            Movement.Stop();
            Model.Close();
            Viewport.EffectsManager.Dispose();
            base.OnNavigatedFrom(e);
        }

        private void PointerInput_Clicked(Windows.Foundation.Point position, bool isRightClick)
        {
            // outside world-space, the last face is drawn on top, not the nearest
            int face = -1;
            foreach (var hit in Viewport.FindHits(position))
            {
                if (hit.Geometry == Model.Mesh && hit.Tag is int index && index > face)
                {
                    face = index;
                    if (Model.IsWorldSpace)
                    {
                        break;
                    }
                }
            }
            int? partId = Model.GetFacePart(face);
            PartList.Select(partId);
            if (partId is not null && isRightClick)
            {
                PartList.ShowMenu(Viewport, position);
            }
        }

        private void Viewport_PointerWheelChanged(object sender, PointerRoutedEventArgs e)
        {
            if (Model.IsWorldSpace)
            {
                Movement.ChangeSpeed(e.GetCurrentPoint(Viewport).Properties.MouseWheelDelta);
            }
        }

        private void WorldSpaceCheckbox_Checked(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            Model.IsWorldSpace = true;
            Camera.Position = Vector3.Normalize(Camera.LookDirection) * -WorldSpaceDistance;
            Movement.Start();
        }

        private void WorldSpaceCheckbox_Unchecked(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            Movement.Stop();
            Model.IsWorldSpace = false;
            Camera.Position = Vector3.Zero;
        }
    }
}

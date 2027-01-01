using HelixToolkit.WinUI;
using Microsoft.UI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using Spyro_Editor.Constants;
using Spyro_Editor.Contexts;
using Spyro_Editor.Models;
using Spyro_Editor.Rendering;
using System;

namespace Spyro_Editor.Views
{
    public sealed partial class GroundViewer : Page
    {
        private readonly string[] LODLevels = { Enum.GetName(typeof(LODLevel), LODLevel.High)!, Enum.GetName(typeof(LODLevel), LODLevel.Low)! };
        private readonly GroundViewerModel Model;
        private readonly ViewportPointerInput PointerInput;
        private readonly ViewportMovement Movement;
        private bool IsClosed;

        public GroundViewer()
        {
            InitializeComponent();
            Model = new GroundViewerModel();
            LODComboBox.SelectedIndex = 0;
            PartList.Model = Model.Parts;
            PartList.SelectionChanged += Model.SelectPart;

            Viewport.Camera = new PerspectiveCamera() { FarPlaneDistance = 1e6, NearPlaneDistance = 10 };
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
                    await Model.Load(context.Subfile.Level!, context.Subfile.Game);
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
                Viewport.Camera.Position = Model.Centroid;
            }
            Movement.Start();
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

        private void Viewport_PointerWheelChanged(object sender, PointerRoutedEventArgs e)
        {
            Movement.ChangeSpeed(e.GetCurrentPoint(Viewport).Properties.MouseWheelDelta);
        }

        private void PointerInput_Clicked(Windows.Foundation.Point position, bool isRightClick)
        {
            if (SelectPartAt(position) && isRightClick)
            {
                PartList.ShowMenu(Viewport, position);
            }
        }

        private bool SelectPartAt(Windows.Foundation.Point position)
        {
            foreach (var hit in Viewport.FindHits(position))
            {
                if (hit.ModelHit is MeshGeometryModel3D { DataContext: GroundPartMeshModel mesh })
                {
                    PartList.Select(mesh.PartId);
                    return true;
                }
            }
            PartList.Select(null);
            return false;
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

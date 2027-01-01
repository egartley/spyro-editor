using HelixToolkit.SharpDX.Core;
using HelixToolkit.WinUI;
using SharpDX;
using SharpDX.Direct3D11;
using Spyro_Editor.Constants;
using Spyro_Editor.Rendering;
using Spyro_Editor.Utils;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Spyro_Editor.Binary;

namespace Spyro_Editor.Models
{
    public partial class GroundViewerModel : ObservableModel
    {
        private List<GroundPartModel> AllParts = [];
        public Vector3 Centroid;
        public GroundPartModel? SelectedPart;
        public ObservableCollection<GroundPartModel> VisibleParts = new();
        public ObservableCollection<PartListItem> ListItems = new();
        private DiffuseMaterialCollection Materials = new();
        private VertColorMaterial LowMaterial = new();
        public string? PartsTitle
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public bool IsLowLOD
        {
            get;
            set
            {
                field = value;
                foreach (GroundPartModel part in AllParts)
                {
                    part.IsLowLOD = value;
                }
            }
        }

        public async Task Load(LevelSubfile level, Game game)
        {
            SelectedPart = null;
            VisibleParts.Clear();
            AllParts.Clear();
            ListItems.Clear();
            Materials.Clear();
            SamplerStateDescription sampler = SamplerStateDescription.Default();
            sampler.AddressU = TextureAddressMode.Clamp;
            sampler.AddressV = TextureAddressMode.Clamp;
            sampler.Filter = Filter.MinMagPointMipLinear;
            TextureModel[] textures = await Task.Run(() => TextureModel.LoadAll(level, game));
            foreach (TextureModel texture in textures)
            {
                Materials.Add(new PS1DiffuseMaterial()
                {
                    DiffuseMap = new HelixToolkit.SharpDX.Core.TextureModel(ColorHelpers.ConvertRGBAToOpaqueColor4(texture.RGBA_COR), TextureModel.COR_SIZE, TextureModel.COR_SIZE),
                    DiffuseMapSampler = sampler
                });
            }
            // materials have to be created on the UI thread, geometry doesn't
            Material[] materials = [.. Materials];
            GroundPartModel[] parts = await Task.Run(() =>
            {
                GroundPartModel[] built = new GroundPartModel[level.Data!.Ground!.Parts.Length];
                for (int i = 0; i < built.Length; i++)
                {
                    built[i] = new GroundPartModel(level.Data!.Ground.Parts[i], i, level.Data!.TextureTable!, materials, LowMaterial, game);
                }
                return built;
            });
            foreach (GroundPartModel m in parts)
            {
                m.IsLowLOD = IsLowLOD;
                AllParts.Add(m);
                VisibleParts.Add(m);
                PartListItem item = new PartListItem() { Id = m.Id, IsVisible = true };
                item.PropertyChanged += PartListItem_PropertyChanged;
                ListItems.Add(item);
            }
            PartsTitle = $"Parts ({AllParts.Count})";
            Centroid = MathHelpers.MergeCentroids(AllParts.Select(p => p.Centroid));
        }

        private void PartListItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is PartListItem item && e.PropertyName == nameof(PartListItem.IsVisible) && AllParts.Find(p => p.Id == item.Id) is GroundPartModel part)
            {
                if (item.IsVisible)
                {
                    VisibleParts.Add(part);
                }
                else
                {
                    VisibleParts.Remove(part);
                }
            }
        }

        public void SetAllPartsVisible(bool isVisible)
        {
            foreach (PartListItem item in ListItems)
            {
                item.IsVisible = isVisible;
            }
        }

        public void SelectPart(int? id)
        {
            if (SelectedPart is not null)
            {
                SelectedPart.IsSelected = false;
            }
            SelectedPart = AllParts.Find(p => p.Id == id);
            if (SelectedPart is not null)
            {
                SelectedPart.IsSelected = true;
            }
        }

        public void Close()
        {
            SelectedPart = null;
            foreach (GroundPartModel partModel in AllParts)
            {
                foreach (var m in partModel.LowMeshes)
                {
                    m.Mesh.ClearAllGeometryData();
                }
                foreach (var m in partModel.HighMeshes)
                {
                    m.Mesh.ClearAllGeometryData();
                }
            }
            Materials.Clear();
            ListItems.Clear();
            AllParts.Clear();
            VisibleParts.Clear();
        }
    }

    public class PartListItem : ObservableModel
    {
        public int Id;
        public bool IsVisible
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}

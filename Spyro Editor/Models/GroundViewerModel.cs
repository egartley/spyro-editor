using HelixToolkit.SharpDX.Core;
using HelixToolkit.WinUI;
using SharpDX;
using SharpDX.Direct3D11;
using Spyro_Editor.Constants;
using Spyro_Editor.Binary.Level;
using Spyro_Editor.Rendering;
using Spyro_Editor.Utils;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Spyro_Editor.Models
{
    public partial class GroundViewerModel
    {
        private List<GroundPartModel> AllParts = [];
        public Vector3 Centroid;
        public GroundPartModel? SelectedPart;
        public ObservableCollection<GroundPartModel> VisibleParts = new();
        public ObservableCollection<PartListItem> ListItems = new();
        private DiffuseMaterialCollection Materials = new();
        private VertColorMaterial LowMaterial = new();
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

        public async Task Load(Level level, Game game)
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
            foreach (Texture texture in level.Data!.Textures!)
            {
                Materials.Add(new PS1DiffuseMaterial()
                {
                    DiffuseMap = new TextureModel(texture.COR, Texture.COR_SIZE, Texture.COR_SIZE),
                    DiffuseMapSampler = sampler
                });
            }
            // only the geometry is built off the UI thread
            Material[] materials = [.. Materials];
            GroundPartModel[] parts = await Task.Run(() =>
            {
                GroundPartModel[] built = new GroundPartModel[level.Data!.Ground!.Parts.Length];
                for (int i = 0; i < built.Length; i++)
                {
                    built[i] = new GroundPartModel(level.Data!.Ground.Parts[i], i, level.Data!.Textures!, materials, LowMaterial, game);
                }
                return built;
            });
            foreach (GroundPartModel m in parts)
            {
                m.IsLowLOD = IsLowLOD;
                AllParts.Add(m);
                VisibleParts.Add(m);
                ListItems.Add(new PartListItem() { Id = m.Id, IsVisible = true });
            }
            Centroid = MathHelpers.MergeCentroids(AllParts.Select(p => p.Centroid));
        }

        public void UpdateMeshVisibility(int id, bool setVisible)
        {
            bool isVisible = VisibleParts.Where(p => p.Id == id).Any();
            if (setVisible)
            {
                if (!isVisible)
                {
                    VisibleParts.Add(AllParts.Find(p => p.Id == id)!);
                }
            }
            else if (isVisible)
            {
                VisibleParts.Remove(VisibleParts.Where(p => p.Id == id).First());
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

    public class PartListItem : INotifyPropertyChanged
    {
        public int Id;
        public bool IsVisible
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

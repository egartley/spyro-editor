using HelixToolkit.SharpDX.Core;
using HelixToolkit.WinUI;
using SharpDX;
using Spyro_Editor.Binary;
using Spyro_Editor.Binary.Level.Data;
using Spyro_Editor.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Spyro_Editor.Models
{
    public partial class SkyViewerModel : ObservableModel
    {
        public SkyMaterial SkyMaterial = new();
        private VertColorMaterial WorldSpaceMaterial = new();
        public PartListModel Parts = new();
        private Sky? Sky;
        private List<int> FaceParts = [];
        private int? SelectedPartId;
        public MeshGeometry3D? Mesh
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public MeshGeometry3D? SelectionMesh
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public bool IsWorldSpace
        {
            get;
            set { field = value; OnPropertyChanged(nameof(Material)); }
        }
        public Material Material => IsWorldSpace ? WorldSpaceMaterial : SkyMaterial;
        public Windows.UI.Color BackgroundColor
        {
            get;
            set { field = value; OnPropertyChanged(); }
        } = Windows.UI.Color.FromArgb(255, 0, 0, 0);

        public SkyViewerModel()
        {
            Parts.VisibilityChanged += Parts_VisibilityChanged;
        }

        public async Task Load(LevelSubfile level)
        {
            Sky sky = level.Data!.Sky!;
            List<int> faceParts = [];
            MeshGeometry3D mesh = await Task.Run(() => BuildMesh(sky, Enumerable.Range(0, sky.Parts.Length), 1.0f, faceParts));
            Sky = sky;
            FaceParts = faceParts;
            Mesh = mesh;
            BackgroundColor = Windows.UI.Color.FromArgb(255, sky.ClearColor[0], sky.ClearColor[1], sky.ClearColor[2]);
            Parts.Load(sky.Parts.Length);
        }

        public int? GetFacePart(int face)
        {
            return face >= 0 && face < FaceParts.Count ? FaceParts[face] : null;
        }

        public void SelectPart(int? id)
        {
            SelectedPartId = id;
            UpdateSelectionMesh();
        }

        public void Close()
        {
            Sky = null;
            SelectedPartId = null;
            Parts.Clear();
            FaceParts.Clear();
            Mesh?.ClearAllGeometryData();
            Mesh = null;
            SelectionMesh?.ClearAllGeometryData();
            SelectionMesh = null;
        }

        private void Parts_VisibilityChanged(IReadOnlyList<PartListItem> items)
        {
            if (Sky is null)
            {
                return;
            }
            List<int> faceParts = [];
            Mesh = BuildMesh(Sky, Parts.Items.Where(p => p.IsVisible).Select(p => p.Id), 1.0f, faceParts);
            FaceParts = faceParts;
            UpdateSelectionMesh();
        }
        
        private void UpdateSelectionMesh()
        {
            SelectionMesh = Sky is not null && SelectedPartId is int id && Parts.Items[id].IsVisible ? BuildMesh(Sky, [id], 0.0f, []) : null;
        }

        private static MeshGeometry3D BuildMesh(Sky sky, IEnumerable<int> partIds, float alpha, List<int> faceParts)
        {
            // normally drawn without depth testing, so faces have to stay in file order
            Vector3Collection vertices = new Vector3Collection();
            Color4Collection colors = new Color4Collection();
            IntCollection indices = new IntCollection();
            foreach (int id in partIds)
            {
                SkyPart part = sky.Parts[id];
                foreach (int[] face in part.Faces)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        int[] v = part.Vertices[face[i]];
                        int[] c = part.Colors[face[i + 3]];
                        vertices.Add(new Vector3(v[0], v[1], v[2]));
                        colors.Add(new Color4(c[0] / 255.0f, c[1] / 255.0f, c[2] / 255.0f, alpha));
                        indices.Add(indices.Count);
                    }
                    faceParts.Add(id);
                }
            }
            return new MeshGeometry3D()
            {
                Positions = vertices,
                Colors = colors,
                Indices = indices,
                ReturnMultipleHitsOnHitTest = true
            };
        }
    }
}

using HelixToolkit.SharpDX.Core;
using HelixToolkit.WinUI;

namespace Spyro_Editor.Models
{
    public class GroundPartMeshModel : ObservableModel
    {
        public int PartId;
        public Material Material;
        public MeshGeometry3D Mesh;
        public bool IsSelected
        {
            get;
            set { field = value; OnPropertyChanged(nameof(PostEffects)); }
        }
        public string PostEffects => IsSelected ? PartListModel.SelectionEffect : string.Empty;

        public GroundPartMeshModel(int partId, Material material, MeshGeometry3D mesh)
        {
            PartId = partId;
            Material = material;
            Mesh = mesh;
        }
    }
}

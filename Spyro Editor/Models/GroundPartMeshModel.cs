using HelixToolkit.SharpDX.Core;
using HelixToolkit.WinUI;

namespace Spyro_Editor.Models
{
    public class GroundPartMeshModel : ObservableModel
    {
        public const string SelectionEffect = "selection";
        public int PartId;
        public Material Material;
        public MeshGeometry3D Mesh;
        public bool IsSelected
        {
            get;
            set { field = value; OnPropertyChanged(nameof(PostEffects)); }
        }
        public string PostEffects => IsSelected ? SelectionEffect : string.Empty;

        public GroundPartMeshModel(int partId, Material material, MeshGeometry3D mesh)
        {
            PartId = partId;
            Material = material;
            Mesh = mesh;
        }
    }
}

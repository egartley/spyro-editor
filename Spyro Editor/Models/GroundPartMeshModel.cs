using HelixToolkit.SharpDX.Core;
using HelixToolkit.WinUI;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Spyro_Editor.Models
{
    public class GroundPartMeshModel : INotifyPropertyChanged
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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

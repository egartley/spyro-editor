using Spyro_Editor.Binary.Level.Scene.Scene.Scene;
using System.Collections.ObjectModel;

namespace Spyro_Editor.Models
{
    public class MobyInstancesModel : ObservableModel
    {
        public ObservableCollection<MobyInstanceItem> Items = new();
        public string? HeaderText
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }

        public void Load(MobyInstance[] instances)
        {
            Items.Clear();
            foreach(MobyInstance instance in instances)
            {
                Items.Add(new MobyInstanceItem(instance));
            }
            HeaderText = $"All Instances ({Items.Count})";
        }
    }

    public class MobyInstanceItem
    {
        public string Title;
        public string Subtitle;
        public string Subtitle2;

        public MobyInstanceItem(MobyInstance instance)
        {
            Title = "Class: " + instance.ClassID.ToString();
            Subtitle = $"Position: {instance.X}, {instance.Y}, {instance.Z}";
            Subtitle2 = $"Rotation: {instance.RotationX}, {instance.RotationY}, {instance.RotationZ}";
        }
    }
}

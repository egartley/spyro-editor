using Spyro_Editor.Binary;

namespace Spyro_Editor.Models
{
    public class OverviewModel : ObservableModel
    {
        public int PartCount
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public int TextureCount
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public int MobyInstanceCount
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public string? Title
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public string? Type
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }
        public string? DetectedLevel
        {
            get;
            set { field = value; OnPropertyChanged(); }
        }

        public void Load(Subfile subfile)
        {
            Title = $"Subfile {subfile.Id}";
            Type = subfile.Type.ToString();
            if (subfile.Level is not null)
            {
                PartCount = subfile.Level.Data!.Ground!.Parts.Length;
                TextureCount = (int)subfile.Level.Data!.TextureTable!.Count;
                MobyInstanceCount = subfile.Level.Scene!.MobyInstances!.Length;
                DetectedLevel = subfile.DisplayName.Split("- ")[1];
            }
            else
            {
                DetectedLevel = "(None)";
            }
        }
    }
}

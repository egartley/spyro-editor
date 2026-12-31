using Microsoft.UI.Xaml.Media.Imaging;
using Spyro_Editor.Binary;
using Spyro_Editor.Constants;
using Spyro_Editor.Utils;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;

namespace Spyro_Editor.Models
{
    public class TextureGalleryModel : ObservableModel
    {
        public ObservableCollection<TextureGalleryItem> Items = new();
        public ObservableCollection<TextureDetailGroupItem> DetailGroupItems = new();
        private TextureModel[] Textures = [];
        public bool HasDetails
        {
            get;
            set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasNoDetails)); }
        }
        public bool HasNoDetails => !HasDetails;

        public async Task Load(LevelSubfile level, Game game)
        {
            Items.Clear();
            Textures = await Task.Run(() => TextureModel.LoadAll(level, game));
            for(int i = 0; i < Textures.Length; i++)
            {
                Items.Add(new TextureGalleryItem(Textures[i], i));
            }
        }

        public void LoadDetails(int index)
        {
            TextureModel texture = Textures[index];
            DetailGroupItems.Clear();
            DetailGroupItems.Add(new TextureDetailGroupItem(index, texture.RGBA_COR, "COR", TextureModel.COR_SIZE, TextureModel.COR_SIZE, "Made up of 4 separate 32x32 textures"));
            if (texture.RGBA_TNY.Length > 0)
            {
                DetailGroupItems.Add(new TextureDetailGroupItem(index, texture.RGBA_TNY, "TNY", TextureModel.TNY_SIZE, TextureModel.TNY_SIZE, "Made up of 16 separate 16x16 textures"));
            }
            DetailGroupItems.Add(new TextureDetailGroupItem(index, texture.RGBA_MID, "MID", TextureModel.MID_SIZE, TextureModel.MID_SIZE, "Shown at mid-range to the camera"));
            DetailGroupItems.Add(new TextureDetailGroupItem(index, texture.RGBA_LOD, "LOD", TextureModel.LOD_SIZE, TextureModel.LOD_SIZE, "Shown at farther distances from the camera"));
            if (texture.RGBA_SPR.Length > 0)
            {
                DetailGroupItems.Add(new TextureDetailGroupItem(index, texture.RGBA_SPR, "SPR", TextureModel.SPR_SIZE, TextureModel.SPR_SIZE, "Unknown usage, same appearance as MID"));
            }
            HasDetails = true;
        }

        public void Close()
        {
            Items.Clear();
            DetailGroupItems.Clear();
            Textures = [];
        }
    }

    public class TextureGalleryItem
    {
        public int Index;
        public string DisplayText;
        public WriteableBitmap Bitmap;

        public TextureGalleryItem(TextureModel texture, int index)
        {
            Bitmap = new WriteableBitmap(64, 64);
            using (var stream = Bitmap.PixelBuffer.AsStream())
            {
                byte[] bgra = ArrayHelpers.ConvertRGBAToBGRA(texture.RGBA_COR);
                stream.Write(bgra, 0, bgra.Length);
            }
            Index = index;
            DisplayText = $"{index}";
        }
    }

    public class TextureDetailGroupItem
    {
        public int Index;
        public byte ImageWidth;
        public byte ImageHeight;
        public string GroupName;
        public string Dimensions;
        public string GroupDescription;
        public WriteableBitmap Bitmap;

        public TextureDetailGroupItem(int index, byte[] rgba, string group, byte width, byte height, string description)
        {
            Index = index;
            ImageWidth = width;
            ImageHeight = height;
            Bitmap = new WriteableBitmap(width, height);
            using (var stream = Bitmap.PixelBuffer.AsStream())
            {
                byte[] bgra = ArrayHelpers.ConvertRGBAToBGRA(rgba);
                stream.Write(bgra, 0, bgra.Length);
            }
            Dimensions = $"{width} x {height}";
            GroupName = group;
            GroupDescription = description;
        }
    }
}

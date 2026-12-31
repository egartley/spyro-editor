using Spyro_Editor.Binary;
using System;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Streams;

namespace Spyro_Editor.Utils
{
    public class SubfileTempFile
    {
        private static readonly string FolderName = $"instance{Environment.ProcessId}";

        public static async Task Write(Subfile subfile, string wadPath)
        {
            StorageFolder folder = await GetFolder();
            StorageFile file = await folder.CreateFileAsync(GetFileName(subfile), CreationCollisionOption.ReplaceExisting);
            byte[] buffer = await ReadFromWAD(subfile, wadPath);
            await FileIO.WriteBytesAsync(file, buffer);
        }

        public static async Task<byte[]> Read(Subfile subfile)
        {
            StorageFolder folder = await GetFolder();
            StorageFile file = await folder.GetFileAsync(GetFileName(subfile));
            var buffer = await FileIO.ReadBufferAsync(file);
            byte[] data = new byte[buffer.Length];
            using (var reader = DataReader.FromBuffer(buffer))
            {
                reader.ReadBytes(data);
            }
            return data;
        }

        public static async Task Delete(Subfile subfile)
        {
            StorageFolder folder = await GetFolder();
            IStorageItem? item = await folder.TryGetItemAsync(GetFileName(subfile));
            if (item is not null)
            {
                await item.DeleteAsync();
            }
        }

        public static async Task DeleteFolder()
        {
            IStorageItem? item = await ApplicationData.Current.TemporaryFolder.TryGetItemAsync(FolderName);
            if (item is not null)
            {
                await item.DeleteAsync();
            }
        }

        private static async Task<byte[]> ReadFromWAD(Subfile subfile, string wadPath)
        {
            byte[] buffer = new byte[subfile.Size];
            using (var stream = File.Open(wadPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                stream.Seek(subfile.Offset, SeekOrigin.Begin);
                await stream.ReadExactlyAsync(buffer, 0, (int)subfile.Size);
            }
            return buffer;
        }

        private static string GetFileName(Subfile subfile)
        {
            return $"sf{subfile.Id}.bin";
        }

        private static async Task<StorageFolder> GetFolder()
        {
            return await ApplicationData.Current.TemporaryFolder.CreateFolderAsync(FolderName, CreationCollisionOption.OpenIfExists);
        }
    }
}

using System;
using System.Drawing;
using System.IO;

namespace QuantumBitsComputerShopManagementSystem
{
    /// <summary>Saves and loads photos from a folder next to the program.</summary>
    internal static class ImageStore
    {
        private static string PathOf(string folder, string fileName)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folder, Path.GetFileName(fileName));
        }

        // Copies the bytes first so the file is not locked while it is on screen.
        public static Image LoadFile(string path)
        {
            using (MemoryStream stream = new MemoryStream(File.ReadAllBytes(path)))
            using (Image image = Image.FromStream(stream))
            {
                return new Bitmap(image);
            }
        }

        public static Image Load(string folder, string fileName)
        {
            string path = string.IsNullOrEmpty(fileName) ? null : PathOf(folder, fileName);
            if (path == null || !File.Exists(path))
            {
                path = PathOf(folder, "Default.png");
            }
            return File.Exists(path) ? LoadFile(path) : null;
        }

        public static string Save(string folder, string id, string sourcePath)
        {
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                id = id.Replace(invalid, '_');
            }
            string fileName = id + Path.GetExtension(sourcePath);
            string destination = PathOf(folder, fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            File.Copy(sourcePath, destination, true);
            return fileName;
        }
    }
}

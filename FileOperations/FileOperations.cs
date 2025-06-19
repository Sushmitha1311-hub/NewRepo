// In FileLibrary project

using System;
using System.IO;
using MathLibrary;

namespace FileLibrary
{
    // A static class cannot be instantiated. All members are accessed via the class name.
    public static class FileUtils
    {
        // No properties are needed in a static utility class.

        public static string ReadContent(string path)
        {
            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }
            else
            {
                throw new FileNotFoundException("File not found.", path);
            }
        }

        public static void WriteContent(string path, string content)
        {
            // This will create the file if it doesn't exist, or overwrite it if it does.
            File.WriteAllText(path, content);
        }

        public static void DeleteFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            else
            {
                throw new FileNotFoundException("Cannot delete because the file was not found.", path);
            }
        }

        public static void AppendContent(string path, string content)
        {
            // AppendAllText will create the file if it doesn't exist.
            File.AppendAllText(path, content);
        }
    }
}








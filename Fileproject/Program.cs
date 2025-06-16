using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileLibrary
{
    public class FolderOperations
    {
        public string FolderName { get; set; }
        public string FullPath { get; set; }

        /// <summary>
        /// Creates a new folder at the specified path.
        /// </summary>
        /// <param name="path">The full path where the folder should be created.</param>
        public void CreateFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            else
            {
                // Optionally, you could throw an exception or log that the folder already exists.
                // For this example, we'll just let it be, as the goal is to ensure the folder exists.
                Console.WriteLine($"Folder already exists at: {path}");
            }
        }

        /// <summary>
        /// Deletes a folder at the specified path.
        /// </summary>
        /// <param name="path">The full path of the folder to delete.</param>
        /// <param name="recursive">True to delete directories, subdirectories, and files in path; otherwise, false.</param>
        public void DeleteFolder(string path, bool recursive)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive);
            }
            else
            {
                throw new DirectoryNotFoundException($"Folder not found at: {path}");
            }
        }

        /// <summary>
        /// Checks if a folder exists at the specified path.
        /// </summary>
        /// <param name="path">The full path of the folder to check.</param>
        /// <returns>True if the folder exists, false otherwise.</returns>
        public bool FolderExists(string path)
        {
            return Directory.Exists(path);
        }

        /// <summary>
        /// Gets the names of all files in a specified folder.
        /// </summary>
        /// <param name="path">The full path of the folder.</param>
        /// <returns>A list of file names (not full paths) in the specified folder.</returns>
        public List<string> GetFilesInFolder(string path)
        {
            if (Directory.Exists(path))
            {
                // Get file names only, not full paths
                return Directory.GetFiles(path).Select(file => Path.GetFileName(file)).ToList();
            }
            else
            {
                throw new DirectoryNotFoundException($"Folder not found at: {path}");
            }
        }

        /// <summary>
        /// Gets the names of all subdirectories in a specified folder.
        /// </summary>
        /// <param name="path">The full path of the folder.</param>
        /// <returns>A list of subdirectory names (not full paths) in the specified folder.</returns>
        public List<string> GetSubFolders(string path)
        {
            if (Directory.Exists(path))
            {
                return Directory.GetDirectories(path).Select(dir => Path.GetFileName(dir)).ToList();
            }
            else
            {
                throw new DirectoryNotFoundException($"Folder not found at: {path}");
            }
        }
    }
}
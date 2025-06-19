using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace File_IO
{
    public class FileOperations
    {
        public string Name { get; set; }
        public string fullPath { get; set; }
        public string Content { get; set; }

        public string GetFullFileName()
        {
            return System.IO.Path.Combine(fullPath, Name);
        }

        public void CreateFile()
        {
            var fullPath = GetFullFileName();
            if (!System.IO.File.Exists(fullPath))
            {
                System.IO.File.Create(fullPath);
                Console.WriteLine($"File created at {fullPath}");
            }
            else
            {
                throw new System.IO.IOException($"File already exists at {fullPath}");
            }
        }
        public void ReadFile()
        {
            var fullPath = GetFullFileName();

            if (System.IO.File.Exists(fullPath))
            {
                Content = System.IO.File.ReadAllText(fullPath);
                Console.WriteLine($"Reading file at {fullPath}:\n{Content}");
            }
            else
            {
                throw new System.IO.FileNotFoundException($"File not found at {fullPath}");
            }
        }
        public void WriteFile(string content)
        {
            var fullPath = GetFullFileName();


            if (System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(fullPath)))
            {
                Content = content;
                System.IO.File.WriteAllText(fullPath, Content);
                Console.WriteLine($"Written to file at {fullPath}");
            }
            else
            {
                throw new System.IO.DirectoryNotFoundException($"Directory not found at {fullPath}");
            }
        }

        public void AppendToFile(string content)
        {
            var fullPath = GetFullFileName();

            // Check if the file exists before appending
            if (System.IO.File.Exists(fullPath))
            {
                Content = content; // Store the content to append
                System.IO.File.AppendAllText(fullPath, Content); // Append to the file
                Console.WriteLine($"Appended to file at {fullPath}");
            }
            else
            {
                throw new System.IO.FileNotFoundException($"File not found at {fullPath}");
            }
        }
        public void DeleteFile(string filePath)
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath); // Delete the file
                Console.WriteLine($"File deleted at {filePath}");
            }
            else
            {
                throw new System.IO.FileNotFoundException($"File not found at {filePath}");
            }
        }



    }
}
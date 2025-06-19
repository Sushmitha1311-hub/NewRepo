using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FileLibrary
{
    public class FileOperations
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public string content { get; set; }

        public string FullName(string path, string name)
        {
            return Path.Combine(FullPath, name);
        }
        public string ReadContent(string path)
        {
            if (File.Exists(path))
            {
                content = File.ReadAllText(FullPath);
                return content;
            }
            else
            {
                throw new Exception("doest have enough content");
            }
        }

        public void WriteContent(string path, string content)
        {
            if (File.Exists(path))
            {
                File.WriteAllText(path, content);
            }
            else
            {
                throw new Exception("");
            }
        }
        public void DeleteContent(string path, string content)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            else
            {
                throw new Exception("");
            }
        }

        public void AppendContent(string path, string content)
        {
            if (File.Exists(path))
            {
                File.AppendAllText(path, content);

            }
            else
            {
                throw new Exception("");
            }
        }
    }
}


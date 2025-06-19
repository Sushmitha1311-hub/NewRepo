using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileOperation2
{
   
    
        public class FileOperations
        {
            public string Name { get; set; }
            public string FullPath { get; set; }
            public string Content { get; set; }

            public string GetFullFileName()
            {
                return Path.Combine(FullPath, Name);
            }
            public void CreateFile()
            {
                string strFullFilePath = GetFullFileName();
                bool bFileExistsInfo = File.Exists(strFullFilePath);
                if (bFileExistsInfo == false)
                {


                    File.Create(strFullFilePath).Dispose(); // Create the file and close it immediately




                    //using (FileStream fs = File.Create(strFullFilePath))
                    //    {

                    //    }

                    //File.Create(CompletePath).Dispose(); // Create the file and close it immediately

                    //File.WriteAllText(CompletePath, ""); // Create the file with empty string if file not present 
                    //                                     //Draw back it replace existance file if already present with empty string 



                    Console.WriteLine($"File created at {strFullFilePath}");
                }
                else
                {

                    //throw new IOException($"File already exists at {CompletePath}");


                    Console.WriteLine($"File already exists at {strFullFilePath}");


                }

            }
            public void ReadFile()
            {
                string strFullFilePath = GetFullFileName();


                if (File.Exists(strFullFilePath))
                {
                    Content = File.ReadAllText(strFullFilePath);
                    Console.WriteLine($"Reading file at {strFullFilePath}:\n{Content}");
                }
                else
                {
                    //throw new FileNotFoundException($"File not found at {fullPath}");
                    Console.WriteLine($"File not found at {strFullFilePath}");

                }
            }
            public void WriteFile(string content)
            {
                string strFullFilePath = GetFullFileName();



                //if (Directory.Exists(strFullFilePath))  //checks Only Folder existence not File Existence



                if (Directory.Exists(Path.GetDirectoryName(strFullFilePath)))
                {
                    Content = content;                                               // Creating Instance Variable to store passed Content
                    File.WriteAllText(strFullFilePath, Content);                    //Write all content into a file using full file path details
                    Console.WriteLine($"Contents Written To {strFullFilePath} ");

                }
                else
                {

                    //throw new System.IO.DirectoryNotFoundException($"Directory not found at {FullPath}");
                    Console.WriteLine($"Directory not found at {strFullFilePath}");

                }


            }
            public void AppendToFile(string content)
            {
                string strFullFilePath = GetFullFileName();

                if (File.Exists(strFullFilePath))
                {
                    Content = content;                                   // Creating Instance Variable to store passed Content
                    File.AppendAllText(strFullFilePath, Content);       //Updating the content into Existing File

                }
                else
                {
                    //throw new FileNotFoundException($"File not found at {FullPath}");

                    Console.WriteLine($"File not found at {strFullFilePath}");

                }

            }

            public void DeleteFile(string filePath)
            {
                if (File.Exists(filePath))
                {

                    File.Delete(filePath);
                    FullPath = filePath;
                    Console.WriteLine($"File deleted at {filePath}");
                }
                else
                {

                    //throw new FileNotFoundException($"File not found at {filePath}");
                    Console.WriteLine($"File not found at {filePath}");

                }


            }

            public bool FileExists(string filePath)             // Returns true or false whether file exists or not 
            {
                return File.Exists(filePath);
            }
        }
    
}
    


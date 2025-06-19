using File_IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace FileOperations_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var fileOps = new FileOperations
            {
                Name = "History.csv",
                fullPath =  ("C: \\Users\\HP 745 G6\\Desktop\\Test\\History.csv")

            };

            FileOperations f = new FileOperations();
            int SNo = 0;
            string Content()
            {
                Console.WriteLine("Enter Student Name:");
                string name = Console.ReadLine();
                Console.WriteLine("Enter Student Age:");
                string age = Console.ReadLine();
                Console.WriteLine("Enter Student Email:");
                string Email = Console.ReadLine();
                SNo++;
                return $"{SNo},{name},{age},{Email}" + "\n";
            }



            while (true)
            {
                fileOps.CreateFile();
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. List Students \n2. Add Student\n3.. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                       // f.ReadFile();
                        break;
                    case "2":
                        //f.AppendToFile();
                        break;
                    case "3":
                        Console.WriteLine("exit");

                        break;
                    default:
                        Console.WriteLine("Invalid choice! Try again.");
                        break;
                }
            }
        }
    }
}

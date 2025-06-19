using MathLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Student
{


    class Program
    {
        static void Main(string[] args)
        {
            FileOperationsMain.FileOperations fileOperations = new FileOperationsMain.FileOperations();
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
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. List Students \n2. Add Student\n3.. Exit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        FileOperations.ReadFile("C:\\Users\\source\\repos\\StudentDetails\\Student.csv");
                        break;
                    case "2":
                        FileOperations.AppendToFile("C:\\Users\\source\\repos\\StudentDetails\\Student.csv", Content());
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








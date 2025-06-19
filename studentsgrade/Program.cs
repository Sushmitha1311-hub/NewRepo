using System;
using System.Collections.Generic;

class Program
{
    // Dictionary to store student name and grade
    static Dictionary<string, List<int>> studentGrades = new Dictionary<string, List<int>>();

    static void Main()  
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Student Grade Tracker ---");
            Console.WriteLine("1. Add Student and Grade");
            Console.WriteLine("2. Display All Grades");
            Console.WriteLine("3. Calculate Average Grades");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option (1-4): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudentGrade();
                    break;
                case "2":
                    DisplayGrades();
                    break;
                case "3":
                    CalculateAverages();
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option, please try again.");
                    break;
            }
        }
    }

    static void AddStudentGrade()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        Console.Write("Enter grade (0-100): ");
        if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 0 && grade <= 100)
        {
            if (!studentGrades.ContainsKey(name))
                studentGrades[name] = new List<int>();

            studentGrades[name].Add(grade);
            Console.WriteLine("Grade added successfully.");
        }
        else
        {
            Console.WriteLine("Invalid grade. Please enter a number between 0 and 100.");
        }
    }

    static void DisplayGrades()
    {
        Console.WriteLine("\n--- Student Grades ---");
        foreach (var student in studentGrades)
        {
            Console.WriteLine($"{student.Key}: {string.Join(", ", student.Value)}");
        }
    }

    static void CalculateAverages()
    {
        Console.WriteLine("\n--- Average Grades ---");
        foreach (var student in studentGrades)
        {
            double average = 0;
            if (student.Value.Count > 0)
            {
                average = (double)student.Value.Sum() / student.Value.Count;
            }
            Console.WriteLine($"{student.Key}: Average = {average:F2}");
        }
    }
}


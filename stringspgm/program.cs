using System;

class Program
{
    static void Main()
    {
       
        Console.Write("Enter first string: ");
        string str1 = Console.ReadLine();

        Console.Write("Enter last string: ");
        string str2 = Console.ReadLine();

        string combined = str1 + " " + str2;

        bool areEqual = str1 == str2;
        Console.Write(combined);
    }
}
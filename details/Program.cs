using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your gender (M/F/O): ");
        string gender = Console.ReadLine();

        Console.Write("Enter your email address: ");
        string email = Console.ReadLine();

        Console.Write("Enter your weight (in kg): ");
        double weight = Convert.ToDouble(Console.ReadLine());

      
        Console.WriteLine("\n--- User Details ---");
        Console.WriteLine("Name     : " + name);
        Console.WriteLine("Age      : " + age);
        Console.WriteLine("Gender   : " + gender);
        Console.WriteLine("Email    : " + email);
        Console.WriteLine("Weight   : " + weight + " kg");
    }
}


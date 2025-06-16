using System;
  
class Program
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter third number: ");
        int num3 = Convert.ToInt32(Console.ReadLine());

        
        int highest;

        if (num1 >= num2 && num1 >= num3)
            highest = num1;
        else if (num2 >= num1 && num2 >= num3)
            highest = num2;
        else
            highest = num3;


        Console.WriteLine("\nThe highest number is: " + highest);
    }
}

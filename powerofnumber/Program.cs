using System;

class Program
{
    static void Main()
    {
        // enter a number 
        Console.Write("Enter the exponent limit (n): ");

        // Read and convert to int
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"\nPowers of 2 from 2^0 to 2^{n}:\n");

        // Loop from 0 to n
        for (int i = 0; i <= n; i++)
        {
            long result = (long)Math.Pow(2, i);  // long used for bigger numbers
            Console.WriteLine($"2^{i} = {result}");
        }
    }
}

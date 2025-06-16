using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consolecalculator
{
    internal class Complex;

namespace RootPowerCalculator
    {
        class Program
        {
            // Function to calculate power using loop
            static double CalculatePower(double baseNum, int exponent)
            {
                double result = 1;
                for (int i = 1; i <= exponent; i++)
                {
                    result *= baseNum;
                }
                return result;
            }

            // Function to calculate square root using Babylonian (Newton-Raphson) method
            static double CalculateSquareRoot(double number)
            {
                if (number < 0)
                    return double.NaN; // return Not-a-Number for negative input

                double guess = number / 2.0;
                for (int i = 0; i < 10; i++) // 10 iterations for better precision
                {
                    guess = (guess + number / guess) / 2.0;
                }
                return guess;
            }

            static void Main(string[] args)
            {
                bool continueRunning = true;

                while (continueRunning)
                {
                    Console.WriteLine("==== Root and Power Calculator ====");
                    Console.WriteLine("1. Calculate Power (a^b)");
                    Console.WriteLine("2. Calculate Square Root (√a)");
                    Console.WriteLine("3. Exit");
                    Console.Write("Enter your choice (1-3): ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            // Power calculation
                            Console.Write("Enter the base number: ");
                            double baseNum = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter the exponent (positive integer): ");
                            int exponent = Convert.ToInt32(Console.ReadLine());

                            double powerResult = CalculatePower(baseNum, exponent);
                            Console.WriteLine($"{baseNum}^{exponent} = {powerResult}");
                            break;

                        case 2:
                            // Square root calculation
                            Console.Write("Enter the number to find square root: ");
                            double number = Convert.ToDouble(Console.ReadLine());

                            if (number < 0)
                            {
                                Console.WriteLine("Cannot calculate square root of a negative number.");
                            }
                            else
                            {
                                double rootResult = CalculateSquareRoot(number);
                                Console.WriteLine($"√{number} = {rootResult}");
                            }
                            break;

                        case 3:
                            // Exit
                            continueRunning = false;
                            Console.WriteLine("Exiting the program. Goodbye!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice. Please select 1, 2, or 3.");
                            break;
                    }

                    Console.WriteLine(); // Blank line for readability
                }
            }
        }
    }
}
    


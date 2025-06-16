using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MathLibrary.classic;
using static MathLibrary.complex;

namespace MathLibrary
{
    public class Class1
    {
        class Program
        {
            static void Main(string[] args)
            {
                // Create instances of operation classes
                ArithmeticOperations arithmetic = new ArithmeticOperations();
                RootPowerOperations rootPower = new RootPowerOperations();

                while (true)
                {
                    // Display the operation menu
                    Console.WriteLine("\n==== Calculator Menu ====");
                    Console.WriteLine("1. Arithmetic Operations (+, -, *, /)");
                    Console.WriteLine("2. Power Operation");
                    Console.WriteLine("3. Square Root Operation");
                    Console.WriteLine("4. Exit");
                    Console.Write("Enter your choice (1-4): ");

                    int choice;
                    if (!int.TryParse(Console.ReadLine(), out choice))
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                        continue;
                    }

                    double a, b, result;

                    switch (choice)
                    {
                        case 1:
                            // Arithmetic operation
                            Console.Write("Enter first number: ");
                            a = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter second number: ");
                            b = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter operation (+, -, *, /): ");
                            char op = Convert.ToChar(Console.ReadLine());

                            switch (op)
                            {
                                case '+':
                                    result = arithmetic.Add(a, b);
                                    Console.WriteLine($"Result: {result}");
                                    break;
                                case '-':
                                    result = arithmetic.Subtract(a, b);
                                    Console.WriteLine($"Result: {result}");
                                    break;
                                case '*':
                                    result = arithmetic.Multiply(a, b);
                                    Console.WriteLine($"Result: {result}");
                                    break;
                                case '/':
                                    result = arithmetic.Divide(a, b);
                                    Console.WriteLine($"Result: {result}");
                                    break;
                                default:
                                    Console.WriteLine("Invalid arithmetic operator.");
                                    break;
                            }
                            break;

                        case 2:
                            // Power operation
                            Console.Write("Enter base number: ");
                            a = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter exponent: ");
                            int exponent = Convert.ToInt32(Console.ReadLine());

                            result = rootPower.Power(a, exponent);
                            Console.WriteLine($"Result: {a}^{exponent} = {result}");
                            break;

                        case 3:
                            // Square root operation
                            Console.Write("Enter number to find square root: ");
                            a = Convert.ToDouble(Console.ReadLine());

                            result = rootPower.SquareRoot(a);
                            Console.WriteLine($"Square Root of {a} is approximately: {result}");
                            break;

                        case 4:
                            // Exit
                            Console.WriteLine("Exiting program...");
                            return;

                        default:
                            Console.WriteLine("Invalid choice. Please select from 1 to 4.");
                            break;
                    }
                }
            }
        }
    }


}
    


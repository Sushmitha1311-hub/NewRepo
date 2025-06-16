using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{
    internal class classic
    {
        // This class provides basic arithmetic operations
        public class ArithmeticOperations
        {
            // Adds two numbers
            public double Add(double a, double b)
            {
                return a + b;
            }

            // Subtracts the second number from the first
            public double Subtract(double a, double b)
            {
                return a - b;
            }

            // Multiplies two numbers
            public double Multiply(double a, double b)
            {
                return a * b;
            }

            // Divides the first number by the second
            public double Divide(double a, double b)
            {
                // Check to avoid division by zero
                if (b == 0)
                {
                    Console.WriteLine("Cannot divide by zero.");
                    return 0;
                }
                return a / b;
            }
        }


    }
}

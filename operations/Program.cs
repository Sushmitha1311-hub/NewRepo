using System;                           // Importing System namespace for input/output
using System.Collections.Generic;       // (Not used in this program, can be removed)
using System.Text;                      // (Not used in this program, can be removed)

namespace Program                       // Namespace named 'Program'
{
    class Program                       // Class named 'Program'
    {
        static void Main(string[] args) // Main method: Entry point of the program
        {
            // Declare integer variables for operands and result
            int Num1, Num2, result;

            // Declare a character variable to store the selected operation 
            char option;

            // Prompt user to enter first number
            Console.Write("Enter the First Number : ");
            Num1 = Convert.ToInt32(Console.ReadLine()); // Read and convert input to integer

            // Prompt user to enter second number
            Console.Write("Enter the Second Number : ");
            Num2 = Convert.ToInt32(Console.ReadLine()); // Read and convert input to integer

            // Display main menu with operation options
            Console.WriteLine("Main Menu");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");

            // Ask user to choose an operation
            Console.Write("Enter the Operation you want to perform : ");
            option = Convert.ToChar(Console.ReadLine()); // Read user choice as a char (e.g., '1', '2', ...)

            // Perform the operation using switch-case based on the selected option
            switch (option)
            {
                case '1': // Addition
                    result = Num1 + Num2;
                    Console.WriteLine("The result of Addition is : {0}", result);
                    break;

                case '2': // Subtraction
                    result = Num1 - Num2;
                    Console.WriteLine("The result of Subtraction is : {0}", result);
                    break;

                case '3': // Multiplication
                    result = Num1 * Num2;
                    Console.WriteLine("The result of Multiplication is : {0}", result);
                    break;

                case '4': // Division
                    result = Num1 / Num2; // No check for divide-by-zero (could cause error if Num2 == 0)
                    Console.WriteLine("The result of Division is : {0}", result);
                    break;

                default: // If the user enters an invalid option
                    Console.WriteLine("Invalid Option");
                    break;
            }

            Console.ReadLine(); // Pause the program so the output stays visible
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consoleCalculator
{
    internal class Classic;
    
    class Program
    {
        static void Main(string[] args)
        {
            bool continueCalculation = true;

            while (continueCalculation)
            {
                Calculator calc = new Calculator();

                // Get operand1
                Console.Write("Enter the first number: ");
                calc.Operand1 = Convert.ToInt32(Console.ReadLine());

                // Get operand2
                Console.Write("Enter the second number: ");
                calc.Operand2 = Convert.ToInt32(Console.ReadLine());

                // Get operation
                Console.Write("Enter operation (+, -, *, /): ");
                char op = Convert.ToChar(Console.ReadLine());

                // Perform the operation
                calc.PerformOperation(op);

                // Ask user if they want to continue
                Console.Write("Do you want to perform another calculation? (y/n): ");
                char choice = Convert.ToChar(Console.ReadLine());
                if (choice != 'y' && choice != 'Y')
                {
                    continueCalculation = false;
                }

                Console.WriteLine(); // Add a line for better readability
            }

            Console.WriteLine("Calculator closed.");
        }
    }
}

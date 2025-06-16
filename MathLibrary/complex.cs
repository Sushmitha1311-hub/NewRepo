using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{


    
    internal class complex
    {
        // This class handles power and square root operations
        public class RootPowerOperations
        {
            // Calculates base raised to the power of exp onent using a loop
            public double Power(double baseNum, int exponent)
            {
                double result = 1;

                // Multiply baseNum 'exponent' times
                for (int i = 1; i <= exponent; i++)
                {
                    result *= baseNum;
                }

                return result;
            }

            // Approximates the square root using Newton-Raphson method
            public double SquareRoot(double number)
            {
                double guess = number / 2.0;
                double result = 0;

                // Perform 10 iterations to improve the guess
                for (int i = 0; i < 10; i++)
                {
                    result = 0.5 * (guess + number / guess);
                    guess = result;
                }

                return result;
            }
        }
    }

    }



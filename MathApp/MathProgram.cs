using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathApp
{
    internal class MathProgram
    {
        static void Main(string[] args)
        {
            //Math.Pow
            Console.Write("Enter a whole number: ");
            int wholeNum = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter an exponent number: ");
            int expoNum = Convert.ToInt32(Console.ReadLine());
            double power = Math.Pow(wholeNum, expoNum);

            //Math.Sqrt
            Console.Write("Enter a whole number: ");
            int wholeNum2 = Convert.ToInt32(Console.ReadLine());
            double sqrt = Math.Sqrt(wholeNum);
            
            Console.Write("Enter a fraction number: ");
            double fracNum = Convert.ToDouble(Console.ReadLine());
            
            //Math.Round
            double round = Math.Round(fracNum);

            //Math.Floor
            double floor = Math.Floor(fracNum);
            
            //Math.Ceiling
            double ceil = Math.Ceiling(fracNum);

            Console.WriteLine();
            Console.WriteLine("Math.Pow: " + wholeNum + "^"+ expoNum + " = " + power +
                            "\nMath.Sqrt: Square root of " + wholeNum2 + " = " + sqrt +
                            "\nMath.Round: Rounding " + fracNum + " will result to " + round +
                            "\nMath.Floor: Flooring " + fracNum + " will result to " + floor +
                            "\nMath.Ceiling: Ceiling " + fracNum + " will result to " + ceil);

        }
    }
}

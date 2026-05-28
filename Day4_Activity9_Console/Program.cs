using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day4_Activity9_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("IS Positive -3 " + Validator.IsPositive(-3));
            Console.WriteLine("IS Positive 34 " + Validator.IsPositive(34));
            Console.WriteLine("IS Positive 0.01 " + Validator.IsPositive(0.01));


            Console.WriteLine("Number 11 in range 1 to 10 " + Validator.IsInRange(11, 1, 10));
            Console.WriteLine("Number 11 in range 1 to 15 " + Validator.IsInRange(11, 1, 15));

            Console.WriteLine("Is Valid Password 'kamal'   " + Validator.IsPasswordValid("kamal"));
            Console.WriteLine("Is Valid Password 'kamal@IT#5456'  " + Validator.IsPasswordValid("kamal@IT#5456"));

            Console.ReadKey();
        }

     
    }
}

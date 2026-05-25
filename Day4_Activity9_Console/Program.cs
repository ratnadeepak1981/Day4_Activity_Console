using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day4_Activity9_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("IS Positive -3 " + IsPositive(-3));
            Console.WriteLine("IS Positive 34 " + IsPositive(34));
            Console.WriteLine("IS Positive 0.01 " + IsPositive(0.01));


            Console.WriteLine("Number 11 in range 1 to 10 " + IsInRange(11, 1, 10));
            Console.WriteLine("Number 11 in range 1 to 15 " + IsInRange(11, 1, 15));

            Console.WriteLine("Is Valid Password 'kamal'   " + IsPasswordValid("kamal"));
            Console.WriteLine("Is Valid Password 'kamal@IT#5456'  " + IsPasswordValid("kamal@IT#5456"));

            Console.ReadKey();
        }

        public static bool IsPositive(double number)
        {
            if (number < 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static bool IsInRange(int number, int min, int max)
        {
            if ((number >= min) && (number <= max))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsPasswordValid(string password)
        {
            if (password.Length > 8)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day4_Activity5_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Number;
            Console.Write("Enter the Number between 1 to 12 : ");
            if (int.TryParse(Console.ReadLine(), out Number))
            {
                PrintMultiplicationTable(Number);
            }
            else
            {
                Console.WriteLine("Invalid Number");
            }
            Console.ReadKey();
        }

        public static void PrintMultiplicationTable(int number)
        {
            if (number < 1 || number > 12)
            {
                Console.WriteLine("Number out of range (1-12)");
            }
            else
            {
                for (int i = 1; i <= 12; i++)
                {
                    int multiply = i * number;
                    Console.WriteLine($"{number} X {i} = {multiply} ");
                }
            }
        }
    }
}

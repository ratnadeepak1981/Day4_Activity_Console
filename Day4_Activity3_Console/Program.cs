namespace Day4_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Addition of 10 and 20 = " + Add(10, 20));
            Console.WriteLine("Subtract 20 by 5 = " + Subtract(20, 5));
            Console.WriteLine("Multiply 5 into 10 = " + Multiply(5, 10));
            Console.WriteLine("Divide 20 by 5 = " + Divide(20, 5));
        }

        static int Add(int a, int b) 
        { 
            return a + b;
        }
        static int Subtract(int a, int b)
        {
            return a - b;
        }
        static int Multiply(int a, int b) 
        {
            return a * b;
        }
        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Cannot divide by zero");
                return 0;
            }
            else
            {
                return a / b;
            }
        }
    }
}

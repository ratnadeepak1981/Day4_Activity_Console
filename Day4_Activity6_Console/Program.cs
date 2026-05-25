namespace Day4_Activity6_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("25 Celicus convert Fahrenheit = " + CelsiusToFahrenheit(25.00));
            Console.WriteLine("77 Fahrenheit convert Celicus = " + FahrenheitToCelsius(77.00));
        }

        public static double CelsiusToFahrenheit(double celsius)
        {
            double Fahrenhei = (celsius * (9.0 / 5.0)) + 32;
            return Fahrenhei;
        }
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            double Celsius= (fahrenheit - 32) * (5.0 / 9.0);
            return Celsius;
        }
    }
}

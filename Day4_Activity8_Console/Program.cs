namespace Day4_Activity8_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Greet();
            Greet("Deepak");
            

            Greet("Deepak", 5);
            Console.ReadKey();
        }
        public static void Greet()
        {
            Console.WriteLine("Hello,World!");
        }

        public static void Greet(string name)
        {
            Console.WriteLine($"Hello,{name}!");
        }

        public static void Greet(string name, int times)
        {
            for (int i = 0; i < times; i++) {
                Console.WriteLine($"Hello,{name}!");
            }
        }
    }
}

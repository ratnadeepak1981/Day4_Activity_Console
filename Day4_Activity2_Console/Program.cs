namespace Day4_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GreetUser("Deepak");
            Console.ReadKey();
        }

        static void GreetUser(string name)
        {
            Console.WriteLine($"Hello,{name}!");
        }
    }
}

namespace NotOperator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isActive = false;

            if (!isActive)
            {
                // runs when isActive is false
                Console.WriteLine("The system is not active.");
            } else
            {
                // runs when isActive is true
                Console.WriteLine("The system is active.");
            }


            Console.WriteLine("Hello, World!");
        }
    }
}

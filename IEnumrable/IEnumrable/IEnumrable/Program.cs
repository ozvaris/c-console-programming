namespace IEnumrable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GetNumbers() returning IEnumerable<int> (backed by a List) ===");
            IEnumerable<int> numbers = NumberService.GetNumbers();

            foreach (int n in numbers)
            {
                Console.WriteLine(n);
            }
        }
    }
}

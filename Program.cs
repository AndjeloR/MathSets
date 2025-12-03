namespace MathSets
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> A = Console.ReadLine().Split(' ').Select(int.Parse).ToList();
            List<int> B = Console.ReadLine().Split(' ').Select(int.Parse).ToList();

            var union = A.Union(B);
            var intersection = A.Intersect(B);
            var difference = A.Except(B);
            var concatenation = A.Concat(B);

            bool isSubset = A.Any(a => B.Contains(a));

            Console.WriteLine("Union: " + string.Join(" ", union));
            Console.WriteLine("Intersection: " + string.Join(" ", intersection));
            Console.WriteLine("Difference (A - B): " + string.Join(" ", difference));
            Console.WriteLine("Concatenation: " + string.Join(" ", concatenation));

        }
    }
}

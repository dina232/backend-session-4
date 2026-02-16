namespace Euclidean_Distance
{
    internal class Program
    {
        public struct Point
        {
            public double x;
            public double y;

        }
        static void Main(string[] args)
        {
            Point A = new Point();
            Console.WriteLine("Enter x and y for first point : ");
            A.x = double.Parse(Console.ReadLine());
            A.y = double.Parse(Console.ReadLine());
            Point B = new Point();
            Console.WriteLine("For second point : ");
            B.x = double.Parse(Console.ReadLine());
            B.y = double.Parse(Console.ReadLine());

            double result = Math.Sqrt(Math.Pow((B.x - A.x), 2) + Math.Pow((B.y - A.y), 2));

            Console.WriteLine("Distance = "+result);
        }
    }
}

using System;


namespace MethodExtraction
{
    class Program
    {
        static void Main(string[] args)
        {
            double x = CalculateX();

            Console.WriteLine($"x = {x:F3}");
        }

        static double CalculateX()
        {
            double factor1 = CalculateTangentFactor(1, 3, 2);
            double factor2 = CalculateTangentFactor(1, 2, 4);
            double factor3 = CalculateTangentFactor(1, 7, 5);

            return factor1 * factor2 * factor3;
        }

        static double CalculateTangentFactor(double a, double b, double c)
        {
            double argument = (a + Math.Sqrt(b)) / c;

            return Math.Tan(argument);
        }
    }
}
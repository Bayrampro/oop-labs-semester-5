
using System;
using System.Globalization;

namespace Lab06Variant
{
    class Cube
    {
        private double a;

        public double GetV()
        {
            return Math.Pow(a, 3);
        }

        public double GetS()
        {
            return 6 * a * a;
        }

        public double GetD()
        {
            return a * Math.Sqrt(3);
        }

        public void Load()
        {
#if DEBUG
            Console.Write("Введите длину ребра куба: ");
#endif
            a = double.Parse(Console.ReadLine()!,
                CultureInfo.InvariantCulture);
        }

        public void Info()
        {
            Console.WriteLine();
            Console.WriteLine("Куб");
            Console.WriteLine($"Длина ребра a = {a:F2}");
            Console.WriteLine($"Объём V = {GetV():F2}");
            Console.WriteLine($"Площадь S = {GetS():F2}");
            Console.WriteLine($"Диагональ d = {GetD():F2}");
        }
    }
}

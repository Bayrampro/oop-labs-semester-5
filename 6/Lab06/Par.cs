
using System;
using System.Globalization;

namespace Lab06
{
    class Par
    {
        private double a;
        private double b;
        private double c;

        public double GetV()
        {
            return a * b * c;
        }

        public double GetS()
        {
            return 2 * (a * b + b * c + a * c);
        }

        public void Load()
        {
#if DEBUG
            Console.Write("Введите сторону a: ");
#endif
            a = double.Parse(Console.ReadLine()!,
                CultureInfo.InvariantCulture);

#if DEBUG
            Console.Write("Введите сторону b: ");
#endif
            b = double.Parse(Console.ReadLine()!,
                CultureInfo.InvariantCulture);

#if DEBUG
            Console.Write("Введите сторону c: ");
#endif
            c = double.Parse(Console.ReadLine()!,
                CultureInfo.InvariantCulture);
        }

        public void Info()
        {
            Console.WriteLine();
            Console.WriteLine("Прямоугольный параллелепипед");
            Console.WriteLine($"Сторона a = {a:F2}");
            Console.WriteLine($"Сторона b = {b:F2}");
            Console.WriteLine($"Сторона c = {c:F2}");
            Console.WriteLine($"Объём V = {GetV():F2}");
            Console.WriteLine($"Площадь S = {GetS():F2}");
        }
    }
}

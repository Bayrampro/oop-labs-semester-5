
using System;
using System.Globalization;

namespace Lab07
{
    class Par
    {
        private double a;
        private double b;
        private double c;

        // Конструктор без параметров
        public Par() : this(1, 1, 1)
        {
        }

        // Конструктор с одним параметром
        public Par(double side) : this(side, side, side)
        {
        }

        // Конструктор с тремя параметрами
        public Par(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        // Вычисление объёма
        public double GetV()
        {
            return a * b * c;
        }

        // Объём после масштабирования
        public double GetV(double scale)
        {
            return GetV() * Math.Pow(scale, 3);
        }

        // Вычисление площади поверхности
        public double GetS()
        {
            return 2 * (a * b + b * c + a * c);
        }

        // Площадь после масштабирования
        public double GetS(double scale)
        {
            return GetS() * Math.Pow(scale, 2);
        }

        // Загрузка полей объекта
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

        // Статический метод создания объекта
        public static Par CreateParFromFile()
        {
            Par p = new Par();
            p.Load();

            return p;
        }

        // Вывод информации
        public void Info()
        {
            Info(2);
        }

        // Вывод с заданной точностью
        public void Info(int digits)
        {
            string format = "F" + digits;

            Console.WriteLine("Параллелепипед");
            Console.WriteLine("a = " + a.ToString(format));
            Console.WriteLine("b = " + b.ToString(format));
            Console.WriteLine("c = " + c.ToString(format));

            Console.WriteLine(
                "V = " + GetV().ToString(format));

            Console.WriteLine(
                "S = " + GetS().ToString(format));
        }
    }
}

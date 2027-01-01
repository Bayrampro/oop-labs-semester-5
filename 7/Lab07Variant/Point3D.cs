
using System;
using System.Globalization;

namespace Lab07Variant
{
    class Point3D
    {
        private double x;
        private double y;
        private double z;

        // Конструктор без параметров
        public Point3D() : this(0, 0, 0)
        {
        }

        // Конструктор с параметрами
        public Point3D(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        // Конструктор копирования
        public Point3D(Point3D other)
            : this(other.x, other.y, other.z)
        {
        }

        // Загрузка координат
        public void Load()
        {
#if DEBUG
            Console.Write("Введите X: ");
#endif
            double px = double.Parse(Console.ReadLine()!,
                CultureInfo.InvariantCulture);

#if DEBUG
            Console.Write("Введите Y: ");
#endif
            double py = double.Parse(Console.ReadLine()!,
                CultureInfo.InvariantCulture);

#if DEBUG
            Console.Write("Введите Z: ");
#endif
            double pz = double.Parse(Console.ReadLine()!,
                CultureInfo.InvariantCulture);

            Load(px, py, pz);
        }

        // Перегруженный метод Load
        public void Load(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        // Расстояние от начала координат
        public double Distance()
        {
            return Distance(0, 0, 0);
        }

        // Расстояние до другого объекта
        public double Distance(Point3D other)
        {
            return Distance(other.x, other.y, other.z);
        }

        // Расстояние до заданных координат
        public double Distance(double x, double y, double z)
        {
            return Math.Sqrt(
                Math.Pow(this.x - x, 2) +
                Math.Pow(this.y - y, 2) +
                Math.Pow(this.z - z, 2));
        }

        // Вывод информации
        public void Info()
        {
            Info("Точка");
        }

        // Вывод информации с названием
        public void Info(string title)
        {
            Console.WriteLine(title);

            Console.WriteLine($"X = {x:F2}");
            Console.WriteLine($"Y = {y:F2}");
            Console.WriteLine($"Z = {z:F2}");

            Console.WriteLine(
                $"Расстояние до начала координат: {Distance():F2}");
        }
    }
}

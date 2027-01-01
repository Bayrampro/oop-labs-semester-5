
using System;
using System.IO;

namespace Lab07Variant
{
    class Program
    {
        static void Run()
        {
            // Конструктор без параметров
            Point3D p1 = new Point3D();

#if DEBUG
            Console.WriteLine("Введите координаты точки A:");
#endif
            p1.Load();

            // Конструктор с параметрами
            Point3D p2 = new Point3D(0, 0, 0);

#if DEBUG
            Console.WriteLine("Введите координаты точки B:");
#endif
            p2.Load();

            // Конструктор копирования
            Point3D p3 = new Point3D(p1);

            Console.WriteLine();

            p1.Info("Точка A");

            Console.WriteLine();

            p2.Info("Точка B");

            Console.WriteLine();

            Console.WriteLine(
                $"Расстояние между A и B: {p1.Distance(p2):F2}");

            // Демонстрация перегруженного метода
            Console.WriteLine(
                $"Расстояние от A до (4, 6, 3): " +
                $"{p1.Distance(4, 6, 3):F2}");

            Console.WriteLine();

            p3.Info("Копия точки A");

            Console.WriteLine();

            // Демонстрация второй перегрузки Load
            p3.Load(0, 0, 0);
            p3.Info("Копия после изменения координат");

            Console.WriteLine();

            // Проверка независимости объектов
            p1.Info();
        }

        static void Main(string[] args)
        {
#if DEBUG
            Console.WriteLine("Режим Debug");
            Console.WriteLine();

            Run();
#else
            TextReader originalIn = Console.In;
            TextWriter originalOut = Console.Out;

            using StreamReader reader =
                new StreamReader("input.txt");

            using StreamWriter writer =
                new StreamWriter("output.txt");

            try
            {
                Console.SetIn(reader);
                Console.SetOut(writer);

                Run();
            }
            finally
            {
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }
#endif
        }
    }
}


using System;

namespace Lab01
{
    class Program
    {
        static void Main(string[] args)
        {
            // Исходные данные
            double w111 = 15.5;
            double bt = 8.2;
            double x = 4.0;
            double y = 3.0;
            double w = 2.5;

            // Вычисление выражения
            double Se = w111 + bt - x + y * w;

            // Вывод исходных данных
            Console.WriteLine("Лабораторная работа № 1");
            Console.WriteLine("Индивидуальный вариант № 2");
            Console.WriteLine();

            Console.WriteLine("Исходные данные:");
            Console.WriteLine("w111 = {0}", w111);
            Console.WriteLine("bt = {0}", bt);
            Console.WriteLine("x = {0}", x);
            Console.WriteLine("y = {0}", y);
            Console.WriteLine("w = {0}", w);

            Console.WriteLine();

            // Вывод результата
            Console.WriteLine("Формула: Se = w111 + bt - x + y * w");
            Console.WriteLine("Результат: Se = {0:F2}", Se);

            Console.ReadLine();
        }
    }
}

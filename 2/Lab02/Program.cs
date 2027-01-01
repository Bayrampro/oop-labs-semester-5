
using System;
using System.IO;
using System.Globalization;

namespace Lab02
{
    class Program
    {
        static void Main(string[] args)
        {
            // Сохраняем стандартные потоки
            TextReader originalIn = Console.In;
            TextWriter originalOut = Console.Out;

            using StreamReader reader = new StreamReader("input.txt");
            using StreamWriter writer = new StreamWriter("output.txt");

            try
            {
                // Перенаправляем ввод и вывод
                Console.SetIn(reader);
                Console.SetOut(writer);

                // Читаем радиус из файла
                string? input = Console.ReadLine();

                double r = double.Parse(
                    input!,
                    CultureInfo.InvariantCulture
                );

                // Константа по условию задания
                const double Pi = 3.14;

                // Проверка диапазона радиуса
                if (r <= 0 || r >= 100000)
                {
                    Console.WriteLine("ERROR");
                }
                else
                {
                    // Вычисляем длину окружности
                    double L = 2 * Pi * r;

                    // Вычисляем площадь круга
                    double S = Pi * r * r;

                    // Записываем результаты
                    Console.WriteLine(
                        L.ToString("F3", CultureInfo.InvariantCulture)
                    );

                    Console.WriteLine(
                        S.ToString("F3", CultureInfo.InvariantCulture)
                    );
                }
            }
            finally
            {
                // Восстанавливаем потоки
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }

            Console.WriteLine("Вычисления завершены.");
            Console.WriteLine("Результаты записаны в output.txt");
        }
    }
}

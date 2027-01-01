
using System;
using System.IO;
using System.Globalization;

namespace Lab03
{
    class Program
    {
        // Вычисление отдельного слагаемого
        static double GetTerm(int i, double X, double Y)
        {
            double numerator;

            double denominator =
                (double)i * (i + 2) * (i + 4);

            if (i == 1)
            {
                numerator = 1;
            }
            else if (i % 2 == 0)
            {
                numerator = -Math.Pow(X, i - 1);
            }
            else
            {
                numerator = Math.Pow(Y, i - 1);
            }

            return numerator / denominator;
        }

        static void Main(string[] args)
        {
            // Сохранение стандартных потоков
            TextReader originalIn = Console.In;
            TextWriter originalOut = Console.Out;

            using StreamReader reader =
                new StreamReader("input.txt");

            using StreamWriter writer =
                new StreamWriter("output.txt");

            try
            {
                // Перенаправление потоков
                Console.SetIn(reader);
                Console.SetOut(writer);

                // Чтение входных данных
                int t = Convert.ToInt32(Console.ReadLine());
                int N = Convert.ToInt32(Console.ReadLine());

                double X = double.Parse(
                    Console.ReadLine()!,
                    CultureInfo.InvariantCulture);

                double Y = double.Parse(
                    Console.ReadLine()!,
                    CultureInfo.InvariantCulture);

                // Начальные значения
                double Z = 0;
                int i = 1;

                // Проверка количества слагаемых
                if (N <= 0)
                {
                    Console.WriteLine("ERROR");
                    return;
                }

                // Выбор типа цикла
                switch (t)
                {
                    case 0:

                        // Цикл for
                        for (i = 1; i <= N; i++)
                        {
                            Z += GetTerm(i, X, Y);
                        }

                        break;

                    case 1:

                        // Цикл while
                        i = 1;

                        while (i <= N)
                        {
                            Z += GetTerm(i, X, Y);
                            i++;
                        }

                        break;

                    case 2:

                        // Цикл do while
                        i = 1;

                        do
                        {
                            Z += GetTerm(i, X, Y);
                            i++;
                        }
                        while (i <= N);

                        break;

                    default:
                        Console.WriteLine("ERROR");
                        return;
                }

                // Запись результата в файл
                Console.WriteLine(
                    Z.ToString("F7",
                        CultureInfo.InvariantCulture));
            }
            finally
            {
                // Восстановление потоков
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }

            Console.WriteLine("Вычисления завершены.");
            Console.WriteLine("Результат записан в output.txt");
        }
    }
}

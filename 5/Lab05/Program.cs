
using System;
using System.IO;
using System.Globalization;

namespace Lab05
{
    class Program
    {
        static void Main(string[] args)
        {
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

                // Чтение размеров матрицы
                int M = Convert.ToInt32(Console.ReadLine());
                int N = Convert.ToInt32(Console.ReadLine());

                int[,] matrix = new int[M, N];

                // Заполнение матрицы
                for (int i = 0; i < M; i++)
                {
                    string[] elements = Console.ReadLine()!
                        .Split(' ',
                            StringSplitOptions.RemoveEmptyEntries);

                    for (int j = 0; j < N; j++)
                    {
                        matrix[i, j] =
                            Convert.ToInt32(elements[j]);
                    }
                }

                // Вывод исходной матрицы
                Console.WriteLine("Исходная матрица:");

                for (int i = 0; i < M; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        Console.Write($"{matrix[i, j],5}");
                    }

                    Console.WriteLine();
                }

                double positiveSum = 0;
                int positiveCount = 0;

                // Поиск минимумов строк
                Console.WriteLine();
                Console.WriteLine("Минимумы строк:");

                for (int i = 0; i < M; i++)
                {
                    int min = matrix[i, 0];

                    for (int j = 0; j < N; j++)
                    {
                        if (matrix[i, j] < min)
                        {
                            min = matrix[i, j];
                        }

                        // Обработка положительных элементов
                        if (matrix[i, j] > 0)
                        {
                            positiveSum += matrix[i, j];
                            positiveCount++;
                        }
                    }

                    Console.WriteLine(min);
                }

                // Проверка наличия положительных элементов
                if (positiveCount == 0)
                {
                    Console.WriteLine(
                        "Положительные элементы отсутствуют.");
                    return;
                }

                // Среднее арифметическое положительных
                double sp = positiveSum / positiveCount;

                Console.WriteLine();
                Console.WriteLine(
                    "Среднее положительных элементов: " +
                    sp.ToString("F3",
                        CultureInfo.InvariantCulture));

                // Создание модифицированной матрицы
                char[,] modified = new char[M, N];

                for (int i = 0; i < M; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        if (matrix[i, j] < sp)
                        {
                            modified[i, j] = 'x';
                        }
                        else
                        {
                            modified[i, j] = 'y';
                        }
                    }
                }

                // Вывод модифицированной матрицы
                Console.WriteLine();
                Console.WriteLine("Модифицированная матрица:");

                for (int i = 0; i < M; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        Console.Write($"{modified[i, j],5}");
                    }

                    Console.WriteLine();
                }
            }
            finally
            {
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }

            Console.WriteLine("Вычисления завершены.");
            Console.WriteLine("Результат записан в output.txt");
        }
    }
}

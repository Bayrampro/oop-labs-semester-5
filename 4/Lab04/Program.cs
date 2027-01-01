
using System;
using System.IO;
using System.Globalization;

namespace Lab04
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
                // Перенаправление потоков
                Console.SetIn(reader);
                Console.SetOut(writer);

                // Чтение количества элементов
                int N = Convert.ToInt32(Console.ReadLine());

                string[] elements = Console.ReadLine()!
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                // Создание вещественного массива
                double[] numbers = new double[N];

                for (int i = 0; i < N; i++)
                {
                    numbers[i] = double.Parse(
                        elements[i],
                        CultureInfo.InvariantCulture);
                }

                // Начальные значения
                double sum = 0;
                double product = 1;
                double min = numbers[0];

                int count = 0;

                // Обработка элементов массива
                for (int i = 0; i < N; i++)
                {
                    sum += numbers[i];

                    // Произведение чисел меньше 50
                    if (numbers[i] < 50)
                    {
                        product *= numbers[i];
                        count++;
                    }

                    // Поиск минимального числа
                    if (numbers[i] < min)
                    {
                        min = numbers[i];
                    }
                }

                // Если подходящих чисел нет
                if (count == 0)
                {
                    product = 0;
                }

                // Среднее арифметическое
                double average = sum / N;

                // Сумма чисел больше среднего
                double sumAboveAverage = 0;

                for (int i = 0; i < N; i++)
                {
                    if (numbers[i] > average)
                    {
                        sumAboveAverage += numbers[i];
                    }
                }

                // Запись результатов в файл
                Console.WriteLine(
                    product.ToString(
                        CultureInfo.InvariantCulture));

                Console.WriteLine(
                    sumAboveAverage.ToString(
                        CultureInfo.InvariantCulture));

                Console.WriteLine(
                    min.ToString(
                        CultureInfo.InvariantCulture));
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


using System;
using System.IO;
using System.Globalization;

namespace Generator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Количество строк M: ");
            int M = Convert.ToInt32(Console.ReadLine());

            Console.Write("Количество столбцов N: ");
            int N = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("0 - целые числа");
            Console.WriteLine("1 - вещественные числа");
            Console.Write("Выберите тип: ");
            int type = Convert.ToInt32(Console.ReadLine());

            if (M <= 0 || N <= 0 || (type != 0 && type != 1))
            {
                Console.WriteLine("ERROR");
                return;
            }

            Random random = new Random();

            TextWriter originalOut = Console.Out;

            using StreamWriter writer =
                new StreamWriter("../Lab05/input.txt");

            try
            {
                Console.SetOut(writer);

                Console.WriteLine(M);
                Console.WriteLine(N);

                for (int i = 0; i < M; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        double value;

                        if (type == 0)
                        {
                            value = random.Next(-10, 11);
                        }
                        else
                        {
                            value = random.Next(-20, 21) / 2.0;
                        }

                        Console.Write(
                            value.ToString(
                                CultureInfo.InvariantCulture));

                        if (j < N - 1)
                        {
                            Console.Write(" ");
                        }
                    }

                    Console.WriteLine();
                }
            }
            finally
            {
                Console.SetOut(originalOut);
            }

            Console.WriteLine("Файл input.txt создан.");
        }
    }
}

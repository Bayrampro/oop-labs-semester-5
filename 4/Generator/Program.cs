
using System;
using System.IO;
using System.Globalization;

namespace Generator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Количество элементов N: ");
            int N = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("0 - целые числа");
            Console.WriteLine("1 - вещественные числа");
            Console.Write("Выберите тип: ");

            int type = Convert.ToInt32(Console.ReadLine());

            if (N <= 0 || (type != 0 && type != 1))
            {
                Console.WriteLine("ERROR");
                return;
            }

            Random random = new Random();

            TextWriter originalOut = Console.Out;

            using StreamWriter writer =
                new StreamWriter("../Lab04/input.txt");

            try
            {
                Console.SetOut(writer);

                Console.WriteLine(N);

                for (int i = 0; i < N; i++)
                {
                    double value;

                    if (type == 0)
                    {
                        value = random.Next(0, 101);
                    }
                    else
                    {
                        value = random.Next(0, 201) / 2.0;
                    }

                    Console.Write(
                        value.ToString(
                            CultureInfo.InvariantCulture));

                    if (i < N - 1)
                    {
                        Console.Write(" ");
                    }
                }

                Console.WriteLine();
            }
            finally
            {
                Console.SetOut(originalOut);
            }

            Console.WriteLine("Файл input.txt создан.");
        }
    }
}

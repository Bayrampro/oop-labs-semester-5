
using System;
using System.IO;

namespace Lab07
{
    class Program
    {
        static void Run()
        {
            // Конструктор без параметров
            Par p1 = new Par();

            // Конструктор с одним параметром
            Par p2 = new Par(2);

            // Конструктор с тремя параметрами
            Par p3 = new Par(2, 3, 4);

            Console.WriteLine("Конструктор без параметров:");
            p1.Info();

            Console.WriteLine();

            Console.WriteLine("Конструктор с одним параметром:");
            p2.Info();

            Console.WriteLine();

            Console.WriteLine("Конструктор с тремя параметрами:");
            p3.Info();

            Console.WriteLine();

            // Создание объекта с входными данными
            Par p4 = Par.CreateParFromFile();

            Console.WriteLine("Загруженный объект:");
            p4.Info(3);

            Console.WriteLine();

            // Демонстрация перегруженных методов
            Console.WriteLine("Масштабирование в 2 раза:");
            Console.WriteLine($"V = {p4.GetV(2):F2}");
            Console.WriteLine($"S = {p4.GetS(2):F2}");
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
                new StreamReader("par_input.txt");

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


using System;
using System.IO;

namespace Lab06Variant
{
    class Program
    {
        static void Main(string[] args)
        {
#if DEBUG
            Console.WriteLine("Режим Debug");

            Cube cube = new Cube();

            cube.Load();
            cube.Info();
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

                Cube cube = new Cube();

                cube.Load();
                cube.Info();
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

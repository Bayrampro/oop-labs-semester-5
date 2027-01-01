
using System;
using System.IO;

namespace Lab06
{
    class Program
    {
        static void Main(string[] args)
        {
#if DEBUG
            Console.WriteLine("Режим Debug");

            Par p = new Par();

            p.Load();
            p.Info();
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

                Par p = new Par();

                p.Load();
                p.Info();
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


using System;

namespace Lab09Variant
{
    class Program
    {
        static void Main(string[] args)
        {
            IEquipment[] equipment =
            {
                new Server(
                    "Dell PowerEdge", 128),

                new Laptop(
                    "Apple MacBook Pro", 18),

                new PersonalComputer(
                    "ASUS Desktop PC",
                    "NVIDIA RTX 4070")
            };

            Console.WriteLine("Лабораторная работа № 9");
            Console.WriteLine("Индивидуальное задание");
            Console.WriteLine();

            for (int i = 0; i < equipment.Length; i++)
            {
                Console.WriteLine($"Объект № {i + 1}");

                Console.WriteLine(
                    $"Класс: {equipment[i].GetType().Name}");

                equipment[i].Info();
                equipment[i].Start();

                Console.WriteLine();
            }
        }
    }
}


using System;

namespace Lab08
{
    class Program
    {
        static void Main(string[] args)
        {
            // Массив объектов базового типа
            ComputerEquipment[] equipment =
            {
                new ComputerEquipment(
                    "HP",
                    "ProDesk",
                    8,
                    OperatingSystemType.Windows),

                new Server(
                    "Dell",
                    "PowerEdge",
                    128,
                    OperatingSystemType.Linux,
                    2),

                new Laptop(
                    "Apple",
                    "MacBook Pro",
                    16,
                    OperatingSystemType.MacOS,
                    18),

                new PersonalComputer(
                    "ASUS",
                    "Desktop PC",
                    32,
                    OperatingSystemType.Windows,
                    "NVIDIA RTX 4070")
            };

            Console.WriteLine("Лабораторная работа № 8");
            Console.WriteLine("Проектирование иерархии классов");
            Console.WriteLine("Индивидуальный вариант № 2");
            Console.WriteLine();

            // Демонстрация полиморфизма
            for (int i = 0; i < equipment.Length; i++)
            {
                Console.WriteLine($"Объект № {i + 1}");

                Console.WriteLine(
                    $"Класс: {equipment[i].GetType().Name}");

                equipment[i].Info();

                Console.WriteLine();
            }
        }
    }
}

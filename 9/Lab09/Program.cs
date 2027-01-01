
using System;

namespace Lab09
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа № 9");
            Console.WriteLine("Учебная задача");
            Console.WriteLine();

            Human human = new Human(
                "Иванов Иван Иванович", 50);

            human.Plus(5);
            human.Minus(1);
            human.DrawObject();

            Console.WriteLine();

            Car car = new Car(
                "Hyundai", "ix35", 120);

            car.Plus(25);
            car.Minus(11);
            car.DrawObject();
        }
    }
}

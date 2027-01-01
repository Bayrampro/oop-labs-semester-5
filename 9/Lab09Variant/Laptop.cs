
using System;

namespace Lab09Variant
{
    public class Laptop : IEquipment
    {
        private string model;
        private double batteryHours;

        public Laptop(
            string model,
            double batteryHours)
        {
            this.model = model;
            this.batteryHours = batteryHours;
        }

        public string Name
        {
            get
            {
                return model;
            }
        }

        public void Start()
        {
            Console.WriteLine(
                "Запуск ноутбука от аккумулятора.");
        }

        public void Info()
        {
            Console.WriteLine("Тип: Ноутбук");
            Console.WriteLine($"Модель: {Name}");

            Console.WriteLine(
                $"Автономная работа: {batteryHours} ч.");
        }
    }
}

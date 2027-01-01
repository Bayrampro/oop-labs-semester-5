
using System;

namespace Lab09Variant
{
    public class PersonalComputer : IEquipment
    {
        private string model;
        private string graphicsCard;

        public PersonalComputer(
            string model,
            string graphicsCard)
        {
            this.model = model;
            this.graphicsCard = graphicsCard;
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
                "Запуск персонального компьютера.");
        }

        public void Info()
        {
            Console.WriteLine(
                "Тип: Персональный компьютер");

            Console.WriteLine($"Модель: {Name}");

            Console.WriteLine(
                $"Видеокарта: {graphicsCard}");
        }
    }
}

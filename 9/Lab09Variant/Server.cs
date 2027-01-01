
using System;

namespace Lab09Variant
{
    public class Server : IEquipment
    {
        private string model;
        private int ram;

        public Server(string model, int ram)
        {
            this.model = model;
            this.ram = ram;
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
                "Запуск серверных служб.");
        }

        public void Info()
        {
            Console.WriteLine("Тип: Сервер");
            Console.WriteLine($"Модель: {Name}");
            Console.WriteLine(
                $"Оперативная память: {ram} ГБ");
        }
    }
}

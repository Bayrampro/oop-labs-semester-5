
using System;

namespace Lab08
{
    public class Server : ComputerEquipment
    {
        private int rackUnits;

        public Server(
            string brand,
            string model,
            int ram,
            OperatingSystemType os,
            int rackUnits)
            : base(brand, model, ram, os)
        {
            this.rackUnits = rackUnits;
        }

        // Переопределение свойства
        public override string DeviceType
        {
            get
            {
                return "Сервер";
            }
        }

        // Переопределение метода
        public override void Info()
        {
            base.Info();

            Console.WriteLine(
                $"Высота корпуса: {rackUnits}U");
        }
    }
}

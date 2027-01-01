
using System;

namespace Lab08
{
    public class PersonalComputer : ComputerEquipment
    {
        private string graphicsCard;

        public PersonalComputer(
            string brand,
            string model,
            int ram,
            OperatingSystemType os,
            string graphicsCard)
            : base(brand, model, ram, os)
        {
            this.graphicsCard = graphicsCard;
        }

        public override string DeviceType
        {
            get
            {
                return "Персональный компьютер";
            }
        }

        public override void Info()
        {
            base.Info();

            Console.WriteLine(
                $"Видеокарта: {graphicsCard}");
        }
    }
}


using System;

namespace Lab08
{
    public class Laptop : ComputerEquipment
    {
        private double batteryHours;

        public Laptop(
            string brand,
            string model,
            int ram,
            OperatingSystemType os,
            double batteryHours)
            : base(brand, model, ram, os)
        {
            this.batteryHours = batteryHours;
        }

        public override string DeviceType
        {
            get
            {
                return "Ноутбук";
            }
        }

        public override void Info()
        {
            base.Info();

            Console.WriteLine(
                $"Время автономной работы: {batteryHours} ч.");
        }
    }
}

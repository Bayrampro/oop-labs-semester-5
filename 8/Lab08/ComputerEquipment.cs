
using System;

namespace Lab08
{
    public class ComputerEquipment
    {
        protected string brand;
        protected string model;
        protected int ram;
        protected OperatingSystemType os;

        // Конструктор базового класса
        public ComputerEquipment(
            string brand,
            string model,
            int ram,
            OperatingSystemType os)
        {
            this.brand = brand;
            this.model = model;
            this.ram = ram;
            this.os = os;
        }

        // Виртуальное свойство
        public virtual string DeviceType
        {
            get
            {
                return "Компьютерная техника";
            }
        }

        // Виртуальный метод
        public virtual void Info()
        {
            Console.WriteLine($"Тип: {DeviceType}");
            Console.WriteLine($"Производитель: {brand}");
            Console.WriteLine($"Модель: {model}");
            Console.WriteLine($"Оперативная память: {ram} ГБ");
            Console.WriteLine($"Операционная система: {os}");
        }
    }
}

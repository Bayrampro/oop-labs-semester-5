
using System;

namespace Lab09
{
    public class Car : ICalculate, IVisual
    {
        private string manufacturer;
        private string model;
        private int velocity;

        public Car(
            string manufacturer,
            string model,
            int velocity)
        {
            this.manufacturer = manufacturer;
            this.model = model;
            this.velocity = velocity;
        }

        public void Plus(int pPlus)
        {
            velocity += pPlus;
        }

        public void Minus(int pMinus)
        {
            velocity -= pMinus;
        }

        public string Name
        {
            get
            {
                return manufacturer + " - " +
                    model + " : " +
                    velocity + " км/ч";
            }

            set
            {
                model = value;
            }
        }

        public void DrawObject()
        {
            Console.WriteLine(@"      _________");
            Console.WriteLine(@" ____/         \____");
            Console.WriteLine(@"|                   |");
            Console.WriteLine(@"'---(O)-------(O)---'");

            Console.WriteLine(Name);
        }
    }
}

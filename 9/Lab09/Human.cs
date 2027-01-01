
using System;

namespace Lab09
{
    public class Human : ICalculate, IVisual
    {
        private string fio;
        private int age;

        public Human(string fio, int age)
        {
            this.fio = fio;
            this.age = age;
        }

        public void Plus(int pPlus)
        {
            age += pPlus;
        }

        public void Minus(int pMinus)
        {
            age -= pMinus;
        }

        public string Name
        {
            get
            {
                return fio + " : " + age;
            }

            set
            {
                fio = value;
            }
        }

        public void DrawObject()
        {
            Console.WriteLine(@"   O");
            Console.WriteLine(@"  /|\");
            Console.WriteLine(@"   |");
            Console.WriteLine(@"  / \");

            Console.WriteLine(Name);
        }
    }
}

using System;
using System.Collections.Generic;

namespace PrototypeExample
{
    public class Virus
    {
        public string Name;
        public string Species;
        public int Age;
        public double Weight;
        public List<Virus> Children = new List<Virus>();

        //глибоке копіювання (клонуються всі діти)
        public Virus DeepCopy()
        {
            Virus clone = (Virus)this.MemberwiseClone();
            clone.Children = new List<Virus>();
            foreach (var child in Children)
            {
                clone.Children.Add(child.DeepCopy());
            }
            return clone;
        }

        public void Print(string prefix = "")
        {
            Console.WriteLine($"{prefix}Virus: {Name}, Species: {Species}, Age: {Age}, Weight: {Weight}, Children: {Children.Count}");
            foreach (var child in Children)
            {
                child.Print(prefix + "   ");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            //створюємо сімейство вірусів
            Virus parent = new Virus { Name = "Alpha", Species = "Corona", Age = 2, Weight = 1.5 };
            Virus child = new Virus { Name = "Beta", Species = "Corona", Age = 1, Weight = 0.8 };
            Virus grandchild = new Virus { Name = "Gamma", Species = "Corona", Age = 0, Weight = 0.3 };
            child.Children.Add(grandchild);
            parent.Children.Add(child);
            //клонування
            Virus deep = parent.DeepCopy();
            Console.WriteLine("Оригiнал:");
            parent.Print();
            Console.WriteLine("Копiювання:");
            deep.Print();
        }
    }
}

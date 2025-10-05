using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheZoo
{
    // Base class for all animals
    internal abstract class Animal
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public double HeightInCM { get; set; }
        public double WeightInKG { get; set; }
        public bool IsHungry { get; set; }
        public bool IsEndangered { get; set; }

        // Constructor
        public Animal(string name = "Nameless", string gender = "Unknown", int age = 0, double heightInCM = 0, double weightInKG = 0, bool isHungry = true, bool isEndangered = false)
        {
            Name = name;
            Gender = gender;
            Age = age;
            HeightInCM = heightInCM;
            WeightInKG = weightInKG;
            IsHungry = isHungry;
            IsEndangered = isEndangered;
        }
        // virtual methods that can be overridden by derived classes
        public virtual void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }

        public virtual void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }

        public abstract void MakeSound();
    }
}

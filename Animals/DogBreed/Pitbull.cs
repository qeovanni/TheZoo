using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheZoo.Animals.DogBreed
{
    internal class Pitbull : Dog
    {
        // Unique property for Pitbull
        public bool IsProtective { get; set; }

        // Constructor
        public Pitbull(string name = "King", string gender = "Unknown", int age = 1,
                  double heightInCM = 1, double weightInKG = 1.0, bool isHungry = true, bool isEndangered = false,
                  string breed = "Pitbull", string favoriteToy = "Ball", bool isServiceDog = false, bool isProtective = true)
                  : base(name, gender, age, heightInCM, weightInKG, isHungry, isEndangered, breed, favoriteToy, isServiceDog)
        {
            IsProtective = isProtective;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} growls: Woof!");
        }
        // Unique method for Pitbull
        public void ProtectIfNeeded()
        {
            if (IsProtective)
            {
                Console.WriteLine($"{Name} is showing protective behavior!");
            }
            else
            {
                Console.WriteLine($"{Name} is friendly and not protective.");
            }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheZoo.Animals
{
    internal class Horse : Animal

    {
        // Unique property for Horse
        public double RunningSpeed { get; set; }

        public Horse(string name = "Dipper", string gender = "Unknown", int age = 0, double heightInCM = 0,
                     double weightInKG = 0, bool isHungry = true, bool isEndangered = false, double runningSpeed = 0)
                     : base(name, gender, age, heightInCM, weightInKG, isHungry, isEndangered)
        {
            RunningSpeed = runningSpeed;
        }


        // Mandatory method from Animal class
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says neigh!");
        }

        // Unique method for Horse
        public void Gallop()
        {
            Console.WriteLine($"{Name} is galloping at {RunningSpeed} km/h!");
        }
    }
}

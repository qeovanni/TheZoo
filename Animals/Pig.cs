using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheZoo.Animals
{
    internal class Pig : Animal
    {
        public int MudLevel { get; set; }
        public string FavoriteFood { get; set; }

        //Constructor
        public Pig(string name = "Andrés", string gender = "Unknown", int age = 0, double heightInCM = 0, double weightInKG = 0, bool isHungry = true,
                    bool isEndangered = false, int mudLevel = 0, string favoriteFood = "Corn") : base(name, gender, age, heightInCM, weightInKG, isHungry, isEndangered)
        {
            MudLevel = mudLevel;
            FavoriteFood = favoriteFood;

        }
        // Mandatory method from Animal class
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says: Oink oink!");
        }
        // Unique method for Pig
        public void RollInMud()
        {
            MudLevel++;
            Console.WriteLine($"{Name} rolls happily in the mud. Mud level is now {MudLevel}.");
            if (MudLevel >= 10)
            {
                Console.WriteLine($"{Name} is very dirty now. You should really clean {Name} up!");
            }
        }

        public void CleanUp()
        {
            MudLevel = 0;
            Console.WriteLine($"{Name} has been cleaned. Mud level reset.");
        }
    }
}


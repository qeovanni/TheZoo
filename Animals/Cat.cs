using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheZoo.Animals
{
    internal class Cat : Animal
    {
        // Unique properties for Cat
        public bool IsIndoorCat { get; set; }
        public string FavoriteSpot { get; set; }

        //Constructor
        public Cat(string name = "Luna", string gender = "Unknown", int age = 0, double heightInCM = 0, double weightInKG = 0, bool isHungry =
                    true, bool isEndangered = false, bool isIndoorCat = false, string favoriteSpot = "Bed") 
                    : base (name, gender, age, heightInCM, weightInKG, isHungry, isEndangered)
        {
            IsIndoorCat = isIndoorCat;
            FavoriteSpot = favoriteSpot;
        }

        // Mandatory method from Animal class
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says: Meow!");
        }

        // Unique method for Cat
        public void Purr()
        {
            Console.WriteLine($"{Name} is purring while lying on the {FavoriteSpot}.");
        }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheZoo.Animals.DogBreed
{
    internal class Poodle : Dog
    {
        // Unique property for Poodle
        public bool IsShowDog { get; set; }
        // Constructor
        public Poodle(string name = "Steve", string gender = "Unknown", int age = 1,
             double heightInCM = 1, double weightInKG = 1.0, bool isHungry = true, bool isEndangered = false,
             string breed = "Poodle", string favoriteToy = "Ball", bool isServiceDog = false, bool isShowDog = false)
             : base(name, gender, age, heightInCM, weightInKG, isHungry, isEndangered, breed, favoriteToy, isServiceDog)
        {
            IsShowDog = isShowDog;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks: Woof!");
        }
        // Unique method for Poodle
        public void PoseForShow()
        {
            if (IsShowDog)
            {
                Console.WriteLine($"{Name} strikes a graceful pose for the crowd.");
            }
            else
            {
                Console.WriteLine($"{Name} looks confused and sits down instead of posing.");
            }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheZoo.Animals
{
    internal class Dog : Animal
    {
        // Unique properties for Dog
        public string Breed { get; set; }
        public string FavoriteToy { get; set; }
        public bool IsServiceDog { get; set; }

        //Constructor
        public Dog(string name = "Doggy", string gender = "Unknown", int age = 1,
                   double heightInCM = 1, double weightInKG = 1.0, bool isHungry = true, bool isEndangered = false,
                   string breed = "Mixed", string favoriteToy = "Ball", bool isServiceDog = false)
           : base(name, gender, age, heightInCM, weightInKG, isHungry, isEndangered)
        {
            // Initialize unique properties
            Breed = breed;
            FavoriteToy = favoriteToy;
            IsServiceDog = isServiceDog;
        }

        // Mandatory methods from Animal class
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says Woof!");
        }
        public override void Eat()
        {
            Console.WriteLine($"{Name} is eating dogfood!");
        }
        public override void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping in the doghouse.");
        }

        // Unique methods for Dog
        public void FetchBall()
        {
            Console.WriteLine($"{Name} is fetching the ball!");
        }
    }
}
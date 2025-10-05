using System.Net.NetworkInformation;
using TheZoo.Animals.DogBreed;

namespace TheZoo.Animals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create instances of different animals
            Animal dog = new Dog();
            Animal cat = new Cat();
            Animal horse = new Horse();
            Animal pig = new Pig();
            Animal pitbull = new Pitbull();
            Animal poodle = new Poodle();
           
            // Create a list of animals
            List<Animal> animals = new List<Animal> { dog, cat, horse, pig, pitbull, poodle };
            // Iterate through the list and call MakeSound on each animal
            foreach (var animal in animals)
            {
                animal.MakeSound();
            }

        }
    }
}



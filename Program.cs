using System;
using System.Collections.Generic;

namespace AnimalKingdom
{
internal abstract class Animal
{
  public string Name { get; set; }
        public int Age { get; set; }
        public string Habitat { get; set; }
        public string FoodType { get; set; }

        protected Animal(string name, int age, string habitat, string foodType)
        {
            Name = name;
            Age = age;
            Habitat = habitat;
            FoodType = foodType;
        }
        public virtual string GetInfo()
        {
            return $"Name: {Name}, Age: {Age}, Habitat: {Habitat}, Diet: {FoodType}";
        }
    }
    internal class Mammal : Animal
    {
        public bool HasFur { get; set; }
        public Mammal(string name, int age, string habitat, string foodType, bool hasFur) : base(name, age, habitat, foodType)
        {
            HasFur = hasFur;
        }

        public override string GetInfo()
        {
            string furStatus = HasFur ? "Yes" : "No";
            return base.GetInfo() + $", Type: Mammal, Fur: {furStatus}";
        }
        internal class Bird : Animal
        {
            public double WingSpan { get; set; }
            public Bird(string name, int age, string habitat, string foodType, double wingSpan) : base(name, age, habitat, foodType)
            {
                WingSpan = wingSpan;
            }

            public override string GetInfo()
            {
                return base.GetInfo() + $", Type: Bird, Wingspan: {WingSpan} m";
            }
        }
        internal class Fish : Animal
        {
            public string WaterType { get; set; }
            public Fish(string name, int age, string habitat, string foodType, string waterType) : base(name, age, habitat, foodType)
            {
                WaterType = waterType;
            }

            public override string GetInfo()
            {
                return base.GetInfo() + $", Type: Fish, Water: {WaterType}";
            }
        }
        internal class AnimalManager
        {
            private static AnimalManager s_instance;
            private readonly List<Animal> _animals = new List<Animal>();
            private AnimalManager() { }
            public static AnimalManager Instance
            {
                get
                {
                    if (s_instance == null)
                    {
                        s_instance = new AnimalManager();
                    }
                    return s_instance;
                }
            }
            public void AddAnimal(Animal animal)
            {
                if (animal == null)
                {
                    throw new ArgumentNullException(nameof(animal));
                }
                _animals.Add(animal);
                Console.WriteLine($"Animal '{animal.Name}' added successfully!");
            }
            public void DisplayAllAnimals()
            {
                if (_animals.Count == 0)
                {
                    Console.WriteLine("The animal list is empty.");
                    return;
                }

                for (int i = 0; i < _animals.Count; ++i)
                {
                    Console.WriteLine($"{i + 1}. {_animals[i].GetInfo()}");
                }
            }
            public void DisplayAnimalByName(string name)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Name cannot be empty.");
                    return;
                }

                foreach (Animal animal in _animals)
                {
                    if (animal.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(animal.GetInfo());
                        return;
                    }
                }

                Console.WriteLine($"Animal with name '{name}' was not found.");
            }
        }
        internal static class Program
        {
            private static void Main()
            {
                Mammal lion = new Mammal("Leo", 5, "Savanna", "Carnivore", true);
                Bird eagle = new Bird("Aquila", 3, "Mountains", "Carnivore", 2.5);
                Fish goldfish = new Fish("Goldie", 1, "Aquarium", "Herbivore", "Fresh");

                AnimalManager.Instance.AddAnimal(lion);
                AnimalManager.Instance.AddAnimal(eagle);
                AnimalManager.Instance.AddAnimal(goldfish);

                while (true)
                {
                    Console.WriteLine("\n=== MENU ===");
                    Console.WriteLine("1. Display all animals");
                    Console.WriteLine("2. Find animal by name");
                    Console.WriteLine("3. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AnimalManager.Instance.DisplayAllAnimals();
                            break;

                        case "2":
                            Console.Write("Enter the animal's name: ");
                            string name = Console.ReadLine();
                            AnimalManager.Instance.DisplayAnimalByName(name);
                            break;

                        case "3":
                            Console.WriteLine("Goodbye!");
                            return;

                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
            }
        }
    }
}
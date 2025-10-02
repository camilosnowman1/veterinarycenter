using PetsCenter.Interface;

namespace PetsCenter.Models
{
    public class Pet : Animal, IRegistrable
    {
        public string Name { get; set; } = "";
        public string Species { get; set; } = "";
        public int Age { get; set; }
        public string? Breed { get; set; }

        public override string MakeSound()
        {
            return Species.ToLower() switch
            {
                "dog" => "Woof 🐶",
                "cat" => "Meow 🐱",
                "bird" => "Tweet 🐦",
                _ => "Unknown sound"
            };
        }

        public void Register()
        {
            Console.WriteLine($"Registering pet: {Name} ({Species})");
        }
    }
}

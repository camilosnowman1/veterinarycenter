namespace PetsCenter.Models
{
    public class Animal
    {
        public string Name { get; set; } = "";
        public string Species { get; set; } = "";
        public int Age { get; set; }

        public virtual string MakeSound() => "Generic animal sound";
    }
}

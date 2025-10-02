using PetsCenter.Interface;
using PetsCenter.Models;

namespace PetsCenter.Utils
{
    public static class Seed
    {
        public static void LoadData(IRepository<Patient> repo)
        {
            var patient1 = new Patient
            {
                Id = 1,
                OwnerName = "John Doe",
                Phone = "555-1234",
                Address = "123 Elm Street",
                Symptom = "Coughing",
                Pets = new List<Pet>
                {
                    new Pet { Name = "Buddy", Species = "Dog", Age = 3, Breed = "Labrador" }
                }
            };

            var patient2 = new Patient
            {
                Id = 2,
                OwnerName = "Jane Smith",
                Phone = "555-9876",
                Address = "456 Oak Avenue",
                Symptom = "Vomiting",
                Pets = new List<Pet>
                {
                    new Pet { Name = "Mittens", Species = "Cat", Age = 2, Breed = "Siamese" }
                }
            };

            repo.Add(patient1);
            repo.Add(patient2);
        }
    }
}

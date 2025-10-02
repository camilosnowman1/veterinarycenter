using PetsCenter.Models;
using PetsCenter.Services;

namespace PetsCenter.Utils
{
    public class ConsoleUI
    {
        private readonly PatientService _service;

        public ConsoleUI(PatientService service)
        {
            _service = service;
        }

        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== PETS CENTER ===");
                Console.WriteLine("1. Register patient");
                Console.WriteLine("2. List patients");
                Console.WriteLine("3. Exit");
                Console.Write("Select an option: ");

                string? input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        RegisterPatient();
                        break;
                    case "2":
                        ListPatients();
                        break;
                    case "3":
                        exit = true;
                        break;
                }
            }
        }

        private void ListPatients()
        {
            Console.Clear();
            Console.WriteLine("=== List of Patients ===");
            var patients = _service.GetAll();

            foreach (var p in patients)
            {
                Console.WriteLine($"{p.Id}: {p.OwnerName} - {p.Phone}");
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        private void RegisterPatient()
        {
            Console.Clear();
            Console.WriteLine("=== Register New Patient ===");

            Console.Write("Enter patient name: ");
            string name = Console.ReadLine();

            Console.Write("Enter phone number: ");
            string phone = Console.ReadLine();

            Console.Write("Enter patient symptom: ");
            string symptom = Console.ReadLine();

            // Create a new patient object
            var patient = new Patient
            {
                OwnerName = name,
                Phone = phone,
                Symptom = symptom,
                Pets = new List<Pet>()
            };

            Console.Write("How many pets does the patient have? ");
            if (int.TryParse(Console.ReadLine(), out int petCount))
            {
                for (int i = 0; i < petCount; i++)
                {
                    Console.WriteLine($"--- Pet #{i + 1} ---");
                    Console.Write("Enter pet name: ");
                    string petName = Console.ReadLine();

                    Console.Write("Enter pet species (Dog, Cat, etc.): ");
                    string petSpecies = Console.ReadLine();

                    Console.Write("Enter pet breed: ");
                    string petBreed = Console.ReadLine();

                    Console.Write("Enter pet age: ");
                    int.TryParse(Console.ReadLine(), out int petAge);

                    patient.Pets.Add(new Pet
                    {
                        Name = petName,
                        Species = petSpecies,
                        Breed = petBreed,
                        Age = petAge
                    });
                }
            }

            // ✅ Use service instead of _repo
            _service.AddPatient(patient);

            Console.WriteLine("✅ Patient registered successfully!");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

    }

}

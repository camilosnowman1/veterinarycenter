using PetsCenter.Models;
using PetsCenter.Services;

namespace PetsCenter.Utils
{
    public class ConsoleUI
    {
        // 🧠 Dependency Injection: PatientService is provided from outside
        private readonly PatientService _service;

        // 🎯 Constructor
        public ConsoleUI(PatientService service)
        {
            _service = service;
        }

        // 🧭 Entry point for the Console UI
        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                ShowMainMenu();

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
                    default:
                        ShowErrorMessage("Invalid option, please try again.");
                        break;
                }
            }
        }

        #region Menu

        // 🏠 Displays main menu
        private void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=== PETS CENTER ===");
            Console.WriteLine("1. Register patient");
            Console.WriteLine("2. List patients");
            Console.WriteLine("3. Exit");
            Console.WriteLine();
        }

        #endregion

        #region Patient Management

        // 📋 Lists all registered patients
        private void ListPatients()
        {
            Console.Clear();
            Console.WriteLine("=== List of Patients ===\n");

            var patients = _service.GetAll();

            if (!patients.Any())
            {
                Console.WriteLine("⚠️ No patients registered yet.\n");
            }
            else
            {
                foreach (var p in patients)
                {
                    Console.WriteLine($"{p.Id}: {p.OwnerName} - {p.Phone}");

                    // 🔹 Show pet details (polymorphism demonstration)
                    foreach (var pet in p.Pets)
                    {
                        Console.WriteLine($"   🐾 {pet.Name} ({pet.Species}) → {pet.MakeSound()}");
                    }
                    Console.WriteLine();
                }
            }

            Pause();
        }

        // ➕ Registers a new patient and their pets
        private void RegisterPatient()
        {
            Console.Clear();
            Console.WriteLine("=== Register New Patient ===\n");

            Console.Write("Enter patient name: ");
            string? name = Console.ReadLine() ?? "";

            Console.Write("Enter phone number: ");
            string? phone = Console.ReadLine() ?? "";

            Console.Write("Enter patient symptom: ");
            string? symptom = Console.ReadLine() ?? "";

            // 🧱 Create new Patient object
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
                    Console.WriteLine($"\n--- Pet #{i + 1} ---");
                    Console.Write("Enter pet name: ");
                    string petName = Console.ReadLine() ?? "";

                    Console.Write("Enter pet species (Dog, Cat, etc.): ");
                    string petSpecies = Console.ReadLine() ?? "";

                    Console.Write("Enter pet breed: ");
                    string petBreed = Console.ReadLine() ?? "";

                    Console.Write("Enter pet age: ");
                    int.TryParse(Console.ReadLine(), out int petAge);

                    // 🐕 Add pet to list
                    patient.Pets.Add(new Pet
                    {
                        Name = petName,
                        Species = petSpecies,
                        Breed = petBreed,
                        Age = petAge
                    });
                }
            }

            _service.AddPatient(patient);

            ShowSuccessMessage("✅ Patient registered successfully!");
            Pause();
        }

        #endregion

        #region Helpers

        // ⏸ Pause and wait for user input
        private void Pause()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        // ✅ Display success messages
        private void ShowSuccessMessage(string message)
        {
            Console.WriteLine($"\n{message}");
        }

        // ⚠️ Display errors
        private void ShowErrorMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();
            Pause();
        }

        #endregion
    }
}

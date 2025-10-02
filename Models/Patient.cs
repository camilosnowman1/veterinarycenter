    using PetsCenter.Interface;

    namespace PetsCenter.Models
    {
        public class Patient : IEntity, IRegistrable
        {
            public int Id { get; set; }

            // 🔒 Private fields for encapsulation
            private string _ownerName = "";
            private string _phone = "";
            private string _address = "";
            private string _symptom = "";

            // 🔐 Public properties with validation
            public string OwnerName
            {
                get => _ownerName;
                set => _ownerName = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
            }

            public string Phone
            {
                get => _phone;
                set => _phone = value ?? "";
            }

            public string Address
            {
                get => _address;
                set => _address = value ?? "";
            }

            public string Symptom
            {
                get => _symptom;
                set => _symptom = value ?? "";
            }

            // 🐕 A patient can have many pets
            public List<Pet> Pets { get; set; } = new List<Pet>();

            // 📋 Implementation of IRegistrable
            public void Register()
            {
                Console.WriteLine($"Registering patient: {OwnerName} - {Phone}");
            }
        }
    }

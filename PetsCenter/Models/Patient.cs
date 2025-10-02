using PetsCenter.Interface;
using System.Collections.Generic;

namespace PetsCenter.Models
{
    public class Patient : IEntity
    {
        public int Id { get; set; }
        public string OwnerName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Symptom { get; set; } = "";
        public List<Pet> Pets { get; set; } = new List<Pet>();
    }
}

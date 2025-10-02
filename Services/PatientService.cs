using PetsCenter.Interface;
using PetsCenter.Models;
using System.Collections.Generic;

namespace PetsCenter.Services
{
    public class PatientService
    {
        private readonly IRepository<Patient> _repo;

        public PatientService(IRepository<Patient> repo)
        {
            _repo = repo;
        }

        public IEnumerable<Patient> GetAll() => _repo.GetAll();

        public void AddPatient(Patient patient)
        {
            _repo.Add(patient);
        }
    }
}

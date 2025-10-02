using PetsCenter.Interface;
using PetsCenter.Models;
using PetsCenter.Services;
using PetsCenter.Utils;

IRepository<Patient> repo = new InMemoryRepository<Patient>();
Seed.LoadData(repo);

var service = new PatientService(repo);
var ui = new ConsoleUI(service);
ui.Run();

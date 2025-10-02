🏥 PetsCenter

PetsCenter es una aplicación de consola desarrollada en C# (.NET 8.0) que permite la gestión básica de pacientes y sus mascotas en un centro veterinario.
Está diseñada siguiendo buenas prácticas de programación: encapsulación, interfaces, servicios, repositorios genéricos, y principios de reutilización de código.
Además, puede ejecutarse de forma nativa o dentro de un contenedor Docker. 🐳

🚀 Características principales

👨‍⚕️ Registrar pacientes con datos personales (nombre, teléfono, dirección, síntomas).

🐶 Agregar múltiples mascotas por paciente (nombre, especie, edad, raza).

📋 Listar todos los pacientes registrados en memoria.

🧠 Diseño modular y reutilizable con las siguientes capas:

Models: Define las entidades del dominio (Patient, Pet, Animal).

Interface: Contiene las interfaces (IEntity, IRepository, IRegistrable).

Services: Contiene la lógica de negocio (PatientService, InMemoryRepository).

Utils: Provee herramientas y lógica de presentación (ConsoleUI, Seed).

💾 Repositorio en memoria (puede extenderse fácilmente a JSON o base de datos).

🧱 Encapsulación y herencia implementadas en las clases modelo.

🔁 Polimorfismo: la clase Animal tiene un método virtual MakeSound() sobreescrito en Pet.

⚙️ Arquitectura

El proyecto aplica principios de Programación Orientada a Objetos (POO):

Concepto	Implementación
Encapsulación	Campos privados en Patient con propiedades validadas
Herencia	Pet hereda de Animal
Polimorfismo	MakeSound() se sobreescribe en Pet
Interfaces	IEntity, IRepository, IRegistrable
Servicios	PatientService gestiona la lógica del dominio
Repositorio Genérico	InMemoryRepository<T> almacena cualquier entidad que implemente IEntity
📂 Estructura del Proyecto
PetsCenter/
│
├── Interface/
│   ├── IEntity.cs
│   ├── IRepository.cs
│   ├── IRegistrable.cs
│
├── Models/
│   ├── Animal.cs
│   ├── Pet.cs
│   ├── Patient.cs
│
├── Services/
│   ├── InMemoryRepository.cs
│   ├── PatientService.cs
│
├── Utils/
│   ├── ConsoleUI.cs
│   ├── Seed.cs
│
├── Program.cs
├── Dockerfile
├── .dockerignore
└── Readme.md

💻 Ejecución local

1️⃣ Asegúrate de tener instalado .NET 8 SDK
2️⃣ Abre la terminal en la raíz del proyecto
3️⃣ Ejecuta:

dotnet run


📋 Verás el siguiente menú interactivo:

=== PETS CENTER ===
1. Register patient
2. List patients
3. Exit
Select an option:

🐳 Ejecución con Docker

Puedes correr toda la aplicación dentro de un contenedor sin instalar .NET localmente.

🔧 Construir la imagen
docker build -t petscenter .

▶️ Ejecutar el contenedor
docker run -it petscenter


📦 Esto levantará la app de consola dentro del contenedor:

=== PETS CENTER ===
1. Register patient
2. List patients
3. Exit
Select an option:

🧩 Tecnologías utilizadas

💻 C# 12

⚙️ .NET 8.0

📦 Docker

🧱 Arquitectura por capas (Interface, Models, Services, Utils)

🧠 Principios SOLID y buenas prácticas de POO

🌱 Próximas mejoras

💾 Persistencia de datos en JSON o SQLite

🔍 Búsqueda y eliminación de pacientes

📊 Filtros por especie o edad

📤 Exportar reportes a CSV o TXT

👨‍💻 Autor

Camilo Snow
📧 camilosnowman@gmail.com

💼 Proyecto desarrollado con fines educativos y de aprendizaje en buenas prácticas de desarrollo en C# y Docker.
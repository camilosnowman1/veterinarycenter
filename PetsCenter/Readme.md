# 🏥 PetsCenter

**PetsCenter** es una aplicación de consola desarrollada en **C# (.NET 8)** para la gestión básica de pacientes y sus mascotas en un centro veterinario.

---

## 🚀 Características principales

- 📋 Registrar pacientes con sus datos personales.
- 🐶 Agregar una o varias mascotas por paciente.
- 📞 Visualizar la lista completa de pacientes registrados.
- 🧠 Diseño modular con capas separadas:
  - `Models`: Contiene las clases base (`Patient`, `Pet`).
  - `Interface`: Define las interfaces (`IEntity`, `IRepository`).
  - `Services`: Lógica del negocio (registro, listado, filtrado).
  - `Utils`: Lógica de interacción con la consola (`ConsoleUI`).
- 💾 Repositorio en memoria (se puede extender a JSON o base de datos).

---

## 🧱 Estructura del proyecto

PetsCenter/
│
├── Interface/
│ ├── IEntity.cs
│ ├── IRepository.cs
│
├── Models/
│ ├── Patient.cs
│ ├── Pet.cs
│
├── Services/
│ ├── InMemoryRepository.cs
│ ├── PatientService.cs
│
├── Utils/
│ ├── ConsoleUI.cs
│ ├── Seed.cs
│
├── Program.cs
└── Readme.md


---

## ⚙️ Ejecución del programa

1. Clona el repositorio o abre la carpeta en Visual Studio.
2. Asegúrate de tener instalado **.NET 8.0 SDK**.
3. Ejecuta el siguiente comando en la terminal:

```bash
dotnet run

=== PETS CENTER ===
1. Register patient
2. List patients
3. Exit

=== List of Patients ===
1: Camilo - 3015423697
Press any key to return to menu...

🧩 Tecnologías utilizadas

C# 12

.NET 8.0

Visual Studio / Visual Studio Code

Arquitectura modular (Interfaces, Servicios y Utils)
🧠 Próximas mejoras

Guardar datos en JSON o SQLite.

Agregar opción para buscar o eliminar pacientes.

Filtros por especie o edad.

Exportar reportes a archivo de texto o CSV.
👨‍💻 Autor

Camilo Snow
📧 camilosnowman@gmail.com
💼 Proyecto desarrollado con fines educativos.
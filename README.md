# MyBikes — Bike Inventory Management System

A 3-tier desktop application built in C# (.NET WinForms) for managing a bike rental/inventory system. Built as a collaborative academic project to apply object-oriented design principles in a real layered architecture.

> **Note:** This was built as a learning project during a second-semester OOP in C# course. The login screen uses hardcoded demo credentials (`admin` / `123`) intentionally, as authentication security was outside the scope of the assignment — the focus was object-oriented design, layered architecture, and data persistence.

## Architecture

The solution is split into three independent projects, each with a single responsibility:

```
LibMyBikes/        → Business logic layer (domain models, validation, custom exceptions)
LibDataLayer/       → Data persistence layer (file I/O, serialization)
WinFormMyBikes/      → Presentation layer (WinForms UI)
```

This separation of concerns means the business logic and data layer have no dependency on the UI — they could be reused with a different front-end (e.g., a web or console app) with no changes.

## Key Features & Concepts Demonstrated

- **Abstraction & Inheritance** — an abstract `Bike` base class extended by `RoadBike`, `MountainBike`, and `ElectricBike`, each with type-specific attributes and behavior
- **Polymorphism** — overridden methods like `GetMaxSpeed()`, `SpeedUp()`, and `ToString()` behave differently per bike type
- **Interfaces** — `IMovable` defines a contract for movement-related behavior across bike types
- **Custom Exceptions** — `NotInRangeException` and `NotNullException` enforce domain-specific validation rules
- **Input Validation** — a dedicated `Validator` class centralizes range checks, null/empty checks, and digit validation
- **Data Persistence** — bike inventory is saved and restored between sessions using binary serialization
- **Enums for Domain Modeling** — bike type, color, suspension, transmission, and theft alarm options are all strongly typed

## Tech Stack

- C# / .NET Framework
- Windows Forms (WinForms)
- Binary Serialization for data persistence

## Project Structure

| Project | Responsibility |
|---|---|
| `LibMyBikes` | Domain models (`Bike` and subclasses), validation, custom exceptions |
| `LibDataLayer` | Reading/writing serialized bike data to disk |
| `WinFormMyBikes` | Login screen + main form for adding and viewing bikes |

## How to Run

1. Open `WinFormMyBikes/WinFormMyBikes.sln` in Visual Studio
2. Build the solution (this will also build the referenced `LibMyBikes` and `LibDataLayer` projects)
3. Run the `WinFormMyBikes` project
4. Log in with `admin` / `123`

## Authors

Built collaboratively by [Riyaz Badhan](https://github.com/RiyazB-1) and Borui, as a second-semester academic project.

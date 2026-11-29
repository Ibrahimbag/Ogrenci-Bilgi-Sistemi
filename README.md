# Student Information System

A Windows Forms application for managing students, lessons, and student lesson registrations. The project uses Entity Framework 6 to access a SQL Server database and MaterialSkin for interface styling.

## Features

- View, add, edit, and delete student records.
- View, add, edit, and delete lesson records.
- Add and delete student-to-lesson registrations.
- Display students, lessons, and registrations in separate data grids.
- Display lesson semester values as **Güz** or **Bahar**.

## Technology

- C# Windows Forms
- .NET Framework 4.8
- Entity Framework 6.5.2 (Database First / EDMX)
- MaterialSkin 2.2.3.1
- Microsoft SQL Server

## Requirements

- Windows
- Visual Studio with the **.NET Framework 4.8 Developer Pack** and Windows Forms support
- SQL Server (for example, SQL Server Express or LocalDB)
- NuGet package restore enabled

## Getting started

1. Clone or download this repository.
2. Open `Staj_Takip_Sistemi.csproj` in Visual Studio.
3. Restore the NuGet packages.
4. Create or select a SQL Server database whose schema matches `Model1.edmx`.
5. Update the `StudentDBEntities` connection string in `App.config` for your SQL Server instance and database. Change the `data source` and `initial catalog` values as needed; keep the Entity Framework metadata portion of the connection string intact.
6. Build and run the project.

The checked-in connection string refers to a machine-specific SQL Server Express instance. It will normally need to be changed on another computer. The current configuration uses Windows integrated authentication.

## Database model

The Entity Framework model expects the following tables and fields:

| Table | Fields |
| --- | --- |
| `Students` | `StudentID` (identity key), `Name` (required, up to 50 characters), `Surname` (required, up to 50 characters), `Email` (required, up to 150 characters) |
| `Lessons` | `LessonID` (identity key), `Name` (required, up to 50 characters), `Description` (optional, up to 50 characters), `Credit` (integer), `Akts` (integer), `Semester` (Boolean) |
| `LessonRegistrations` | `RegistryID` (identity key), `StudentID` (optional foreign key), `LessonID` (optional foreign key), `RegistrationDate` (required date/time) |

`LessonRegistrations.StudentID` references `Students.StudentID`, and `LessonRegistrations.LessonID` references `Lessons.LessonID`. The application represents `Semester = false` as **Güz** and `Semester = true` as **Bahar**.

The repository contains an Entity Framework model, but no database creation or seed-data script. Create the database tables to match `Model1.edmx` before running the application. If the schema changes, update the EDMX model from the database in Visual Studio rather than editing generated entity files directly.

## Project structure

- `Form1.cs` / `Form1.Designer.cs` — main form and its event handlers/interface.
- `Model1.edmx` — Entity Framework database model.
- `Model1.Context.cs`, `Students.cs`, `Lessons.cs`, `LessonRegistrations.cs` — generated context and entity classes. Avoid making manual changes to these generated files.
- `App.config` — Entity Framework configuration and database connection string.
- `Program.cs` — Windows Forms application entry point.

## Notes

- Student and lesson IDs are database-generated identity values.
- The registration form accepts existing student and lesson IDs. These IDs must refer to records in the database.
- The application requires a reachable SQL Server database to load or save records.

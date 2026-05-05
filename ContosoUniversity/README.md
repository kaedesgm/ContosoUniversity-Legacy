# Contoso University - .NET Framework 4.8.2

> **Notice**: This repository is adapted from
> [Azure-Samples/dotnet-migration-copilot-samples](https://github.com/Azure-Samples/dotnet-migration-copilot-samples)
> (the `ContosoUniversity` folder) for use in the
> **AWS Summit Japan 2026** session ".NET モダナイゼーションの最新方程式"
> (a Japanese replay of re:Invent 2025 MAM343 "Vibe modernize your .NET
> applications using AWS Transform and Kiro").
>
> The code is used as the **Before** state for demonstrating AWS Transform for
> .NET and Kiro. See [SUMMIT_DEMO_NOTES.md](./SUMMIT_DEMO_NOTES.md) for how
> this repository is used in the session.

This project is a ASP.NET MVC 5 targeting .NET Framework 4.8.2.

## Project Overview

### Framework
- ASP.NET MVC 5 (.NET Framework 4.8.2)

### Database Access: Entity Framework
- Entity Framework Core 3.1.32

### Project Structure
```
ContosoUniversity/
├── App_Start/              # Application startup configuration
├── Controllers/            # MVC Controllers
├── Data/                   # Entity Framework context and initializer
├── Models/                 # Data models and view models
├── Views/                  # Razor views
├── Content/                # CSS and other content
├── Scripts/                # JavaScript files
├── Properties/             # Assembly properties
├── Global.asax             # Application global events
├── Web.config              # Configuration file
└── packages.config         # NuGet packages
```

## Database Configuration

The application uses SQL Server LocalDB with the following connection string in `Web.config`:
```xml
  <connectionStrings>
    <add name="DefaultConnection" connectionString="Data Source=(LocalDb)\MSSQLLocalDB;Initial Catalog=ContosoUniversityNoAuthEFCore;Integrated Security=True;MultipleActiveResultSets=True" />
  </connectionStrings>
```

## Running the Application

1. **Prerequisites**:
   - Visual Studio 2019 or later
   - IIS Express
   - SQL Server LocalDB
   - Microsoft Message Queue (MSMQ) Server enabled

2. **Setup**:
   - Open the project in Visual Studio
   - Restore NuGet packages
   - Build the solution
   - Run using IIS Express

## Features

- **Student Management**: CRUD operations for students with pagination and search
- **Course Management**: Manage courses and their assignments to departments
- **Instructor Management**: Handle instructor assignments and office locations
- **Department Management**: Manage departments and their administrators
- **Statistics**: View enrollment statistics by date

## Database Initialization

The application uses Entity Framework Core Code First with a database initializer that:
- Creates the database if it doesn't exist
- Seeds sample data including students, instructors, courses, and departments
- Handles model changes by recreating the database

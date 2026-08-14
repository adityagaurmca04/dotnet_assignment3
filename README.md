# .NET Framework Lab Assignment 3

This repository contains the solutions for the **.NET Framework Lab Assignment 3** of MCA Semester 3. The programs demonstrate core object-oriented programming (OOP) principles and advanced features in C# (using .NET 10.0), including static classes, inheritance, partial classes, records, generics, nested classes, sealed classes, and abstract classes.

---

## 📚 Table of Contents

- [Assignment Questions & Structure](#-assignment-questions--structure)
- [Prerequisites](#-prerequisites)
- [How to Run](#-how-to-run)
- [Project Descriptions](#-project-descriptions)

---

## 📋 Assignment Questions & Structure

The repository is structured into 10 distinct console application projects, each corresponding to an assignment question:

| Project | Description / Topic | Key C# Concepts Demonstrated |
| :--- | :--- | :--- |
| **[program1](./program1)** | Student Utility calculations without object instantiation | `static` class & methods |
| **[program2](./program2)** | Bank Account management (deposit, withdraw, display) | Encapsulation, State Management |
| **[program3](./program3)** | Drawing application with area calculations | `abstract` class, `override` methods |
| **[program4](./program4)** | Employee Payroll calculation | `sealed` class (preventing inheritance) |
| **[program5](./program5)** | Vehicle management dividing properties & operations | `partial` class |
| **[program6](./program6)** | Student record value-based equality comparison | `record` type, equality checking |
| **[program7](./program7)** | Generic Repository for storing and retrieving objects | Generics (`Repository<T>`) |
| **[program8](./program8)** | University with nested Department class | Nested classes |
| **[program9](./program9)** | Non-instantiable and non-inheritable configuration | Static/Sealed class pattern |
| **[program10](./program10)** | Notification hierarchy with Email and specialized sealed channels | Abstract class, inheritance, `sealed` class |

---

## 🛠️ Prerequisites

To run these applications, ensure you have the following installed on your system:
- **[.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)** or newer.
- An IDE/Editor such as **Visual Studio 2022** or **Visual Studio Code** with C# Dev Kit.

---

## 🚀 How to Run

You can run each program using the .NET CLI. Navigate to the root directory and run the following command for any specific project:

```bash
# Navigate to the specific program folder, e.g., program1
cd program1

# Run the project
dotnet run
```

Alternatively, from the workspace root directory:

```bash
dotnet run --project program1/program1.csproj
```

---

## 🔍 Project Descriptions

### 1. Student Utility (`program1`)
- **Objective:** Create a `StudentUtility` class with static methods to calculate percentage, grade, and attendance percentage without needing object creation.

### 2. Bank Account (`program2`)
- **Objective:** Develop a `BankAccount` class storing account number, holder name, and balance, with encapsulated methods for deposits, withdrawals, and printing account statements.

### 3. Drawing Application (`program3`)
- **Objective:** Model a drawing application using an abstract `Shape` class containing an abstract `CalculateArea()` method, implemented differently in derived `Circle` and `Rectangle` classes.

### 4. Employee Payroll (`program4`)
- **Objective:** Implement an `EmployeePayroll` class computing salary, tax, and net salary. The class is marked `sealed` to prevent inheritance.

### 5. Vehicle Management (`program5`)
- **Objective:** Manage vehicle information and operations separately using the `partial` class feature, dividing class properties and methods across two different files.

### 6. Student Records (`program6`)
- **Objective:** Use C# `record` types to model student details (Roll Number, Name, Course, Semester) and demonstrate value-based equality by comparing instances with identical data.

### 7. Generic Repository (`program7`)
- **Objective:** Create a generic `Repository<T>` storing and retrieving objects of any type. Demonstrates it by storing and retrieving both `Student` and `Employee` objects.

### 8. Nested Department (`program8`)
- **Objective:** Define a nested `Department` class inside a `University` class to represent department details (HOD name, faculty count) and show nested class instantiation.

### 9. Application Configuration (`program9`)
- **Objective:** Implement a configuration helper containing database connection info and application settings, ensuring it cannot be instantiated or inherited.

### 10. Notification Channel (`program10`)
- **Objective:** Model an abstract `Notification` class with `SendNotification()`. Derive `EmailNotification` and create a further specialized subclass that is marked `sealed` to prevent further inheritance.

# Employee Management System

A console-based **Employee Management System** built in **C#** using **Object-Oriented Programming principles**. The system allows managing **Full-time, Part-time, and Contract employees** with salary calculation, validation, and listing features.

---

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Getting Started](#getting-started)
- [Usage](#usage)
- [Project Structure](#project-structure)
- [Contributing](#contributing)

---

## Features

- Add **Full-time Employee** (with base salary and bonus)
- Add **Part-time Employee** (with hours worked and hourly rate)
- Add **Contract Employee** (with monthly rate and contract duration)
- Display all employees with their details and calculated salaries
- Input validation for strings, numbers, and department selection
- Console-based menu with easy navigation

---

## Tech Stack

- **Language:** C# (.NET 6 or later)
- **Paradigm:** Object-Oriented Programming (OOP)
- **IDE:** Visual Studio
- **Tools:** Git for version control

---

## Getting Started

### Prerequisites

- .NET 6 SDK or later
- Visual Studio 2022 or later (or any preferred IDE)

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/anaya-upadhyay/InternshipSept25.git
2. Open the project in Visual Studio.
3. Build the solution.
4. Run the project: Press F5 (Debug) or Ctrl + F5 (Run without Debugging).

## Usage

The console menu will display options:

*===== Employee Management System =====*
1. Add Full-time Employee
2. Add Part-time Employee
3. Add Contract Employee
4. Show All Employees
5. Exit


Enter the corresponding number to perform actions.

For each employee, provide the requested input such as:

- Name (letters only)  
- Department (select from menu)  
- Base Salary, Bonus, Hours Worked, Hourly Rate, or Contract Months depending on employee type.

The system validates inputs and shows errors for invalid entries.

Select option `4` to view all employees and their calculated salaries.

---
## Project Structure

```txt
ProjectOops/
│
├─ Enums/
│  └─ Department.cs
│
├─ Interfaces/
│  ├─ IEmployee.cs
│  ├─ IFullTimeEmployee.cs
│  ├─ IPartTimeEmployee.cs
│  ├─ IContractEmployee.cs
│  └─ IEmployeeService.cs
│
├─ Models/
│  ├─ Employee.cs
│  ├─ FullTimeEmployee.cs
│  ├─ PartTimeEmployee.cs
│  └─ ContractEmployee.cs
│
├─ Services/
│  └─ EmployeeService.cs
│
├─ EmployeeIO.cs
├─ InputValidator.cs
└─ Program.cs
```  

- **EmployeeIO.cs** – Handles input and creation of employee objects  
- **InputValidator.cs** – Validates string, integer, decimal, and enum inputs  
- **Services/EmployeeService.cs** – Manages employee list (Add & GetAll)  
- **Models/** – Contains employee classes  
- **Interfaces/** – Defines contracts for employee types and services  

---

## Contributing

Contributions are welcome! To contribute:

1. Fork the repository  
2. Create a new branch (`git checkout -b feature-name`)  
3. Make your changes  
4. Commit your changes (`git commit -m "Add new feature"`)  
5. Push to the branch (`git push origin feature-name`)  
6. Open a Pull Request  

---
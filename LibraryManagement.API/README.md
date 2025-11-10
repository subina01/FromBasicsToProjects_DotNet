# Library Management Web API

A comprehensive RESTful API for managing library resources including books, authors, and publishers. Built with ASP.NET Core and Entity Framework Core, this API provides full CRUD operations with support for complex relationships between entities.

## Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Database Setup](#database-setup)
- [API Documentation](#api-documentation)
  - [Books Endpoints](#books-endpoints)
  - [Authors Endpoints](#authors-endpoints)
  - [Publishers Endpoints](#publishers-endpoints)
- [Project Structure](#project-structure)
- [Data Models](#data-models)

## Features

- **Complete CRUD Operations** for Books, Authors, and Publishers
- **Many-to-Many Relationships** between Books and Authors
- **One-to-Many Relationships** between Publishers and Books
- **Genre Classification** with 15+ predefined categories
- **Inventory Management** with total and available copy tracking
- **Comprehensive DTOs** for data transfer and validation
- **Async/Await Pattern** throughout for optimal performance
- **Entity Framework Core** with Code-First approach
- **SQL Server** database integration
- **RESTful API Design** following best practices

## Technology Stack

- **.NET 8.0** - Latest LTS framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 8.0** - ORM for database operations
- **SQL Server** - Relational database
- **C# 12** - Programming language with nullable reference types
- **Repository Pattern** - Data access abstraction
- **Service Layer Pattern** - Business logic separation

## Architecture

The solution is divided into two projects following clean architecture principles:

**LibraryManagement.API** - Web API project containing controllers and startup configuration
**LibraryAPICode** - Class library containing all business logic, data access, and domain models

```
┌─────────────────────────────────────┐
│     LibraryManagement.API           │
│   ┌─────────────────────────────┐   │
│   │    Controllers Layer        │   │
│   │ (API Endpoints & HTTP)      │   │
│   └─────────────────────────────┘   │
└─────────────────────────────────────┘
                  ↓
┌─────────────────────────────────────┐
│        LibraryAPICode               │
│   ┌─────────────────────────────┐   │
│   │     Services Layer          │   │
│   │  (Business Logic & DTOs)    │   │
│   └─────────────────────────────┘   │
│                 ↓                   │
│   ┌─────────────────────────────┐   │
│   │    Repository Layer         │   │
│   │ (Data Access Abstraction)   │   │
│   └─────────────────────────────┘   │
│                 ↓                   │
│   ┌─────────────────────────────┐   │
│   │    Database Context         │   │
│   │ (EF Core & Models)          │   │
│   └─────────────────────────────┘   │
└─────────────────────────────────────┘
```

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or higher)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [SQL Server Management Studio](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms) (optional)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/anaya-upadhyay/InternshipSept25.git
   cd LibraryManagement.API
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Update connection string**
   
   Open `ApplicationDbContext.cs` and update the connection string in the `OnConfiguring` method:
   ```csharp
   var connectionString = "Server=YOUR_SERVER_NAME;Database=LibraryDatabaseAPI;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";
   ```

### Database Setup

1. **Apply migrations** (Code First Approach)
   ```bash
   Add-Migrations [Migration-Name]
   Update-Database 
   ```

2. **Run the application**
   ```bash
   dotnet run
   ```

   The API will be available at:
   - HTTPS: `https://localhost:7206`
   - HTTP: `http://localhost:5225`

## API Documentation

### Books Endpoints

#### Get All Books
```http
GET /api/books
```

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "bookId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "title": "Sample Book",
      "isbn": "978-3-16-148410-0",
      "edition": "1st Edition",
      "genre": "Fiction",
      "language": "English",
      "publishedYear": 2023,
      "numberOfPages": 350,
      "totalCopies": 10,
      "availableCopies": 7,
      "authors": [...],
      "publisher": {...}
    }
  ]
}
```

#### Get Book by ID
```http
GET /api/books?bookId={guid}
```

#### Create Book
```http
POST /api/books
Content-Type: application/json

{
  "title": "New Book",
  "isbn": "978-3-16-148410-0",
  "edition": "1st Edition",
  "genre": 0,
  "language": "English",
  "publishedYear": 2024,
  "numberOfPages": 300,
  "totalCopies": 5,
  "availableCopies": 5,
  "authorIds": ["guid1", "guid2"],
  "publisherId": "guid"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Book created successfully.",
  "bookId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

#### Update Book
```http
PUT /api/books/{id}
Content-Type: application/json

{
  "title": "Updated Title",
  "availableCopies": 8
}
```

#### Delete Book
```http
DELETE /api/books/{id}
```

### Authors Endpoints

#### Get All Authors
```http
GET /api/authors
```

#### Get Author by ID
```http
GET /api/authors?authorId={guid}
```

#### Create Author
```http
POST /api/authors
Content-Type: application/json

{
  "fullName": "John Doe",
  "biography": "Acclaimed author...",
  "dateOfBirth": "1980-01-01",
  "nationality": "American"
}
```

#### Update Author
```http
PUT /api/authors/{id}
Content-Type: application/json

{
  "fullName": "John A. Doe",
  "nationality": "British"
}
```

#### Delete Author
```http
DELETE /api/authors/{id}
```

### Publishers Endpoints

#### Get All Publishers
```http
GET /api/publishers
```

#### Get Publisher by ID
```http
GET /api/publishers?publisherId={guid}
```

#### Create Publisher
```http
POST /api/publishers
Content-Type: application/json

{
  "name": "Publishing House",
  "address": "123 Main St, New York, NY",
  "website": "https://example.com",
  "email": "contact@example.com"
}
```

#### Update Publisher
```http
PUT /api/publishers/{id}
Content-Type: application/json

{
  "name": "Updated Publishing House",
  "email": "newemail@example.com"
}
```

#### Delete Publisher
```http
DELETE /api/publishers/{id}
```

## Project Structure

The solution consists of two projects:

### LibraryManagement.API (Web API Project)
```
LibraryManagement.API/
├── Controllers/
│   ├── AuthorsController.cs
│   ├── BooksController.cs
│   └── PublishersController.cs
├── Program.cs
└── appsettings.json
```

### LibraryAPICode (Class Library)
```
LibraryAPICode/
├── Database/
│   └── ApplicationDbContext.cs
├── DTOs/
│   ├── AuthorCreateDto.cs
│   ├── AuthorDto.cs
│   ├── AuthorUpdateDto.cs
│   ├── BookCreateDto.cs
│   ├── BookDisplayDto.cs
│   ├── BookUpdateDto.cs
│   ├── PublisherCreateDto.cs
│   ├── PublisherDto.cs
│   └── PublisherUpdateDto.cs
├── Enums/
│   └── Genre.cs
├── Models/
│   ├── Author.cs
│   ├── Book.cs
│   ├── BookAuthor.cs
│   └── Publisher.cs
├── Repository/
│   ├── AuthorRepository.cs
│   ├── BookAuthorRepository.cs
│   ├── BookRepository.cs
│   └── PublisherRepository.cs
└── Services/
    ├── AuthorService.cs
    ├── BookService.cs
    └── PublisherService.cs
```

## Data Models

### Book
- **BookId** (Guid, PK)
- **ISBN** (string)
- **Title** (string)
- **PublishedYear** (int)
- **Edition** (string)
- **Genre** (enum)
- **Language** (string)
- **NumberOfPages** (int)
- **TotalCopies** (int)
- **AvailableCopies** (int)
- **PublisherId** (Guid?, FK)
- **CreatedAt** (DateTime)
- **UpdatedAt** (DateTime)

### Author
- **AuthorId** (Guid, PK)
- **FullName** (string)
- **Biography** (string)
- **DateOfBirth** (DateTime)
- **Nationality** (string)

### Publisher
- **PublisherId** (Guid, PK)
- **Name** (string)
- **Address** (string)
- **Website** (string)
- **Email** (string)

### BookAuthor (Junction Table)
- **BookId** (Guid, PK, FK)
- **AuthorId** (Guid, PK, FK)

## Configuration

### Database Connection

The default connection string is configured in `ApplicationDbContext.cs`:

```csharp
Server=DESKTOP-NP9TQ4B\\SQLEXPRESS;
Database=LibraryDatabaseAPI;
Trusted_Connection=True;
TrustServerCertificate=True;
Encrypt=False;
```

For production, consider using:
- **appsettings.json** for connection strings
- **User Secrets** for development
- **Azure Key Vault** or **Environment Variables** for production

### Genre Enumeration

Available genres:
- Fiction
- NonFiction
- Mystery
- Thriller
- Romance
- Fantasy
- ScienceFiction
- Biography
- History
- Poetry
- SelfHelp
- Children
- Horror
- Adventure
- Drama


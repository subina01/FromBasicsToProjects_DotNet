# Library Management System Project

This project demonstrates a **Library Management System** implemented in C# using **Object-Oriented Programming (OOP)** principles. It is a console-based application built with .NET 8, designed to manage books, members, and library transactions such as borrowing and returning books. The system also handles fines, borrowing limits, and book availability.

---

## OOP Concepts Demonstrated

The project uses the following core **OOP principles**:

### 1. **Encapsulation**

Encapsulation is the practice of bundling data and methods within classes and controlling access to them.

* **Example**:

  * `Book.cs` encapsulates properties like `ISBN`, `Title`, `Author`, `PublicationYear`, `Status`, `BorrowedByMemberId`, `BorrowDate`, and `DueDate`.
  * Methods like `BorrowBook()` and `ReturnBook()` operate on these properties internally.

```csharp
public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public BookStatus Status { get; set; }

    public void BorrowBook(int memberId, int loanDays = 14)
    {
        // Logic to borrow the book
    }

    public void ReturnBook()
    {
        // Logic to return the book
    }

    public bool IsAvailable() => Status == BookStatus.Available;
}
```

### 2. **Abstraction**

Abstraction hides internal implementation details while exposing only necessary functionality.

* **Example**:

  * The `ILibraryService` interface abstracts library operations such as adding/removing books, registering members, and borrowing/returning books.

```csharp
public interface ILibraryService
{
    void AddBook(Book book);
    void RemoveBook(string isbn);
    void RegisterMember(Member member);
    void BorrowBook(int memberId, string isbn);
    void ReturnBook(int memberId, string isbn);
    Book? FindBookByIsbn(string isbn);
    Member? FindMemberById(int memberId);
}
```

### 3. **Inheritance**

Inheritance allows classes to inherit properties and methods from a base class.

* **Example**:

  * `StudentMember` and `FacultyMember` inherit from the abstract `Member` class, sharing common properties (`MemberId`, `Name`, `Email`, `BorrowedBooks`) and methods (`BorrowBook()`, `ReturnBook()`), while implementing specialized behaviors like borrowing limits and fine calculations.

```csharp
public class StudentMember : Member
{
    public override int MaxBooksAllowed => 3;

    public override decimal CalculateFine(DateTime returnDate, DateTime dueDate)
    {
        if (returnDate <= dueDate) return 0;
        int overdueDays = (returnDate - dueDate).Days;
        return overdueDays * 50.00m;
    }
}
```

```csharp
public class FacultyMember : Member
{
    public override int MaxBooksAllowed => 10;
    public int GraceDays { get; set; } = 7;

    public override decimal CalculateFine(DateTime returnDate, DateTime dueDate)
    {
        if (returnDate <= dueDate.AddDays(GraceDays)) return 0;
        int overdueDays = (returnDate - dueDate.AddDays(GraceDays)).Days;
        return overdueDays * 10.00m;
    }
}
```

### 4. **Polymorphism**

Polymorphism enables objects of different types to be treated as a common base type and behave differently.

* **Example**:

  * The `LibraryService` class calls `CalculateFine()` and `CanBorrowBooks()` on members polymorphically, without knowing whether they are `StudentMember` or `FacultyMember`.

```csharp
if (!member.CanBorrowBooks())
    throw new BorrowLimitExceededException(memberId);

decimal fine = member.CalculateFine(returnDate, book.DueDate.Value);
```

### 5. **Interfaces**

Interfaces define contracts that classes must implement.

* **Example**:

  * `IMember` defines member operations like `BorrowBook()`, `ReturnBook()`, `CanBorrowBooks()`, and `CalculateFine()`.
  * Both `StudentMember` and `FacultyMember` implement this interface.

```csharp
public interface IMember
{
    int MemberId { get; }
    string Name { get; }
    string Email { get; }
    int MaxBooksAllowed { get; }
    int BorrowedBooksCount { get; }
    decimal CalculateFine(DateTime returnDate, DateTime dueDate);
    bool CanBorrowBooks();
    void BorrowBook(Book book);
    void ReturnBook(Book book);
}
```

---

## Project Structure

### Enums

* `BookStatus`: Represents `Available`, `Borrowed`, `Reserved`.
* `MemberType`: Represents `Student` or `Faculty`.
* `TransactionType`: Represents `Borrow`, `Return`, or `Fine`.

### Models

* **Book.cs**: Represents a book with properties, status, and borrow/return functionality.
* **Member.cs**: Abstract base class representing a library member.
* **StudentMember.cs** & **FacultyMember.cs**: Derived member types with customized borrowing limits and fine calculations.
* **Transaction.cs**: Records library transactions with properties like `TransactionId`, `MemberId`, `BookISBN`, `Type`, `TransactionDate`, `DueDate`, and `Fine`.

### Interfaces

* **ILibraryService.cs**: Defines library operations like adding/removing books, registering members, borrowing/returning books, and searching books/members.
* **IMember.cs**: Defines member operations like borrowing, returning, checking borrowing eligibility, and fine calculation.

### Services

* **LibraryService.cs**: Implements `ILibraryService`, managing books, members, and transactions.
* **Core Methods**:

  * `AddBook(Book book)`
  * `RemoveBook(string isbn)`
  * `RegisterMember(Member member)`
  * `BorrowBook(int memberId, string isbn)`
  * `ReturnBook(int memberId, string isbn)`
  * `DisplayAllBooks()`
  * `DisplayAllMembers()`
  * `FindBookByIsbn(string isbn)`
  * `FindMemberById(int memberId)`

### Exceptions

* **LibraryException.cs**, **BookNotFoundException.cs**, **BookNotAvailableException.cs**, **BorrowLimitExceededException.cs**, **MemberNotFoundException.cs**, **InvalidDataException.cs**
* Handles validation and runtime errors gracefully.

### UI

* **ConsoleUI.cs**: Provides a console-based menu-driven interface for interacting with the library system.
* **Menu Options**:

  1. Add Book
  2. Remove Book
  3. Register Member
  4. Borrow Book
  5. Return Book
  6. Display All Books
  7. Display All Members
  8. Search Book
  9. Find Member
  10. Exit

### Validators

* **Validator.cs**: Contains methods for input validation:

  * `ReadString()`
  * `FormatName()`
  * `ReadEmail()`
  * `IsValidEmail()`
  * `ReadIsbnFormatOnly()`
  * `ReadIsbnForNewBook()`
  * `ReadIsbnForExistingBook()`
  * `ReadPublicationYear()`
  * `ReadInt()`
  * `ReadEnum<T>()`

---

## Features

* Add, remove, and search books.
* Register library members (Students or Faculty).
* Borrow and return books with automatic due date calculation.
* Calculate fines for late returns with different rules for students and faculty.
* Display all books and members with their current status.
* Handles exceptions like book not found, borrow limit exceeded, and invalid data.

---

## Requirements

* .NET 8 SDK
* C# 10 or later

---

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/anaya-upadhyay/InternshipSept25.git
   ```

2. Open the project in Visual Studio or your preferred IDE.

3. Build and run the project:

   ```bash
   dotnet build
   dotnet run
   ```

---
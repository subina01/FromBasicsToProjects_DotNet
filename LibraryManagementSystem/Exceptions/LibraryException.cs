using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Exceptions;

public class LibraryException : Exception
{
    public LibraryException(string message) : base(message) { }
}
public class BookNotFoundException : LibraryException
{
    public BookNotFoundException(string isbn)
        : base($"Book with ISBN '{isbn}' not found.") { }
}
public class BookNotAvailableException : LibraryException
{
    public BookNotAvailableException(string isbn)
        : base($"Book with ISBN '{isbn}' is not available for borrowing.") { }
}
public class BorrowLimitExceededException : LibraryException
{
    public BorrowLimitExceededException(int memberId)
        : base($"Member {memberId} has reached their borrowing limit.") { }
}
public class MemberNotFoundException : LibraryException
{
    public MemberNotFoundException(int memberId)
        : base($"Member with ID '{memberId}' not found.") { }
}
public class InvalidDataException : LibraryException
{
    public InvalidDataException(string message) : base(message) { }
}



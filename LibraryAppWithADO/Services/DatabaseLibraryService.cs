using LibraryAppWithADO.Enums;
using LibraryAppWithADO.Exceptions;
using LibraryAppWithADO.Interfaces;
using LibraryAppWithADO.Models;
using LibraryAppWithADO.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppWithADO.Services;
public class DatabaseLibraryService : ILibraryService
{
    private readonly string _connectionString;
    private readonly BookRepository _bookRepo;
    private readonly BookCopyRepository _bookCopyRepo;
    private readonly MemberRepository _memberRepo;
    private readonly TransactionRepository _transactionRepo;
    private readonly DisplayService _displayService;

    public DatabaseLibraryService(string connectionString)
    {
        _connectionString = connectionString;
        _bookRepo = new BookRepository(connectionString);
        _bookCopyRepo = new BookCopyRepository();
        _memberRepo = new MemberRepository();
        _transactionRepo = new TransactionRepository();
        _displayService = new DisplayService();
    }

    public async Task AddBookAsync(Book book, int numCopies)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        try
        {
            await _bookRepo.InsertBookAsync(conn, (SqlTransaction)transaction, book);
            await _bookCopyRepo.InsertBookCopiesAsync(conn, (SqlTransaction)transaction, book.ISBN, numCopies);
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Console.WriteLine(ex.Message);
        }
    }

    public async Task RemoveBookAsync(string isbn)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var borrowedCount = await _bookCopyRepo.GetBorrowedCopiesCountAsync(conn, isbn);

        if (borrowedCount > 0)
        {
            throw new InvalidOperationException("Cannot delete the book because some copies are currently borrowed.");
        }

        await _bookRepo.DeleteBookAsync(conn, isbn);
    }

    public async Task RegisterMemberAsync(Member member)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        try
        {
            await _memberRepo.InsertMemberAsync(conn, member);
        }
        catch (SqlException)
        {
            throw new Exceptions.InvalidDataException($"Error Occured during registration Process.");
        }
    }

    public async Task BorrowBookAsync(string email, string isbn)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        try
        {
            var memberData = await _memberRepo.GetMemberByEmailAsync(conn, (SqlTransaction)transaction, email);
            if (!memberData.HasValue)
                throw new MemberNotFoundException(email);

            var (memberId, memberType) = memberData.Value;

            int maxBooksAllowed = memberType == MemberType.Student ? 3 : 10;
            int currentBorrowedCount = await _transactionRepo.GetBorrowedBooksCountAsync(conn, (SqlTransaction)transaction, memberId);

            if (currentBorrowedCount >= maxBooksAllowed)
                throw new BorrowLimitExceededException(email);

            var copyId = await _bookCopyRepo.GetAvailableCopyIdAsync(conn, (SqlTransaction)transaction, isbn);
            if (!copyId.HasValue)
                throw new BookNotAvailableException(isbn);

            await _bookCopyRepo.UpdateCopyStatusAsync(conn, (SqlTransaction)transaction, copyId.Value, BookStatus.Borrowed);

            DateTime dueDate = memberType == MemberType.Student ? DateTime.Now.AddDays(7) : DateTime.Now.AddDays(30);
            await _transactionRepo.InsertBorrowTransactionAsync(conn, (SqlTransaction)transaction, memberId, isbn, copyId.Value, dueDate);

            string title = await _bookRepo.GetBookTitleAsync(conn, (SqlTransaction)transaction, isbn);

            await transaction.CommitAsync();
            _displayService.DisplayBorrowSuccess(isbn, title, copyId.Value, dueDate);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Console.WriteLine(ex.Message);
        }
    }

    public async Task ReturnBookAsync(string email, string isbn)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        try
        {
            var memberData = await _memberRepo.GetMemberByEmailAsync(conn, (SqlTransaction)transaction, email);
            if (!memberData.HasValue)
                throw new MemberNotFoundException(email);

            var memberId = memberData.Value.MemberId;

            var copyId = await _transactionRepo.GetBorrowedCopyIdAsync(conn, (SqlTransaction)transaction, memberId, isbn);
            if (!copyId.HasValue)
                throw new Exceptions.InvalidDataException($"No borrowed copy found for ISBN '{isbn}'.");

            await _bookCopyRepo.UpdateCopyStatusAsync(conn, (SqlTransaction)transaction, copyId.Value, BookStatus.Available);
            await _transactionRepo.InsertReturnTransactionAsync(conn, (SqlTransaction)transaction, memberId, isbn);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<Book?> FindBookByIsbnAsync(string isbn)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var book = await _bookRepo.GetBookByIsbnAsync(conn, isbn);
        if (book == null)
            return null;

        var (total, available, borrowed) = await _bookCopyRepo.GetCopyStatisticsAsync(conn, isbn);
        _displayService.DisplayBookDetails(book.ISBN, book.Title, book.Author, book.PublicationYear, total, available, borrowed);

        if (available > 0)
        {
            var availableCopyIds = await _bookCopyRepo.GetAvailableCopyIdsAsync(conn, isbn);
            _displayService.DisplayAvailableCopies(availableCopyIds);
        }

        return book;
    }

    public async Task<Member?> FindMemberByEmailAsync(string email)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var memberDetails = await _memberRepo.GetMemberDetailsByEmailAsync(conn, email);
        if (!memberDetails.HasValue)
            return null;

        var (memberId, name, memberEmail, type) = memberDetails.Value;

        int borrowedCount = await _transactionRepo.GetBorrowedBooksCountAsync(conn, null, memberId);

        Member member = type == MemberType.Student
            ? new StudentMember(name, memberEmail)
            : new FacultyMember(name, memberEmail);

        _displayService.DisplayMemberDetails(memberId, name, memberEmail, type.ToString(), borrowedCount, member.MaxBooksAllowed);

        var borrowedBooks = await _transactionRepo.GetBorrowedBooksForMemberAsync(conn, memberId);
        _displayService.DisplayBorrowedBooks(borrowedBooks);

        return member;
    }

    public async Task DisplayAllBooksAsync()
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var books = await _bookRepo.GetAllBooksAsync(conn);

        _displayService.DisplayAllBooks(books);
    }

    public async Task DisplayAllMembersAsync()
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var members = new List<(Guid, string, string, string, List<(Guid, string, string, DateTime)>)>();

        var memberList = await _memberRepo.GetAllMembersAsync(conn);

        foreach (var member in memberList)
        {
            var borrowedBooks = await _transactionRepo.GetBorrowedBooksForMemberAsync(conn, member.MemberId);

            members.Add((
                member.MemberId,
                member.Name,
                member.Email,
                member.Type.ToString(),
                borrowedBooks
            ));
        }

        _displayService.DisplayAllMembers(members);
    }
}
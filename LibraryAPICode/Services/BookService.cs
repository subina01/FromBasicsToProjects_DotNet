using LibraryAPICode.DTOs;
using LibraryAPICode.Models;
using LibraryAPICode.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.Services;

public class BookService
{
    private readonly BookRepository _bookRepo;
    private readonly AuthorRepository _authorRepo;
    private readonly PublisherRepository _publisherRepo;
    private readonly BookAuthorRepository _bookAuthorRepo;

    public BookService(BookRepository bookRepo, AuthorRepository authorRepo,
                       PublisherRepository publisherRepo, BookAuthorRepository bookAuthorRepo)
    {
        _bookRepo = bookRepo;
        _authorRepo = authorRepo;
        _publisherRepo = publisherRepo;
        _bookAuthorRepo = bookAuthorRepo;
    }

    public async Task<List<BookDisplayDto>> GetAllBooksAsync()
    {
        var books = await _bookRepo.GetAllBooksAsync();
        return books.Select(b => new BookDisplayDto
        {
            BookId = b.BookId,
            Title = b.Title,
            ISBN = b.ISBN,
            Edition = b.Edition,
            Genre = b.Genre.ToString(),
            Language = b.Language,
            PublishedYear = b.PublishedYear,
            NumberOfPages = b.NumberOfPages,
            TotalCopies = b.TotalCopies,
            AvailableCopies = b.AvailableCopies,
            Publisher = b.Publisher != null ? new PublisherDto
            {
                PublisherId = b.Publisher.PublisherId,
                Name = b.Publisher.Name,
                Address = b.Publisher.Address,
                Website = b.Publisher.Website,
                Email = b.Publisher.Email,
            } : null,
            Authors = b.BookAuthors.Select(ba => new AuthorDto
            {
                AuthorId = ba.AuthorId,
                FullName = ba.Author.FullName,
                Biography = ba.Author.Biography,
                DateOfBirth = ba.Author.DateOfBirth,
                Nationality = ba.Author.Nationality
            }).ToList()
        }).ToList();
    }

    public async Task<BookDisplayDto?> GetBookByIdAsync(Guid bookId)
    {
        var book = await _bookRepo.GetBookByIdAsync(bookId);
        if (book == null) return null;

        return new BookDisplayDto
        {
            BookId = book.BookId,
            Title = book.Title,
            ISBN = book.ISBN,
            Edition = book.Edition,
            Genre = book.Genre.ToString(),
            Language = book.Language,
            PublishedYear = book.PublishedYear,
            NumberOfPages = book.NumberOfPages,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            Publisher = book.Publisher != null ? new PublisherDto
            {
                PublisherId = book.Publisher.PublisherId,
                Name = book.Publisher.Name,
                Address = book.Publisher.Address,
                Website = book.Publisher.Website,
                Email = book.Publisher.Email,
            } : null,
            Authors = book.BookAuthors.Select(ba => new AuthorDto
            {
                AuthorId = ba.AuthorId,
                FullName = ba.Author.FullName,
                Biography = ba.Author.Biography,
                DateOfBirth = ba.Author.DateOfBirth,
                Nationality = ba.Author.Nationality
            }).ToList()
        };
    }

    public async Task<Guid> AddBookAsync(BookCreateDto dto)
    {
        var book = new Book
        {
            BookId = Guid.NewGuid(),
            Title = dto.Title,
            ISBN = dto.ISBN,
            Edition = dto.Edition,
            Genre = dto.Genre,
            Language = dto.Language,
            PublishedYear = dto.PublishedYear,
            NumberOfPages = dto.NumberOfPages,
            TotalCopies = dto.TotalCopies,
            AvailableCopies = dto.AvailableCopies,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        if (dto.PublisherId.HasValue)
            book.PublisherId = dto.PublisherId.Value;

        await _bookRepo.AddBookAsync(book);

        foreach (var authorId in dto.AuthorIds)
        {
            await _bookAuthorRepo.AddLinkAsync(book.BookId, authorId);
        }

        return book.BookId;
    }

    public async Task UpdateBookAsync(Guid bookId, BookUpdateDto dto)
    {
        var book = await _bookRepo.GetBookByIdAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");

        if (!string.IsNullOrWhiteSpace(dto.Title))
            book.Title = dto.Title;

        if (!string.IsNullOrWhiteSpace(dto.ISBN))
            book.ISBN = dto.ISBN;

        if (!string.IsNullOrWhiteSpace(dto.Edition))
            book.Edition = dto.Edition;

        if (dto.Genre.HasValue)
            book.Genre = dto.Genre.Value;

        if (!string.IsNullOrWhiteSpace(dto.Language))
            book.Language = dto.Language;

        if (dto.PublishedYear.HasValue)
            book.PublishedYear = dto.PublishedYear.Value;

        if (dto.NumberOfPages.HasValue)
            book.NumberOfPages = dto.NumberOfPages.Value;

        if (dto.TotalCopies.HasValue)
            book.TotalCopies = dto.TotalCopies.Value;

        if (dto.AvailableCopies.HasValue)
            book.AvailableCopies = dto.AvailableCopies.Value;

        if (dto.PublisherId.HasValue)
            book.PublisherId = dto.PublisherId.Value;

        if (dto.AuthorIds != null)
        {
            var existingAuthors = await _bookAuthorRepo.GetAuthorsForBookAsync(bookId);
            foreach (var author in existingAuthors)
                await _bookAuthorRepo.RemoveLinkAsync(bookId, author.AuthorId);

            foreach (var authorId in dto.AuthorIds)
                await _bookAuthorRepo.AddLinkAsync(bookId, authorId);
        }

        book.UpdatedAt = DateTime.UtcNow;
        await _bookRepo.UpdateBookAsync(book);
    }

    public async Task DeleteBookAsync(Guid bookId) => await _bookRepo.DeleteBookAsync(bookId);
}


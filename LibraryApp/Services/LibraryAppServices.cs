using LibraryApp.Data;
using LibraryApp.dto;
using LibraryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Services;

public class BookService
{
    private readonly AuthorRepository _authorRepo = new();
    private readonly PublisherRepository _publisherRepo = new();
    private readonly BookRepository _bookRepo = new();

    public void AddNewBook(
        string authorName, string bio, DateTime dob, string nationality,
        string pubName, string pubAddress, string website, string email,
        string isbn, string title, int year, string edition, string genre, 
        string language, int pages, int totalCopies, int availableCopies)
    {
        var author = new Author
        {
            FullName = authorName,
            Biography = bio,
            DateOfBirth = dob,
            Nationality = nationality
        };

        var publisher = new Publisher
        {
            Name = string.IsNullOrWhiteSpace(pubName) ? "N/A" : pubName,
            Address = string.IsNullOrWhiteSpace(pubAddress) ? "N/A" : pubAddress,
            Website = string.IsNullOrWhiteSpace(website) ? "N/A" : website,
            Email = string.IsNullOrWhiteSpace(email) ? "N/A" : email
        };

        Guid authorId = _authorRepo.InsertAuthor(author);
        Guid publisherId = _publisherRepo.InsertPublisher(publisher);

        var book = new Book
        {
            ISBN = isbn,
            Title = title,
            PublishedYear = year,
            Edition = edition,
            Genre = genre,
            Language = language,
            NumberOfPages = pages,
            TotalCopies = totalCopies,
            AvailableCopies = availableCopies,
            AuthorId = authorId,       
            PublisherId = publisherId, 
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _bookRepo.InsertBook(book);
    }
    public List<BookDisplay> GetAllBooks()
    {
        return _bookRepo.GetAllBooksWithAuthorsAndPublishers();
    }

    internal void DeleteBook(Guid bookId)
    {
        _bookRepo.DeleteBook(bookId);
    }

    internal Book GetBookById(Guid bookId)
    {
        return (Book)_bookRepo.GetBookById(bookId)!;
    }

    public void UpdateBook( Guid bookId, string authorName, string bio, DateTime dob, string nationality,
                              string pubName, string pubAddress, string website, string email, string isbn,string title,
                            int year, string edition, string genre, string language, int pages, int totalCopies, int availableCopies)
    {
        var existingBook = _bookRepo.GetBookById(bookId);
        if (existingBook == null)
            throw new Exception($"Book with ID '{bookId}' not found.");

        var author = _authorRepo.GetAuthorById(existingBook.AuthorId);
        if (author != null)
        {
            author.FullName = authorName;
            author.Biography = bio;
            author.DateOfBirth = dob;
            author.Nationality = nationality;
            _authorRepo.UpdateAuthor(author);
        }

        var publisher = _publisherRepo.GetPublisherById(existingBook.PublisherId);
        if (publisher != null)
        {
            publisher.Name = string.IsNullOrWhiteSpace(pubName) ? "N/A" : pubName;
            publisher.Address = string.IsNullOrWhiteSpace(pubAddress) ? "N/A" : pubAddress;
            publisher.Website = string.IsNullOrWhiteSpace(website) ? "N/A" : website;
            publisher.Email = string.IsNullOrWhiteSpace(email) ? "N/A" : email;
            _publisherRepo.UpdatePublisher(publisher);
        }

        existingBook.ISBN = isbn;
        existingBook.Title = title;
        existingBook.PublishedYear = year;
        existingBook.Edition = edition;
        existingBook.Genre = genre;
        existingBook.Language = language;
        existingBook.NumberOfPages = pages;
        existingBook.TotalCopies = totalCopies;
        existingBook.AvailableCopies = availableCopies;
        existingBook.UpdatedAt = DateTime.Now;

        _bookRepo.UpdateBook(existingBook);
    }
}

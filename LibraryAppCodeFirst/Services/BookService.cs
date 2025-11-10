using LibraryAppCodeFirst.Dtos;
using LibraryAppCodeFirst.Models;
using LibraryAppCodeFirst.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppCodeFirst.Services;

public class BookService
{
    private readonly BookRepository _bookRepo;
    private readonly AuthorRepository _authorRepo;
    private readonly PublisherRepository _publisherRepo;

    public BookService(BookRepository bookRepo, AuthorRepository authorRepo, PublisherRepository publisherRepo)
    {
        _bookRepo = bookRepo;
        _authorRepo = authorRepo;
        _publisherRepo = publisherRepo;
    }

    public async Task<List<BookDisplayDto>> GetAllBooksAsync()
    {
        return await _bookRepo.GetAllBooksAsync();
    }

    public async Task<Book?> GetBookByIdAsync(Guid bookId)
    {
        return await _bookRepo.GetBookByIdAsync(bookId);
    }

    public async Task AddNewBookAsync(Book book, Author author, Publisher publisher)
    {
        var addedAuthor = await _authorRepo.AddAuthorAsync(author);
        var addedPublisher = await _publisherRepo.AddPublisherAsync(publisher);

        book.AuthorId = addedAuthor.AuthorId;
        book.PublisherId = addedPublisher.PublisherId;

        await _bookRepo.AddBookAsync(book);
    }

    public async Task UpdateBookAsync(Book book, Author author, Publisher publisher)
    {
        await _bookRepo.UpdateBookAsync(book, author, publisher);

    }

    public async Task DeleteBookAsync(Guid bookId)
    {
        await _bookRepo.DeleteBookAsync(bookId);
    }
}
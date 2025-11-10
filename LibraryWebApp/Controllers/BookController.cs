using AutoMapper;
using LibraryWebApp.Models;
using LibraryWebCode.Dtos;
using LibraryWebCode.enums;
using LibraryWebCode.Helpers;
using LibraryWebCode.Models;
using LibraryWebCode.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryWebApp.Controllers;

public class BookController : Controller
{
    private readonly BookService _bookService;
    private readonly IMapper _mapper;

    public BookController(BookService bookService, IMapper mapper)
    {
        _bookService = bookService;
        _mapper = mapper;
    }
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null)
            return NotFound();

        var book = await _bookService.GetBookByIdAsync(id.Value);
        if (book == null)
            return NotFound();

        var details = _mapper.Map<BookDisplayDto>(book);
        return Json(details);
    }

    public IActionResult Create()
    {
        ViewData["IsEdit"] = false;
        ViewBag.Genres = EnumHelper.ToSelectList<Genre>();
        return View("Create", new BookCreateViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(BookCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Genres = EnumHelper.ToSelectList<Genre>();
            return View(model);
        }

        try
        {
            var book = _mapper.Map<Book>(model);
            var author = _mapper.Map<Author>(model);
            var publisher = _mapper.Map<Publisher>(model);
            book.BookId = Guid.NewGuid();
            book.CreatedAt = DateTime.UtcNow;
            book.UpdatedAt = DateTime.UtcNow;

            author.AuthorId = Guid.NewGuid();
            publisher.PublisherId = Guid.NewGuid();

            await _bookService.AddNewBookAsync(book, author, publisher);
            TempData["SuccessMessage"] = "Book added successfully!";
            return RedirectToAction("Index", "Home"); ;
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error Adding book: {ex.Message}";
            ViewBag.Genres = EnumHelper.ToSelectList<Genre>();
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null)
            return NotFound();

        var book = await _bookService.GetBookByIdAsync(id.Value);
        if (book == null)
            return NotFound();

        var model = _mapper.Map<BookCreateViewModel>(book);

        ViewData["IsEdit"] = true;
        ViewBag.Genres = EnumHelper.ToSelectList<Genre>();

        return View("Create", model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, BookCreateViewModel model)
    {
        if (id != model.BookId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var existingBook = await _bookService.GetBookByIdAsync(id);
            if (existingBook == null)
            {
                return NotFound();
            }

            var book = _mapper.Map<Book>(model);
            var author = _mapper.Map<Author>(model);
            var publisher = _mapper.Map<Publisher>(model);

            book.BookId = existingBook.BookId;
            book.AuthorId = existingBook.AuthorId;
            book.PublisherId = existingBook.PublisherId;
            book.CreatedAt = existingBook.CreatedAt;
            book.UpdatedAt = DateTime.UtcNow;

            author.AuthorId = existingBook.AuthorId;
            publisher.PublisherId = existingBook.PublisherId;

            await _bookService.UpdateBookAsync(book, author, publisher);

            TempData["SuccessMessage"] = "Book updated successfully!";
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error Updating book: {ex.Message}";
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null)
            return NotFound();

        var book = await _bookService.GetBookByIdAsync(id.Value);
        if (book == null)
            return NotFound();

        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _bookService.DeleteBookAsync(id);
            TempData["SuccessMessage"] = "Book deleted successfully!";
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error deleting book: {ex.Message}";
            return RedirectToAction("Index", "Home");
        }
    }
}
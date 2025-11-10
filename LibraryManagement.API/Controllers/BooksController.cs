using LibraryAPICode.DTOs;
using LibraryAPICode.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Method to get all books or a specific book by ID
    /// </summary>
    /// <param name="bookId">Id of that specific book.</param>
    /// <returns>Returns specific book if id is provided, otherwise returns all books.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAllBooks([FromQuery] Guid? bookId = null)
    {
        try
        {
            if (bookId.HasValue)
            {
                var book = await _bookService.GetBookByIdAsync(bookId.Value);
                if (book == null)
                    return NotFound(new { message = "Book not found." });

                return Ok(new { data = book });
            }
            else
            {
                var books = await _bookService.GetAllBooksAsync();
                return Ok(new { data = books });
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while retrieving books.",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Method to create a new book
    /// </summary>
    /// <param name="dto"></param>
    /// <returns>Returns Id of new book created.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateBook([FromBody] BookCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newBookId = await _bookService.AddBookAsync(dto);
            var book = await _bookService.GetBookByIdAsync(newBookId);
            return Ok(new
            {
                message = "Book created successfully.",
                Book = book
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the book.", error = ex.Message });
        }
    }

    /// <summary>
    /// Method to update an existing book
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dto"></param>
    /// <returns> Returns Updation Success message.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(Guid id, [FromBody] BookUpdateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _bookService.UpdateBookAsync(id, dto);
            return Ok(new { message = "Book updated successfully." });
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("not found"))
                return NotFound(new { message = ex.Message });

            return StatusCode(500, new { message = "An error occurred while updating the book.", error = ex.Message });
        }
    }

    /// <summary>
    /// Method to delete a book
    /// </summary>
    /// <param name="id"></param>
    /// <returns>Returns Deletion Success Message.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(Guid id)
    {
        try
        {
            await _bookService.DeleteBookAsync(id);
            return Ok(new { message = "Book deleted successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the book.", error = ex.Message });
        }
    }
}

using LibraryAPICode.DTOs;
using LibraryAPICode.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly AuthorService _authorService;

    public AuthorsController(AuthorService authorService)
    {
        _authorService = authorService;
    }

    /// <summary>
    /// Method to get all authors or a specific author by ID
    /// </summary>
    /// <param name="authorId"></param>
    /// <returns>All specific author if Id is provided, otherwise returns all authors. </returns>
    [HttpGet]
    public async Task<IActionResult> GetAuthors([FromQuery] Guid? authorId = null)
    {
        try
        {
            if (authorId.HasValue)
            {
                var author = await _authorService.GetAuthorByIdAsync(authorId.Value);
                if (author == null)
                    return NotFound(new { message = "Author not found." });

                return Ok(author);
            }
            else
            {
                var authors = await _authorService.GetAllAuthorsAsync();
                return Ok(authors);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while retrieving authors.",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Method to create a new author
    /// </summary>
    /// <param name="dto"></param>
    /// <returns>Returns data of new author created.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateAuthor([FromBody] AuthorCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var author = await _authorService.AddAuthorAsync(dto);
            return Ok(new
            {
                message = "Author created successfully",
                data = author
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the author.", error = ex.Message });
        }
    }

    /// <summary>
    /// Method to update an existing author
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dto"></param>
    /// <returns>Returns Updation success message.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthor(Guid id, [FromBody] AuthorUpdateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _authorService.UpdateAuthorAsync(id, dto);
            return Ok(new
            {
                message = "Author updated successfully"
            });
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("not found"))
                return NotFound(new { message = ex.Message });

            return StatusCode(500, new { message = "An error occurred while updating the author.", error = ex.Message });
        }
    }

    /// <summary>
    /// Method to delete an author
    /// </summary>
    /// <param name="id"></param>
    /// <returns> Returns Deletion sucess Message.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(Guid id)
    {
        try
        {
            await _authorService.DeleteAuthorAsync(id);
            return Ok(new
            {
                message = "Author deleted successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the author.", error = ex.Message });
        }
    }
}

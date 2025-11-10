using LibraryAPICode.DTOs;
using LibraryAPICode.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublishersController : ControllerBase
{
    private readonly PublisherService _publisherService;

    public PublishersController(PublisherService publisherService)
    {
        _publisherService = publisherService;
    }

    /// <summary>
    /// Method to get all publishers or a specific publisher by ID
    /// </summary>
    /// <param name="publisherId">Id of that specific publisher.</param>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetPublishers([FromQuery] Guid? publisherId = null)
    {
        try
        {
            if (publisherId.HasValue)
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(publisherId.Value);
                if (publisher == null)
                    return NotFound(new { message = "Publisher not found." });

                return Ok(publisher);
            }
            else
            {
                var publishers = await _publisherService.GetAllPublishersAsync();
                return Ok(publishers);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while retrieving publishers.",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Method to create a new publisher
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreatePublisher([FromBody] PublisherCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var publisher = await _publisherService.AddPublisherAsync(dto);
            return Ok(new
            {
                message = "Publisher created successfully",
                data = publisher
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the publisher.", error = ex.Message });
        }
    }

    /// <summary>
    /// Method to update an existing publisher
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePublisher(Guid id, [FromBody] PublisherUpdateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _publisherService.UpdatePublisherAsync(id, dto);
            return Ok(new
            {
                message = "Publisher updated successfully"
            });
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("not found"))
                return NotFound(new { message = ex.Message });

            return StatusCode(500, new { message = "An error occurred while updating the publisher.", error = ex.Message });
        }
    }
    /// <summary>
    /// Method to delete a publisher
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePublisher(Guid id)
    {
        try
        {
            await _publisherService.DeletePublisherAsync(id);
            return Ok(new
            {
                message = "Publisher deleted successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the publisher.", error = ex.Message });
        }
    }
}
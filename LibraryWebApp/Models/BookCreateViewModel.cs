using LibraryWebCode.enums;
using System.ComponentModel.DataAnnotations;

namespace LibraryWebApp.Models;

public class BookCreateViewModel
{
    public Guid? BookId { get; set; }

    [Required(ErrorMessage = "ISBN is required")]
    [StringLength(13, MinimumLength = 10, ErrorMessage = "ISBN must be between 10 and 13 characters")]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required")]
    [StringLength(255, ErrorMessage = "Title cannot exceed 255 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "PublishedYear is required")]
    [Range(1450, 2100, ErrorMessage = "Year must be between 1450 and 2100")]
    public int? PublishedYear { get; set; }

    [Required(ErrorMessage = "Edition is required")]
    [StringLength(50, ErrorMessage = "Edition cannot exceed 50 characters")]
    public string? Edition { get; set; }

    [Required(ErrorMessage = "Genre is required")]
    public string? Genre { get; set; }

    [Required(ErrorMessage = "Language is required")]
    [RegularExpression(@"^[a-z]{2}$", ErrorMessage = "Language must be a 2-letter lowercase code")]
    public string Language { get; set; } = string.Empty;

    [Required(ErrorMessage = "NumberOfPages is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Number of pages must be positive")]
    public int? NumberOfPages { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Total copies cannot be negative")]
    public int TotalCopies { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Available copies cannot be negative")]
    public int AvailableCopies { get; set; }

    [Required(ErrorMessage = "AuthorFullName  is required")]
    public string AuthorFullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "AuthorBiography is required")]
    public string? AuthorBiography { get; set; }

    [Required(ErrorMessage = "AuthorDateOfBirth is required")]
    public DateTime? AuthorDateOfBirth { get; set; }

    [Required(ErrorMessage = "AuthorNationality is required")]
    public string? AuthorNationality { get; set; }

    [Required(ErrorMessage = "PublisherName is required")]
    public string? PublisherName { get; set; }

    [Required(ErrorMessage = "PublisherAddress is required")]
    public string? PublisherAddress { get; set; }

    [Required(ErrorMessage = "PublisherWebsite is required")]
    public string? PublisherWebsite { get; set; }

    [Required(ErrorMessage = "PublisherContactEmail is required")]
    public string? PublisherContactEmail { get; set; }
}

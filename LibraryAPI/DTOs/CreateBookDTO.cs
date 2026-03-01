using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs;

public class CreateBookDTO
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN is required")]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required]
    public DateTime PublishedDate { get; set; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative")]
    public decimal Price { get; set; }

    [Required]
    public int CategoryID { get; set; }

    public List<int> AuthorIDs { get; set; } = new();
}

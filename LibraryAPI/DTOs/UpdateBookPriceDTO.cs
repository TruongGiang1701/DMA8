using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs;

public class UpdateBookPriceDTO
{
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative")]
    public decimal Price { get; set; }
}

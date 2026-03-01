namespace LibraryAPI.DTOs;

/// <summary>
/// DTO chi tiết sách kèm thông tin thể loại và các tác giả
/// </summary>
public class BookDetailDTO
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public decimal Price { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<string> AuthorNames { get; set; } = new();
}

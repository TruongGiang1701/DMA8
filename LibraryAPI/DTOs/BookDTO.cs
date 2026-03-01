namespace LibraryAPI.DTOs;

/// <summary>
/// DTO trả về cho Client - không lộ ID hệ thống, tránh Circular Reference
/// Chỉ chứa: Title, CategoryName và danh sách tên các Author
/// </summary>
public class BookDTO
{
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public List<string> AuthorNames { get; set; } = new();
}

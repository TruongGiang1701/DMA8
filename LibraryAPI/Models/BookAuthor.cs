namespace LibraryAPI.Models;

/// <summary>
/// Bảng trung gian kết nối Book và Author (Many-to-Many)
/// Một cuốn sách có thể có nhiều tác giả và ngược lại
/// </summary>
public class BookAuthor
{
    public int BookID { get; set; }
    public Book Book { get; set; } = null!;

    public int AuthorID { get; set; }
    public Author Author { get; set; } = null!;
}

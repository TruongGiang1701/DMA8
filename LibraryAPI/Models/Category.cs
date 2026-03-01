namespace LibraryAPI.Models;

public class Category
{
    public int CategoryID { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    // Navigation property - 1-N with Book
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

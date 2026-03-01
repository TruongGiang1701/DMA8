namespace LibraryAPI.Models;

public class Book
{
    public int BookID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public decimal Price { get; set; }

    // Foreign key - 1-N with Category
    public int CategoryID { get; set; }
    public Category Category { get; set; } = null!;

    // Navigation property - Many-to-Many with Author
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}

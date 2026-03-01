namespace LibraryAPI.Models;

public class Author
{
    public int AuthorID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Biography { get; set; }

    // Navigation property - Many-to-Many with Book
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}

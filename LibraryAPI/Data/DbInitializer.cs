using LibraryAPI.Models;

namespace LibraryAPI.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(LibraryDbContext context)
    {
        if (context.Categories.Any())
            return;

        var categories = new[]
        {
            new Category { CategoryName = "Fiction" },
            new Category { CategoryName = "Non-Fiction" },
            new Category { CategoryName = "Technology" }
        };
        context.Categories.AddRange(categories);

        var authors = new[]
        {
            new Author { FullName = "Nguyen Van A", Biography = "Vietnamese author" },
            new Author { FullName = "Tran Thi B", Biography = "Vietnamese writer" }
        };
        context.Authors.AddRange(authors);

        await context.SaveChangesAsync();
    }
}

using LibraryAPI.Models;

namespace LibraryAPI.Repositories;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId);
    Task<IEnumerable<Book>> GetBooksWithFilterAsync(decimal? minPrice, decimal? maxPrice);
    Task<Book?> GetByIdWithDetailsAsync(int id);
    Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null);
}

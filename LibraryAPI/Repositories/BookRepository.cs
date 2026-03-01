using Microsoft.EntityFrameworkCore;
using LibraryAPI.Data;
using LibraryAPI.Models;

namespace LibraryAPI.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId)
    {
        return await _dbSet
            .Include(b => b.Category)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .Where(b => b.CategoryID == categoryId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetBooksWithFilterAsync(decimal? minPrice, decimal? maxPrice)
    {
        var query = _dbSet
            .Include(b => b.Category)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .AsQueryable();

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);
        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        return await query.ToListAsync();
    }

    public async Task<Book?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(b => b.Category)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.BookID == id);
    }

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null)
    {
        var query = _dbSet.Where(b => b.ISBN == isbn);
        if (excludeBookId.HasValue)
        {
            query = query.Where(b => b.BookID != excludeBookId.Value);
        }
        return await query.AnyAsync();
    }
}

using Microsoft.AspNetCore.Mvc;
using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Repositories;

namespace LibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _bookRepository;
    private readonly IGenericRepository<Category> _categoryRepository;
    private readonly IGenericRepository<Author> _authorRepository;

    public BooksController(
        IBookRepository bookRepository,
        IGenericRepository<Category> categoryRepository,
        IGenericRepository<Author> authorRepository)
    {
        _bookRepository = bookRepository;
        _categoryRepository = categoryRepository;
        _authorRepository = authorRepository;
    }

    /// <summary>
    /// GET: api/books - Trả về danh sách BookDTO, hỗ trợ lọc theo giá (minPrice, maxPrice)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDTO>>> GetBooks(
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var books = await _bookRepository.GetBooksWithFilterAsync(minPrice, maxPrice);
        var bookDtos = books.Select(MapToBookDTO).ToList();
        return Ok(bookDtos);
    }

    /// <summary>
    /// GET: api/books/5 - Trả về chi tiết sách kèm thể loại và tác giả
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDetailDTO>> GetBookById(int id)
    {
        var book = await _bookRepository.GetByIdWithDetailsAsync(id);
        if (book == null)
            return NotFound();

        var dto = new BookDetailDTO
        {
            Title = book.Title,
            ISBN = book.ISBN,
            PublishedDate = book.PublishedDate,
            Price = book.Price,
            CategoryName = book.Category.CategoryName,
            AuthorNames = book.BookAuthors.Select(ba => ba.Author.FullName).ToList()
        };
        return Ok(dto);
    }

    /// <summary>
    /// POST: api/books - Thêm sách mới. Trả về 400 nếu ISBN đã tồn tại
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BookDTO>> CreateBook([FromBody] CreateBookDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await _bookRepository.IsbnExistsAsync(dto.ISBN))
            return BadRequest("ISBN already exists");

        var categoryExists = await _categoryRepository.ExistsAsync(dto.CategoryID);
        if (!categoryExists)
            return BadRequest("Category not found");

        foreach (var authorId in dto.AuthorIDs)
        {
            var authorExists = await _authorRepository.ExistsAsync(authorId);
            if (!authorExists)
                return BadRequest($"Author with ID {authorId} not found");
        }

        var book = new Book
        {
            Title = dto.Title,
            ISBN = dto.ISBN,
            PublishedDate = dto.PublishedDate,
            Price = dto.Price,
            CategoryID = dto.CategoryID
        };

        foreach (var authorId in dto.AuthorIDs)
        {
            book.BookAuthors.Add(new BookAuthor { AuthorID = authorId });
        }

        var createdBook = await _bookRepository.AddAsync(book);

        var createdBookWithDetails = await _bookRepository.GetByIdWithDetailsAsync(createdBook.BookID);
        var responseDto = MapToBookDTO(createdBookWithDetails!);

        return CreatedAtAction(nameof(GetBookById), new { id = createdBook.BookID }, responseDto);
    }

    /// <summary>
    /// PATCH: api/books/5/price - Chỉ cập nhật giá tiền của sách
    /// </summary>
    [HttpPatch("{id:int}/price")]
    public async Task<IActionResult> UpdateBookPrice(int id, [FromBody] UpdateBookPriceDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
            return NotFound();

        book.Price = dto.Price;
        await _bookRepository.UpdateAsync(book);

        return NoContent();
    }

    private static BookDTO MapToBookDTO(Book book)
    {
        return new BookDTO
        {
            Title = book.Title,
            CategoryName = book.Category?.CategoryName ?? string.Empty,
            AuthorNames = book.BookAuthors?.Select(ba => ba.Author.FullName).ToList() ?? new List<string>()
        };
    }
}

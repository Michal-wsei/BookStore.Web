using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;
    public BookService(AppDbContext db) => _db = db;

    public async Task<PagedResult<Book>> GetPageAsync(
        int page, int pageSize, string? search = null, string? sort = null, string? dir = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        IQueryable<Book> q = _db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            q = q.Where(b => b.Title.Contains(term) || b.Isbn.Contains(term));
        }

        var desc = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase);
        q = (sort?.ToLowerInvariant()) switch
        {
            "price" => desc ? q.OrderByDescending(b => (double)b.Price) : q.OrderBy(b => (double)b.Price),
            "date"  => desc ? q.OrderByDescending(b => b.PublicationDate) : q.OrderBy(b => b.PublicationDate),
            _       => desc ? q.OrderByDescending(b => b.Title) : q.OrderBy(b => b.Title)
        };


        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<Book>(items, page, pageSize, total);
    }

    public Task<Book?> GetByIdAsync(int id) =>
        _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

    public async Task<Book?> GetByIsbnAsync(string isbn)
    {
        var clean = isbn.Replace("-", "").Replace(" ", "");
        var all = await _db.Books.AsNoTracking().ToListAsync();
        return all.FirstOrDefault(b => b.Isbn.Replace("-", "").Replace(" ", "") == clean);
    }

    public Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null) =>
        _db.Books.AnyAsync(b => b.Isbn == isbn && (!excludeId.HasValue || b.Id != excludeId.Value));

    public async Task<Book> AddAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        var existing = await _db.Books.FindAsync(book.Id);
        if (existing is null) return false;

        existing.Title = book.Title;
        existing.Isbn = book.Isbn;
        existing.PublicationDate = book.PublicationDate;
        existing.NumPages = book.NumPages;
        existing.Price = book.Price;
        existing.Author = book.Author;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Books.FindAsync(id);
        if (existing is null) return false;

        _db.Books.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}

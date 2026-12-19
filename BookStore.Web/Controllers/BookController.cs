using BookStore.Web.Filters;
using BookStore.Web.Models;
using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[MeasureTime]
public class BookController : Controller
{
    private readonly IBookService _books;

    public BookController(IBookService books) => _books = books;

    public async Task<IActionResult> Index(int page = 1, int pageSize = 5, string? search = null, string? sort = "title", string? dir = "asc")
    {
        var result = await _books.GetPageAsync(page, pageSize, search, sort, dir);
        ViewBag.Search = search;
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;
        return View(result);
    }

    [HttpGet("Book/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return NotFound();
        return View(book);
    }

    public async Task<IActionResult> ByYear(int year)
    {
        var all = await _books.GetPageAsync(1, 100);
        var filtered = all.Items.Where(b => b.PublicationDate?.Year == year).ToList();
        return View("Index", new PagedResult<Book>(filtered, 1, 100, filtered.Count));
    }

    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var book = await _books.GetByIsbnAsync(isbn);
        if (book is null) return NotFound();
        return RedirectToAction(nameof(Details), new { id = book.Id });
    }

    [HttpGet]
    public IActionResult Create() => View(new BookFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(BookFormViewModel vm)
    {
        if (await _books.IsbnExistsAsync(vm.Isbn))
            ModelState.AddModelError(nameof(vm.Isbn), "Książka o podanym ISBN już istnieje.");

        if (!ModelState.IsValid) return View(vm);

        await _books.AddAsync(new Book
        {
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        TempData["Success"] = $"Dodano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return NotFound();

        return View(new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate,
            NumPages = book.NumPages,
            Price = book.Price,
            Author = book.Author
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BookFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (await _books.IsbnExistsAsync(vm.Isbn, excludeId: id))
            ModelState.AddModelError(nameof(vm.Isbn), "Inna książka ma już ten numer ISBN.");

        if (!ModelState.IsValid) return View(vm);

        var updated = await _books.UpdateAsync(new Book
        {
            Id = id,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        if (!updated) return NotFound();

        TempData["Success"] = $"Zaktualizowano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return NotFound();
        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _books.DeleteAsync(id);
        if (!deleted) return NotFound();

        TempData["Success"] = "Usunięto książkę.";
        return RedirectToAction(nameof(Index));
    }
}

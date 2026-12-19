using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AuthorsController : Controller
{
    private static readonly List<string> Authors = new()
    {
        "Stanisław Lem",
        "Bolesław Prus",
        "Olga Tokarczuk"
    };

    [HttpGet]
    public IActionResult Index() => View(Authors);

    [HttpPost]
    public IActionResult Add(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Authors.Add(name.Trim());
        return RedirectToAction(nameof(Index));
    }
}
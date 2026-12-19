using BookStore.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index([FromServices] RequestStats stats)
    {
        ViewBag.TotalRequests = stats.Total;
        ViewBag.TopPaths = stats.TopPaths(5);
        return View();
    }
}
using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Gravity.Controllers;

[Area("Gravity")]
public class ReportsController : Controller
{
    private readonly PublisherReportRepository _repo;
    public ReportsController(PublisherReportRepository repo) => _repo = repo;

    public async Task<IActionResult> Index(string? search = null, int top = 20)
    {
        var stats = await _repo.GetStatsAsync(search, Math.Clamp(top, 1, 100));
        ViewBag.Search = search;
        ViewBag.Top = top;
        return View(stats);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Merge(int fromId, int toId)
    {
        try
        {
            var moved = await _repo.MergePublishersAsync(fromId, toId);
            TempData["Success"] = $"Scalono wydawców: przeniesiono {moved} książek z ID {fromId} do ID {toId}.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace BookStore.Web.Controllers;

public class HomeController : Controller
{
    private readonly IActionDescriptorCollectionProvider _actions;

    public HomeController(IActionDescriptorCollectionProvider actions)
    {
        _actions = actions;
    }

    public IActionResult Index() => View();
    public IActionResult Privacy() => View();

    // Część A: catch-all /docs/a/b/c
    public IActionResult Docs(string? path) =>
        Content($"path = {path ?? "(brak)"}", "text/plain; charset=utf-8");

    // Zadanie B1: lista wszystkich tras
    public IActionResult Routes()
    {
        var routes = _actions.ActionDescriptors.Items
            .Select(a =>
            {
                a.RouteValues.TryGetValue("area", out var area);
                a.RouteValues.TryGetValue("controller", out var controller);
                a.RouteValues.TryGetValue("action", out var action);

                var template = a.AttributeRouteInfo?.Template
                               ?? (!string.IsNullOrEmpty(area)
                                   ? $"{area}/{controller}/{action}"
                                   : $"{controller}/{action}");

                var methods = a.ActionConstraints?
                    .OfType<Microsoft.AspNetCore.Mvc.ActionConstraints.HttpMethodActionConstraint>()
                    .SelectMany(c => c.HttpMethods)
                    .ToList();

                var methodsText = methods is { Count: > 0 }
                    ? string.Join(", ", methods)
                    : "ANY";

                return $"{template} | {a.DisplayName} | {methodsText}";
            })
            .OrderBy(x => x);

        return Content(string.Join("\n", routes), "text/plain; charset=utf-8");
    }



    // Część E: testowy wyjątek
    public IActionResult Boom() => throw new InvalidOperationException("Celowy wyjątek");

    // Część F: strona statusów HTTP
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        ViewBag.Code = code;
        ViewBag.Description = code switch
        {
            404 => "Nie znaleziono strony (404 Not Found).",
            418 => "Jestem czajniczkiem (418 I'm a teapot).",
            500 => "Wewnętrzny błąd serwera (500 Internal Server Error).",
            _ => $"Wystąpił błąd HTTP o kodzie {code}."
        };
        return View();
    }

    // Jeśli masz już metodę Error(), zostaw ją
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}

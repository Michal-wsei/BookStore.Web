using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace BookStore.Web.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _log;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> log) => _log = log;

    public void OnException(ExceptionContext context)
    {
        _log.LogError(context.Exception, "Nieobsłużony wyjątek w {Action}",
            context.ActionDescriptor.DisplayName);

        if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = 500,
                Title = "Wewnętrzny błąd serwera",
                Detail = context.Exception.Message
            }) { StatusCode = 500 };
        }
        else
        {
            context.Result = new ViewResult
            {
                ViewName = "~/Views/Home/HttpStatus.cshtml",
                StatusCode = 500,
                ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState)
                {
                    ["Code"] = 500,
                    ["Description"] = "Wystąpił wewnętrzny błąd serwera (obsłużony przez GlobalExceptionFilter)."
                }
            };
        }

        context.ExceptionHandled = true;
    }
}
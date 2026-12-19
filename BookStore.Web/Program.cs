using BookStore.Web.Filters;
using BookStore.Web.Middleware;
using BookStore.Web.Data;
using Microsoft.EntityFrameworkCore;
using BookStore.Web.Services;
using BookStore.Web.Gravity.Data;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<RequestStats>();
builder.Services.AddScoped<LogActionFilter>();
builder.Services.AddControllersWithViews(o => o.Filters.Add<GlobalExceptionFilter>());

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddDbContext<GravityContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Gravity")));

builder.Services.AddScoped<PublisherReportRepository>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}


app.UseMiddleware<RequestTimingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapAreaControllerRoute("gravity-area", "Gravity", "Gravity/{controller=Books}/{action=Index}/{id?}");

app.MapControllerRoute("admin-area", "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute("books-by-year",
    "books/year/{year:int:min(1450)}",
    new { controller = "Book", action = "ByYear" });

app.MapControllerRoute("books-by-isbn",
    "books/isbn/{isbn:regex(^\\d{{13}}$)}",
    new { controller = "Book", action = "ByIsbn" });

app.MapControllerRoute("books-archive",
    "archive/{year:int}/{month:int:range(1,12)}",
    new { controller = "Book", action = "ByYear" });

app.MapControllerRoute("docs",
    "docs/{*path}",
    new { controller = "Home", action = "Docs" });

app.MapControllerRoute("default",
    "{controller=Home}/{action=Index}/{id?}");

app.Run();
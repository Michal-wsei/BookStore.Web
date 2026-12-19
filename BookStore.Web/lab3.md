# Lab 3 – Routing, middleware i filtry

## Tabela tras (wynik z `/Home/Routes`)

| Adres / szablon | Kontroler.Akcja | Metoda HTTP |
|---|---|---|
| Admin/Authors/Add | BookStore.Web.Areas.Admin.Controllers.AuthorsController.Add (BookStore.Web) | POST
Admin/Authors/Index | BookStore.Web.Areas.Admin.Controllers.AuthorsController.Index (BookStore.Web) | GET
Admin/Dashboard/Index | BookStore.Web.Areas.Admin.Controllers.DashboardController.Index (BookStore.Web) | ANY
Book/Agent | BookStore.Web.Controllers.BookController.Agent (BookStore.Web) | ANY
Book/ByIsbn | BookStore.Web.Controllers.BookController.ByIsbn (BookStore.Web) | ANY
Book/ByYear | BookStore.Web.Controllers.BookController.ByYear (BookStore.Web) | ANY
Book/Create | BookStore.Web.Controllers.BookController.Create (BookStore.Web) | GET
Book/Create | BookStore.Web.Controllers.BookController.Create (BookStore.Web) | POST
Book/Details/{id:int} | BookStore.Web.Controllers.BookController.Details (BookStore.Web) | GET
Book/Echo | BookStore.Web.Controllers.BookController.Echo (BookStore.Web) | ANY
Book/Health | BookStore.Web.Controllers.BookController.Health (BookStore.Web) | ANY
Book/Hello | BookStore.Web.Controllers.BookController.Hello (BookStore.Web) | ANY
Book/Import | BookStore.Web.Controllers.BookController.Import (BookStore.Web) | POST
Book/Index | BookStore.Web.Controllers.BookController.Index (BookStore.Web) | ANY
Book/Inspect | BookStore.Web.Controllers.BookController.Inspect (BookStore.Web) | ANY
Book/Square | BookStore.Web.Controllers.BookController.Square (BookStore.Web) | ANY
Book/Status | BookStore.Web.Controllers.BookController.Status (BookStore.Web) | ANY
Book/Sum | BookStore.Web.Controllers.BookController.Sum (BookStore.Web) | ANY
Home/Boom | BookStore.Web.Controllers.HomeController.Boom (BookStore.Web) | ANY
Home/Docs | BookStore.Web.Controllers.HomeController.Docs (BookStore.Web) | ANY
Home/Error | BookStore.Web.Controllers.HomeController.Error (BookStore.Web) | ANY
Home/HttpStatus | BookStore.Web.Controllers.HomeController.HttpStatus (BookStore.Web) | ANY
Home/Index | BookStore.Web.Controllers.HomeController.Index (BookStore.Web) | ANY
Home/Privacy | BookStore.Web.Controllers.HomeController.Privacy (BookStore.Web) | ANY
Home/Routes | BookStore.Web.Controllers.HomeController.Routes (BookStore.Web) | ANY | ... | ... |

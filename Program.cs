using OnlineBookstore.Web.Filters;
using OnlineBookstore.Web.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add<LoggingFilter>();
    o.Filters.Add<GlobalExceptionFilter>();
});
builder.Services.AddRazorPages();       // for Cart Razor Page
builder.Services.AddSession();
builder.Services.AddSingleton<IBookRepo, InMemoryBookRepo>(); // in-memory data

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "bookdetails",
    pattern: "books/{id:int}/{title?}",
    defaults: new { controller = "Books", action = "Details" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.MapRazorPages();
app.Run();

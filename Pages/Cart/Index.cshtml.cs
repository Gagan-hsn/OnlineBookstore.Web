using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineBookstore.Web.Data;
using OnlineBookstore.Web.Models;

namespace OnlineBookstore.Web.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly IBookRepo _repo;
        public IndexModel(IBookRepo repo) => _repo = repo;

        public List<Book> Items { get; private set; } = new();

        public void OnGet()
        {
            var str = HttpContext.Session.GetString("CART");
            var ids = string.IsNullOrWhiteSpace(str) ? Array.Empty<int>() :
                      str.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse);
            Items = ids.Select(id => _repo.Get(id)).Where(b => b != null)!.ToList()!;
        }

        public IActionResult OnPostRemove(int id)
        {
            var str = HttpContext.Session.GetString("CART");
            var list = string.IsNullOrWhiteSpace(str) ? new List<int>() :
                       str.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            list.Remove(id);
            HttpContext.Session.SetString("CART", string.Join(",", list));
            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            HttpContext.Session.Remove("CART");
            return RedirectToPage();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using OnlineBookstore.Web.Data;
using OnlineBookstore.Web.Models;

namespace OnlineBookstore.Web.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepo _repo;
        public BooksController(IBookRepo repo) => _repo = repo;

        public IActionResult Index() => View(_repo.All());

        public IActionResult Details(int id)
        {
            var b = _repo.Get(id);
            if (b == null) return NotFound();
            return View(b);
        }

        [HttpGet]
        public IActionResult Create() => View(new Book { Price = 100 });

        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid) return View(book);
            _repo.Add(book);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            if (_repo.Get(id) == null) return NotFound();
            var str = HttpContext.Session.GetString("CART");
            var list = string.IsNullOrWhiteSpace(str) ? new List<int>() :
                       str.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            list.Add(id);
            HttpContext.Session.SetString("CART", string.Join(",", list));
            return RedirectToAction(nameof(Index));
        }

        // Try /Books/Boom to see error page from GlobalExceptionFilter
        public IActionResult Boom() => throw new Exception("Demo error from BooksController!");
    }
}

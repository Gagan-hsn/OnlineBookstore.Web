using OnlineBookstore.Web.Models;

namespace OnlineBookstore.Web.Data
{
    public class InMemoryBookRepo : IBookRepo
    {
        private readonly List<Book> _books = new()
        {
            new Book { Id=1, Title="Clean Code", Author="Robert C. Martin", ISBN="9780132350884", Price=499 },
            new Book { Id=2, Title="The Pragmatic Programmer", Author="Hunt & Thomas", ISBN="9780201616224", Price=399 },
        };
        private int _nextId = 3;

        public IEnumerable<Book> All() => _books;
        public Book? Get(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }
    }
}

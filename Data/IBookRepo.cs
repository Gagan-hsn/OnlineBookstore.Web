using OnlineBookstore.Web.Models;

namespace OnlineBookstore.Web.Data
{
    public interface IBookRepo
    {
        IEnumerable<Book> All();
        Book? Get(int id);
        void Add(Book book);
    }
}

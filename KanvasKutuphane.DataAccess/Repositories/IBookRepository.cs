using KanvasKutuphane.Entities.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KanvasKutuphane.DataAccess
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<List<Book>> GetRecentAsync(int count);
        Task<Book> GetByIdAsync(int id);
        Task<int> CountAsync();
        void Add(Book book);
        void Remove(Book book);
    }
}

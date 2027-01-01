using System.Collections.Generic;
using KanvasKutuphane.Entities.Models;
using System.Threading.Tasks;

namespace KanvasKutuphane.Business.Services
{
    public interface IBookService
    {
        Task<int> GetTotalBookCountAsync();
        Task<List<Book>> GetRecentBooksAsync(int count);
        Task<List<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(int id);
        Task AddAsync(Book book);

        /// <param name="originalStock">Formun açıldığı andaki stok; arada yapılan ödünç/iade işlemleri korunur.</param>
        Task UpdateAsync(Book book, int originalStock);
        Task DeleteAsync(int id);
    }
}

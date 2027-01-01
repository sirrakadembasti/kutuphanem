using KanvasKutuphane.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KanvasKutuphane.DataAccess
{
    public class BookRepository : IBookRepository
    {
        private readonly KanvasKutuphaneContext _context;

        public BookRepository(KanvasKutuphaneContext context)
        {
            _context = context;
        }

        public Task<List<Book>> GetAllAsync() =>
            _context.Books.AsNoTracking().ToListAsync();

        public Task<List<Book>> GetRecentAsync(int count) =>
            _context.Books.AsNoTracking().OrderByDescending(b => b.Id).Take(count).ToListAsync();

        public async Task<Book> GetByIdAsync(int id) => await _context.Books.FindAsync(id);

        public Task<int> CountAsync() => _context.Books.CountAsync();

        public void Add(Book book) => _context.Books.Add(book);

        public void Remove(Book book) => _context.Books.Remove(book);
    }
}

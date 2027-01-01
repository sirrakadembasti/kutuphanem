using KanvasKutuphane.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace KanvasKutuphane.DataAccess
{
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly KanvasKutuphaneContext _context;

        public BorrowingRepository(KanvasKutuphaneContext context)
        {
            _context = context;
        }

        public Task<List<Borrowing>> GetAllAsync() => GetAllAsync(b => true);

        public Task<List<Borrowing>> GetAllAsync(Expression<Func<Borrowing, bool>> predicate) =>
            _context.Borrowings.AsNoTracking()
                .Include(b => b.Book)
                .Include(b => b.Member)
                .Where(predicate)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

        public Task<Borrowing> GetByIdAsync(int id) =>
            _context.Borrowings
                .Include(b => b.Book)
                .Include(b => b.Member)
                .FirstOrDefaultAsync(b => b.Id == id);

        public Task<List<PopularBook>> GetMostBorrowedAsync(int count) =>
            _context.Borrowings
                .GroupBy(b => new { b.BookId, b.Book.Title, b.Book.Author })
                .Select(g => new PopularBook { Title = g.Key.Title, Author = g.Key.Author, BorrowCount = g.Count() })
                .OrderByDescending(p => p.BorrowCount).ThenBy(p => p.Title)
                .Take(count)
                .ToListAsync();

        public Task<int> CountAsync(Expression<Func<Borrowing, bool>> predicate) =>
            _context.Borrowings.CountAsync(predicate);

        public void Add(Borrowing borrowing) => _context.Borrowings.Add(borrowing);

        public void Remove(Borrowing borrowing) => _context.Borrowings.Remove(borrowing);
    }
}

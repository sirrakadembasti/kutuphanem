using KanvasKutuphane.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace KanvasKutuphane.DataAccess
{
    public interface IBorrowingRepository
    {
        Task<List<Borrowing>> GetAllAsync();
        Task<List<Borrowing>> GetAllAsync(Expression<Func<Borrowing, bool>> predicate);
        Task<Borrowing> GetByIdAsync(int id);
        Task<List<PopularBook>> GetMostBorrowedAsync(int count);
        Task<int> CountAsync(Expression<Func<Borrowing, bool>> predicate);
        void Add(Borrowing borrowing);
        void Remove(Borrowing borrowing);
    }
}

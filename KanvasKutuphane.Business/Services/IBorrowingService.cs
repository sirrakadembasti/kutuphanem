using System;
using System.Collections.Generic;
using KanvasKutuphane.Entities.Models;
using System.Threading.Tasks;

namespace KanvasKutuphane.Business.Services
{
    public interface IBorrowingService
    {
        Task<int> GetActiveLoanCountAsync();
        Task<int> GetOverdueLoanCountAsync();

        Task<List<Borrowing>> GetAllAsync();
        Task<List<Borrowing>> GetActiveAsync();
        Task<List<Borrowing>> GetOverdueAsync();
        Task<List<Borrowing>> GetByMemberIdAsync(int memberId);
        Task<List<PopularBook>> GetMostBorrowedBooksAsync(int count);
        Task<Borrowing> GetByIdAsync(int id);

        Task LendAsync(int bookId, int memberId, DateTime dueDate);
        Task ReturnAsync(int id);

        /// <summary>Tarihleri düzeltir. İade tarihi eklenir ya da silinirse stok da buna göre değişir.</summary>
        Task UpdateAsync(int id, DateTime borrowDate, DateTime dueDate, DateTime? returnDate);
        Task DeleteAsync(int id);
    }
}

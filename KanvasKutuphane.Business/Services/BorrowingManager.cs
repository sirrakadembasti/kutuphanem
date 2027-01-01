using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KanvasKutuphane.DataAccess;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Business.Services
{
    public class BorrowingManager : IBorrowingService
    {
        public const int DefaultLoanDays = 14;

        private readonly IUnitOfWork _unitOfWork;

        public BorrowingManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<List<Borrowing>> GetAllAsync() => _unitOfWork.BorrowingRepository.GetAllAsync();

        public Task<List<Borrowing>> GetActiveAsync() =>
            _unitOfWork.BorrowingRepository.GetAllAsync(b => b.ReturnDate == null);

        public Task<List<Borrowing>> GetOverdueAsync() =>
            _unitOfWork.BorrowingRepository.GetAllAsync(b => b.ReturnDate == null && b.DueDate < DateTime.Today);

        public Task<List<Borrowing>> GetByMemberIdAsync(int memberId) =>
            _unitOfWork.BorrowingRepository.GetAllAsync(b => b.MemberId == memberId);

        public Task<List<PopularBook>> GetMostBorrowedBooksAsync(int count) =>
            _unitOfWork.BorrowingRepository.GetMostBorrowedAsync(count);

        public Task<Borrowing> GetByIdAsync(int id) => _unitOfWork.BorrowingRepository.GetByIdAsync(id);

        public Task<int> GetActiveLoanCountAsync() =>
            _unitOfWork.BorrowingRepository.CountAsync(b => b.ReturnDate == null);

        public Task<int> GetOverdueLoanCountAsync() =>
            _unitOfWork.BorrowingRepository.CountAsync(b => b.ReturnDate == null && b.DueDate < DateTime.Today);

        public async Task LendAsync(int bookId, int memberId, DateTime dueDate)
        {
            var book = await _unitOfWork.BookRepository.GetByIdAsync(bookId)
                ?? throw new BusinessRuleException("Kitap bulunamadı.");
            var member = await _unitOfWork.MemberRepository.GetByIdAsync(memberId)
                ?? throw new BusinessRuleException("Üye bulunamadı.");

            if (!member.IsActive)
                throw new BusinessRuleException("Pasif üyeye kitap ödünç verilemez.");
            if (dueDate.Date < DateTime.Today)
                throw new BusinessRuleException("Teslim tarihi bugünden önce olamaz.");

            TakeFromStock(book);
            _unitOfWork.BorrowingRepository.Add(new Borrowing
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now,
                DueDate = dueDate.Date
            });
            await _unitOfWork.SaveAsync();
        }

        public async Task ReturnAsync(int id)
        {
            var borrowing = await GetExistingAsync(id);
            if (borrowing.IsReturned)
                throw new BusinessRuleException("Bu kitap zaten iade edilmiş.");

            borrowing.ReturnDate = DateTime.Now;
            borrowing.Book.Stock++;
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(int id, DateTime borrowDate, DateTime dueDate, DateTime? returnDate)
        {
            if (dueDate.Date < borrowDate.Date)
                throw new BusinessRuleException("Teslim tarihi alış tarihinden önce olamaz.");
            if (returnDate?.Date < borrowDate.Date)
                throw new BusinessRuleException("İade tarihi alış tarihinden önce olamaz.");
            if (borrowDate.Date > DateTime.Today || returnDate?.Date > DateTime.Today)
                throw new BusinessRuleException("Alış ve iade tarihi gelecekte olamaz.");

            var borrowing = await GetExistingAsync(id);

            if (!borrowing.IsReturned && returnDate.HasValue)
                borrowing.Book.Stock++;
            else if (borrowing.IsReturned && !returnDate.HasValue)
                TakeFromStock(borrowing.Book);

            borrowing.BorrowDate = borrowDate;
            borrowing.DueDate = dueDate;
            borrowing.ReturnDate = returnDate;
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var borrowing = await GetExistingAsync(id);
            if (!borrowing.IsReturned)
                borrowing.Book.Stock++;

            _unitOfWork.BorrowingRepository.Remove(borrowing);
            await _unitOfWork.SaveAsync();
        }

        private async Task<Borrowing> GetExistingAsync(int id) =>
            await _unitOfWork.BorrowingRepository.GetByIdAsync(id)
            ?? throw new BusinessRuleException("Ödünç kaydı bulunamadı.");

        private static void TakeFromStock(Book book)
        {
            if (book.Stock <= 0)
                throw new BusinessRuleException($"\"{book.Title}\" stokta yok.");
            book.Stock--;
        }
    }
}

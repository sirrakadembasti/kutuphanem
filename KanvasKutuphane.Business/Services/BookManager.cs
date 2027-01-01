using System.Collections.Generic;
using System.Threading.Tasks;
using KanvasKutuphane.DataAccess;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Business.Services
{
    public class BookManager : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<List<Book>> GetAllAsync() => _unitOfWork.BookRepository.GetAllAsync();

        public Task<Book> GetByIdAsync(int id) => _unitOfWork.BookRepository.GetByIdAsync(id);

        public Task<int> GetTotalBookCountAsync() => _unitOfWork.BookRepository.CountAsync();

        public Task<List<Book>> GetRecentBooksAsync(int count) => _unitOfWork.BookRepository.GetRecentAsync(count);

        public async Task AddAsync(Book book)
        {
            _unitOfWork.BookRepository.Add(new Book
            {
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Stock = book.Stock
            });
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Book book, int originalStock)
        {
            var existing = await GetExistingAsync(book.Id);

            var newStock = existing.Stock + (book.Stock - originalStock);
            if (newStock < 0)
                throw new BusinessRuleException($"Bu sırada kitap ödünç verildi; rafta {existing.Stock} adet var. Stok bu kadar azaltılamaz.");

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Genre = book.Genre;
            existing.Stock = newStock;
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await GetExistingAsync(id);
            if (await _unitOfWork.BorrowingRepository.CountAsync(b => b.BookId == id) > 0)
                throw new BusinessRuleException("Bu kitabın ödünç kayıtları var, silinemez. Ödünce kapatmak için stoğunu 0 yapabilirsiniz.");

            _unitOfWork.BookRepository.Remove(book);
            await _unitOfWork.SaveAsync();
        }

        private async Task<Book> GetExistingAsync(int id) =>
            await _unitOfWork.BookRepository.GetByIdAsync(id)
            ?? throw new BusinessRuleException("Kitap bulunamadı.");
    }
}

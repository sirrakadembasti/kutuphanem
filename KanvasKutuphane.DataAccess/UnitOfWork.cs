using System.Threading.Tasks;
using KanvasKutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace KanvasKutuphane.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly KanvasKutuphaneContext _context;

        public UnitOfWork(
            KanvasKutuphaneContext context,
            IBookRepository bookRepository,
            IMemberRepository memberRepository,
            IBorrowingRepository borrowingRepository)
        {
            _context = context;
            BookRepository = bookRepository;
            MemberRepository = memberRepository;
            BorrowingRepository = borrowingRepository;
        }

        public IBookRepository BookRepository { get; }
        public IMemberRepository MemberRepository { get; }
        public IBorrowingRepository BorrowingRepository { get; }

        public async Task SaveAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new BusinessRuleException("Kayıt bu sırada başka bir işlemle değişti. Lütfen tekrar deneyin.");
            }
        }
    }
}

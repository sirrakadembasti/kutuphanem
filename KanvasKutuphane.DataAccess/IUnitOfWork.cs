using System.Threading.Tasks;

namespace KanvasKutuphane.DataAccess
{
    public interface IUnitOfWork
    {
        IBookRepository BookRepository { get; }
        IMemberRepository MemberRepository { get; }
        IBorrowingRepository BorrowingRepository { get; }

        /// <summary>Repository'lerde yapılan tüm değişiklikleri tek işlemde kaydeder.</summary>
        Task SaveAsync();
    }
}

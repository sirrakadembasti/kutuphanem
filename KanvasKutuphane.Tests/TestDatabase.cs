using KanvasKutuphane.Business.Services;
using KanvasKutuphane.DataAccess;
using KanvasKutuphane.Entities.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KanvasKutuphane.Tests;

/// <summary>Her test için gerçek migration'larla kurulan, bellekte çalışan SQLite veritabanı.</summary>
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public TestDatabase()
    {
        _connection.Open();
        using var context = CreateContext();
        context.Database.Migrate();
    }

    public KanvasKutuphaneContext CreateContext() =>
        new(new DbContextOptionsBuilder<KanvasKutuphaneContext>().UseSqlite(_connection).Options);

    public IUnitOfWork CreateUnitOfWork()
    {
        var context = CreateContext();
        return new UnitOfWork(context, new BookRepository(context), new MemberRepository(context), new BorrowingRepository(context));
    }

    public BorrowingManager Borrowings() => new(CreateUnitOfWork());
    public BookManager Books() => new(CreateUnitOfWork());
    public MemberManager Members() => new(CreateUnitOfWork());

    public Book AddBook(int stock = 1, string title = "Kitap")
    {
        var book = new Book { Title = title, Author = "Yazar", Genre = "Roman", Stock = stock };
        Save(book);
        return book;
    }

    public Member AddMember(bool isActive = true, string email = "uye@ornek.com")
    {
        var member = new Member { FirstName = "Ali", LastName = "Demir", Email = email, IsActive = isActive, JoinDate = new DateTime(2024, 1, 1) };
        Save(member);
        return member;
    }

    public Borrowing AddBorrowing(Book book, Member member, DateTime dueDate, DateTime? returnDate = null)
    {
        var borrowing = new Borrowing
        {
            BookId = book.Id, MemberId = member.Id, BorrowDate = dueDate.AddDays(-14), DueDate = dueDate, ReturnDate = returnDate
        };
        Save(borrowing);
        return borrowing;
    }

    public int StockOf(Book book)
    {
        using var context = CreateContext();
        return context.Books.Single(b => b.Id == book.Id).Stock;
    }

    public void Save(object entity)
    {
        using var context = CreateContext();
        context.Add(entity);
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}

using KanvasKutuphane.Entities;

namespace KanvasKutuphane.Tests.Services;

public sealed class BorrowingManagerTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Lend_CreatesLoanAndTakesOneFromStock()
    {
        var book = _db.AddBook(stock: 2);
        var member = _db.AddMember();

        await _db.Borrowings().LendAsync(book.Id, member.Id, DateTime.Today.AddDays(14));

        var loan = Assert.Single(await _db.Borrowings().GetActiveAsync());
        Assert.Equal(DateTime.Today.AddDays(14), loan.DueDate);
        Assert.Equal(1, _db.StockOf(book));
    }

    [Fact]
    public async Task Lend_OutOfStock_IsRejected()
    {
        var book = _db.AddBook(stock: 0);
        var member = _db.AddMember();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _db.Borrowings().LendAsync(book.Id, member.Id, DateTime.Today.AddDays(14)));

        Assert.Empty(await _db.Borrowings().GetAllAsync());
        Assert.Equal(0, _db.StockOf(book));
    }

    [Fact]
    public async Task Lend_ToPassiveMember_IsRejected()
    {
        var book = _db.AddBook();
        var member = _db.AddMember(isActive: false);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _db.Borrowings().LendAsync(book.Id, member.Id, DateTime.Today.AddDays(14)));

        Assert.Equal(1, _db.StockOf(book));
    }

    [Fact]
    public async Task Lend_LastCopyTwiceAtOnce_OnlyOneSucceeds()
    {
        var book = _db.AddBook(stock: 1);
        var member = _db.AddMember();
        var slowRequest = _db.CreateUnitOfWork();
        await slowRequest.BookRepository.GetByIdAsync(book.Id); // Stoğu 1 olarak okudu, henüz kaydetmedi.

        await _db.Borrowings().LendAsync(book.Id, member.Id, DateTime.Today);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            new Business.Services.BorrowingManager(slowRequest).LendAsync(book.Id, member.Id, DateTime.Today));
        Assert.Single(await _db.Borrowings().GetAllAsync());
        Assert.Equal(0, _db.StockOf(book));
    }

    [Fact]
    public async Task Return_PutsBookBackOnlyOnce()
    {
        var book = _db.AddBook(stock: 0);
        var loan = _db.AddBorrowing(book, _db.AddMember(), DateTime.Today);

        await _db.Borrowings().ReturnAsync(loan.Id);
        await Assert.ThrowsAsync<BusinessRuleException>(() => _db.Borrowings().ReturnAsync(loan.Id));

        Assert.True((await _db.Borrowings().GetByIdAsync(loan.Id)).IsReturned);
        Assert.Equal(1, _db.StockOf(book));
    }

    [Fact]
    public async Task Update_AddingAndClearingReturnDate_KeepsStockInStep()
    {
        var book = _db.AddBook(stock: 0);
        var loan = _db.AddBorrowing(book, _db.AddMember(), DateTime.Today);

        await _db.Borrowings().UpdateAsync(loan.Id, loan.BorrowDate, loan.DueDate, DateTime.Today);
        Assert.Equal(1, _db.StockOf(book));

        await _db.Borrowings().UpdateAsync(loan.Id, loan.BorrowDate, loan.DueDate, null);
        Assert.Equal(0, _db.StockOf(book));
    }

    [Fact]
    public async Task Update_WithInconsistentDates_IsRejected()
    {
        var loan = _db.AddBorrowing(_db.AddBook(), _db.AddMember(), DateTime.Today);
        var borrowed = DateTime.Today.AddDays(-5);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _db.Borrowings().UpdateAsync(loan.Id, borrowed, borrowed.AddDays(-1), null));
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _db.Borrowings().UpdateAsync(loan.Id, borrowed, borrowed, borrowed.AddDays(-1)));
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _db.Borrowings().UpdateAsync(loan.Id, borrowed, borrowed, DateTime.Today.AddDays(1)));
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    public async Task Delete_RestoresStockOnlyForActiveLoan(bool returned, int expectedStock)
    {
        var book = _db.AddBook(stock: 0);
        var loan = _db.AddBorrowing(book, _db.AddMember(), DateTime.Today, returned ? DateTime.Today : null);

        await _db.Borrowings().DeleteAsync(loan.Id);

        Assert.Empty(await _db.Borrowings().GetAllAsync());
        Assert.Equal(expectedStock, _db.StockOf(book));
    }

    [Fact]
    public async Task Overdue_StartsTheDayAfterDueDate()
    {
        var book = _db.AddBook();
        var member = _db.AddMember();
        _db.AddBorrowing(book, member, DateTime.Today);
        var late = _db.AddBorrowing(book, member, DateTime.Today.AddDays(-1).AddHours(15));
        _db.AddBorrowing(book, member, DateTime.Today.AddDays(-30), returnDate: DateTime.Today);

        var overdue = Assert.Single(await _db.Borrowings().GetOverdueAsync());

        Assert.Equal(late.Id, overdue.Id);
        Assert.Equal(1, overdue.DaysLate);
        Assert.Equal(1, await _db.Borrowings().GetOverdueLoanCountAsync());
    }

    [Fact]
    public async Task MostBorrowed_IsSortedByCount()
    {
        var rare = _db.AddBook(title: "Az Okunan");
        var popular = _db.AddBook(title: "Çok Okunan");
        var member = _db.AddMember();
        _db.AddBorrowing(rare, member, DateTime.Today);
        _db.AddBorrowing(popular, member, DateTime.Today);
        _db.AddBorrowing(popular, member, DateTime.Today);

        var result = await _db.Borrowings().GetMostBorrowedBooksAsync(10);

        Assert.Equal(["Çok Okunan", "Az Okunan"], result.Select(b => b.Title));
        Assert.Equal(2, result[0].BorrowCount);
    }
}

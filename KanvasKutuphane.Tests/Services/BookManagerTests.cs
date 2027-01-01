using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Tests.Services;

public sealed class BookManagerTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Update_KeepsLoansMadeWhileFormWasOpen()
    {
        var book = _db.AddBook(stock: 5);
        await _db.Borrowings().LendAsync(book.Id, _db.AddMember().Id, DateTime.Today);

        // Form stok 5 iken açılmıştı; yalnızca başlık değiştirildi.
        await _db.Books().UpdateAsync(
            new Book { Id = book.Id, Title = "Yeni Başlık", Author = "Yazar", Genre = "Roman", Stock = 5 }, originalStock: 5);

        Assert.Equal("Yeni Başlık", (await _db.Books().GetByIdAsync(book.Id)).Title);
        Assert.Equal(4, _db.StockOf(book));
    }

    [Fact]
    public async Task Delete_WithLoanHistory_IsRejected()
    {
        var book = _db.AddBook();
        _db.AddBorrowing(book, _db.AddMember(), DateTime.Today, returnDate: DateTime.Today);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _db.Books().DeleteAsync(book.Id));

        Assert.Single(await _db.Borrowings().GetAllAsync());
    }

    [Fact]
    public async Task Delete_WithoutLoans_RemovesBook()
    {
        var book = _db.AddBook();

        await _db.Books().DeleteAsync(book.Id);

        Assert.Empty(await _db.Books().GetAllAsync());
    }

    [Fact]
    public async Task Recent_ReturnsNewestFirst()
    {
        _db.AddBook(title: "Eski");
        _db.AddBook(title: "Yeni");

        var recent = Assert.Single(await _db.Books().GetRecentBooksAsync(1));

        Assert.Equal("Yeni", recent.Title);
    }
}

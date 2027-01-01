using System.Net;
using KanvasKutuphane.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace KanvasKutuphane.Tests.Web;

public sealed class LibraryFlowTests(LibraryApp app) : IClassFixture<LibraryApp>
{
    [Fact]
    public async Task Book_Member_Loan_Return_Delete_WorkThroughForms()
    {
        var admin = await app.SignInAsAdminAsync();

        await ExpectRedirect(admin.SubmitAsync("/Book/Create",
            new() { ["Title"] = "İnce Memed", ["Author"] = "Yaşar Kemal", ["Genre"] = "Köy Romanı", ["Stock"] = "1" }));
        await ExpectRedirect(admin.SubmitAsync("/Member/Create", new()
        {
            ["FirstName"] = "Ayşe", ["LastName"] = "Kaya", ["Email"] = "ayse@ornek.com",
            ["Phone"] = "0555 123 45 67", ["JoinDate"] = "2026-03-01", ["IsActive"] = "true"
        }));
        var book = app.Query(c => c.Books.Single(b => b.Title == "İnce Memed"));
        var member = app.Query(c => c.Members.Single(m => m.Email == "ayse@ornek.com"));
        Assert.Equal("0555 123 45 67", member.Phone);
        Assert.Equal(new DateTime(2026, 3, 1), member.JoinDate);
        Assert.True(member.IsActive);

        // Detay sayfasından gelindiğinde kitap ve üye seçili olmalı.
        var lendPage = await admin.ReadAsync($"/Borrowings/Create?bookId={book.Id}&memberId={member.Id}");
        Assert.Contains($"<option selected=\"selected\" value=\"{book.Id}\">", lendPage);
        Assert.Contains($"<option selected=\"selected\" value=\"{member.Id}\">", lendPage);

        var loan = new Dictionary<string, string>
        {
            ["BookId"] = $"{book.Id}", ["MemberId"] = $"{member.Id}", ["DueDate"] = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd")
        };
        await ExpectRedirect(admin.SubmitAsync("/Borrowings/Create", loan));
        Assert.Equal(0, StockOf(book));

        var outOfStock = await admin.SubmitAsync("/Borrowings/Create", loan);
        Assert.Contains("stokta yok", WebUtility.HtmlDecode(await outOfStock.Content.ReadAsStringAsync()));

        var loanId = app.Query(c => c.Borrowings.Single(b => b.BookId == book.Id).Id);
        await ExpectRedirect(admin.SubmitAsync("/Borrowings", [], $"/Borrowings/Return/{loanId}"));
        Assert.Equal(1, StockOf(book));
        Assert.Contains("Kitap iade alındı.", await admin.ReadAsync("/Borrowings"));

        // Ödünç kaydı varken kitap silinemez, kayıt silinince silinebilir.
        await ExpectRedirect(admin.SubmitAsync($"/Book/Delete/{book.Id}", []));
        Assert.Contains("ödünç kayıtları var, silinemez", await admin.ReadAsync("/Book"));
        await ExpectRedirect(admin.SubmitAsync($"/Borrowings/Delete/{loanId}", []));
        await ExpectRedirect(admin.SubmitAsync($"/Book/Delete/{book.Id}", []));
        await ExpectRedirect(admin.SubmitAsync($"/Member/Delete/{member.Id}", []));
        Assert.False(app.Query(c => c.Books.Any(b => b.Id == book.Id) || c.Members.Any(m => m.Id == member.Id)));
    }

    [Fact]
    public async Task Edit_Forms_SaveChanges()
    {
        var admin = await app.SignInAsAdminAsync();
        var loanId = app.Add(new Borrowing
        {
            Book = new Book { Title = "Eski", Author = "A", Genre = "B", Stock = 2 },
            Member = new Member { FirstName = "Can", LastName = "Er", Email = "can@ornek.com", IsActive = true },
            BorrowDate = DateTime.Today.AddDays(-3), DueDate = DateTime.Today.AddDays(11)
        });
        var loan = app.Query(c => c.Borrowings.Include(b => b.Book).Single(b => b.Id == loanId));

        await ExpectRedirect(admin.SubmitAsync($"/Borrowings/Edit/{loanId}", new()
        {
            ["Id"] = $"{loanId}", ["BorrowDate"] = "2026-01-05", ["DueDate"] = "2026-01-19", ["ReturnDate"] = "2026-01-10"
        }));
        Assert.Equal(new DateTime(2026, 1, 10), app.Query(c => c.Borrowings.Single(b => b.Id == loanId).ReturnDate));
        Assert.Equal(3, StockOf(loan.Book));

        await ExpectRedirect(admin.SubmitAsync($"/Book/Edit/{loan.BookId}", new()
        {
            ["Id"] = $"{loan.BookId}", ["Title"] = "Yeni", ["Author"] = "A", ["Genre"] = "B", ["Stock"] = "5", ["originalStock"] = "3"
        }));
        Assert.Equal("Yeni", app.Query(c => c.Books.Single(b => b.Id == loan.BookId).Title));
        Assert.Equal(5, StockOf(loan.Book));

        await ExpectRedirect(admin.SubmitAsync($"/Member/Edit/{loan.MemberId}", new()
        {
            ["Id"] = $"{loan.MemberId}", ["FirstName"] = "Can", ["LastName"] = "Er", ["Email"] = "can@ornek.com", ["IsActive"] = "false"
        }));
        Assert.False(app.Query(c => c.Members.Single(m => m.Id == loan.MemberId).IsActive));
    }

    [Fact]
    public async Task Names_AreEncodedEverywhere()
    {
        const string payload = "'\"><script>alert(1)</script>";
        app.Add(new Borrowing
        {
            Book = new Book { Title = payload, Author = payload, Genre = "B" },
            Member = new Member { FirstName = payload, LastName = "X", Email = "xss@ornek.com", IsActive = true },
            BorrowDate = DateTime.Today.AddDays(-30), DueDate = DateTime.Today.AddDays(-10)
        });
        var admin = await app.SignInAsAdminAsync();

        foreach (var url in new[] { "/", "/Book", "/Member", "/Borrowings", "/Report/LateReturns", "/Report/PopularBooks", "/Borrowings/Create" })
        {
            var html = await (await admin.GetAsync(url)).Content.ReadAsStringAsync();
            Assert.DoesNotContain("<script>alert(1)", html);
        }
    }

    [Fact]
    public async Task Reminder_WithoutEmailSettings_TellsTheTruth()
    {
        var loanId = app.Add(new Borrowing
        {
            Book = new Book { Title = "Geç", Author = "A", Genre = "B" },
            Member = new Member { FirstName = "Geç", LastName = "Kalan", Email = "gec@ornek.com", IsActive = true },
            BorrowDate = DateTime.Today.AddDays(-30), DueDate = DateTime.Today.AddDays(-10)
        });
        var admin = await app.SignInAsAdminAsync();

        await ExpectRedirect(admin.SubmitAsync("/Report/LateReturns", [], $"/Borrowings/SendReminder/{loanId}"));

        Assert.Contains("E-posta ayarları yapılmadığı için", await admin.ReadAsync("/Report/LateReturns"));
    }

    private int StockOf(Book book) => app.Query(c => c.Books.Single(b => b.Id == book.Id).Stock);

    private static async Task ExpectRedirect(Task<HttpResponseMessage> request) =>
        Assert.Equal(HttpStatusCode.Redirect, (await request).StatusCode);
}

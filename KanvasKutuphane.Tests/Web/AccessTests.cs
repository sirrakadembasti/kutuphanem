using System.Net;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Tests.Web;

public sealed class AccessTests(LibraryApp app) : IClassFixture<LibraryApp>
{
    public static TheoryData<string> StaffPages => new(
        "/Member", "/Member/Create", "/Borrowings", "/Borrowings/Create", "/Book/Create", "/Admin/Dashboard",
        "/Report/PopularBooks", "/Report/LateReturns", "/Report/MemberBorrowHistory", "/Report/MemberListReport",
        "/Report/BookInventoryReport", "/Report/BorrowedBooksReport", "/Report/ExportMembersToExcel",
        "/Report/ExportBooksToExcel", "/Report/ExportBorrowedBooksToExcel", "/Report/ExportPopularBooksToExcel",
        "/Report/ExportLateReturnsToExcel");

    private static async Task<string> UserInRoleAsync(LibraryApp app, string role)
    {
        var email = $"{Guid.NewGuid():N}@ornek.com";
        await app.AddUserAsync(email, role);
        return email;
    }

    [Theory]
    [MemberData(nameof(StaffPages))]
    public async Task StaffPages_AreOnlyForStaff(string url)
    {
        var anonymous = await app.Anonymous().GetAsync(url);
        Assert.Contains("/Account/Login", anonymous.Headers.Location!.ToString());

        var member = await (await app.SignInAsync(await UserInRoleAsync(app, Roles.Member))).GetAsync(url);
        Assert.Contains("/Account/AccessDenied", member.Headers.Location!.ToString());

        var librarian = await (await app.SignInAsync(await UserInRoleAsync(app, Roles.Librarian))).GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, librarian.StatusCode);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Book")]
    [InlineData("/Account/Login")]
    [InlineData("/Account/Register")]
    public async Task PublicPages_OpenWithoutLogin(string url) => await app.Anonymous().ReadAsync(url);

    [Fact]
    public async Task Librarian_CannotDeleteOrManageUsers()
    {
        var bookId = app.Add(new Book { Title = "Silinmez", Author = "A", Genre = "B", Stock = 1 });
        var librarian = await app.SignInAsync(await UserInRoleAsync(app, Roles.Librarian));

        foreach (var url in new[] { $"/Book/Delete/{bookId}", "/Admin/Users" })
            Assert.Contains("/Account/AccessDenied", (await librarian.GetAsync(url)).Headers.Location!.ToString());

        var post = await librarian.SubmitAsync("/Book/Create", [], $"/Book/Delete/{bookId}");
        Assert.Contains("/Account/AccessDenied", post.Headers.Location!.ToString());
        Assert.True(app.Query(c => c.Books.Any(b => b.Id == bookId)));
    }

    [Fact]
    public async Task Post_WithoutAntiforgeryToken_IsRejected()
    {
        var admin = await app.SignInAsAdminAsync();

        var response = await admin.PostWithoutTokenAsync("/Book/Create",
            new() { ["Title"] = "CSRF", ["Author"] = "A", ["Genre"] = "B", ["Stock"] = "1" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(app.Query(c => c.Books.Any(b => b.Title == "CSRF")));
    }

    [Fact]
    public async Task UnknownPage_ShowsTurkishNotFoundPage()
    {
        var response = await app.Anonymous().GetAsync("/olmayan-sayfa");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Sayfa bulunamadı", WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
    }
}

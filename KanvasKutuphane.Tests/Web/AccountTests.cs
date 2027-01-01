using System.Net;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Tests.Web;

public sealed class AccountTests(LibraryApp app) : IClassFixture<LibraryApp>
{
    private static Dictionary<string, string> Login(string email, string password, string returnUrl = "") =>
        new() { ["Email"] = email, ["Password"] = password, ["ReturnUrl"] = returnUrl };

    private static async Task<string> TextAsync(HttpResponseMessage response) =>
        WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

    [Theory]
    [InlineData("/Member", "/Member")]
    [InlineData("https://kotu-site.example/", "/")]
    public async Task Login_ReturnsOnlyToLocalPages(string returnUrl, string expected)
    {
        var response = await app.Anonymous().SubmitAsync("/Account/Login", Login(LibraryApp.AdminEmail, LibraryApp.Password, returnUrl));

        Assert.Equal(expected, response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Login_ShowsErrorAndLocksAfterFiveFailures()
    {
        await app.AddUserAsync("kilit@ornek.com", Roles.Member);
        var browser = app.Anonymous();

        for (var i = 0; i < 4; i++)
            Assert.Contains("Geçersiz e-posta veya şifre", await TextAsync(await browser.SubmitAsync("/Account/Login", Login("kilit@ornek.com", "Yanlis1"))));
        await browser.SubmitAsync("/Account/Login", Login("kilit@ornek.com", "Yanlis1"));

        var response = await browser.SubmitAsync("/Account/Login", Login("kilit@ornek.com", LibraryApp.Password));
        Assert.Contains("Çok fazla hatalı deneme", await TextAsync(response));
    }

    [Fact]
    public async Task Register_CreatesMemberAccount_ButRequiresTerms()
    {
        var browser = app.Anonymous();
        var form = new Dictionary<string, string>
        {
            ["Email"] = "yeni@ornek.com", ["Password"] = "Sifre123", ["ConfirmPassword"] = "Sifre123", ["AcceptTerms"] = "false"
        };

        Assert.Contains("kullanım şartlarını kabul edin", await TextAsync(await browser.SubmitAsync("/Account/Register", form)));

        form["AcceptTerms"] = "true";
        Assert.Equal(HttpStatusCode.Redirect, (await browser.SubmitAsync("/Account/Register", form)).StatusCode);
        Assert.Contains("henüz bir üye kaydına bağlanmamış", await browser.ReadAsync("/Account/MyBorrowings"));
    }

    [Fact]
    public async Task ChangePassword_ReplacesOldPassword()
    {
        await app.AddUserAsync("parola@ornek.com", Roles.Member);
        var browser = await app.SignInAsync("parola@ornek.com");

        var wrong = await browser.SubmitAsync("/Account/ChangePassword",
            new() { ["CurrentPassword"] = "Yanlis1", ["NewPassword"] = "Yepyeni1", ["ConfirmPassword"] = "Yepyeni1" });
        Assert.Contains("Mevcut şifre yanlış", await TextAsync(wrong));

        var changed = await browser.SubmitAsync("/Account/ChangePassword",
            new() { ["CurrentPassword"] = LibraryApp.Password, ["NewPassword"] = "Yepyeni1", ["ConfirmPassword"] = "Yepyeni1" });
        Assert.Equal(HttpStatusCode.Redirect, changed.StatusCode);

        var login = await app.Anonymous().SubmitAsync("/Account/Login", Login("parola@ornek.com", "Yepyeni1"));
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
    }

    [Fact]
    public async Task MyBorrowings_ShowsOnlyOwnLoans()
    {
        var accountId = await app.AddUserAsync("okur@ornek.com", Roles.Member);
        var mine = app.Add(new Member { FirstName = "Okur", LastName = "Bir", Email = "okur@ornek.com", IsActive = true, AppUserId = accountId });
        var other = app.Add(new Member { FirstName = "Baska", LastName = "Uye", Email = "baska@ornek.com", IsActive = true });
        foreach (var (memberId, title) in new[] { (mine, "Benim Kitabım"), (other, "Başkasının Kitabı") })
        {
            app.Add(new Borrowing
            {
                Book = new Book { Title = title, Author = "A", Genre = "B" },
                MemberId = memberId, BorrowDate = DateTime.Today, DueDate = DateTime.Today
            });
        }

        var page = await (await app.SignInAsync("okur@ornek.com")).ReadAsync("/Account/MyBorrowings");

        Assert.Contains("Benim Kitabım", page);
        Assert.DoesNotContain("Başkasının Kitabı", page);
    }

    [Fact]
    public async Task Admin_CanChangeOthersRoleButNotOwn()
    {
        var userId = await app.AddUserAsync("terfi@ornek.com", Roles.Member);
        var adminId = app.Query(c => c.Users.Single(u => u.Email == LibraryApp.AdminEmail).Id);
        var admin = await app.SignInAsAdminAsync();

        await admin.SubmitAsync("/Admin/Users", new() { ["id"] = userId, ["role"] = Roles.Librarian }, "/Admin/SetRole");
        await admin.SubmitAsync("/Admin/Users", new() { ["id"] = adminId, ["role"] = Roles.Member }, "/Admin/SetRole");

        await (await app.SignInAsync("terfi@ornek.com")).ReadAsync("/Member");
        await (await app.SignInAsAdminAsync()).ReadAsync("/Admin/Users");
    }
}

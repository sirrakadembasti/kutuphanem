using System.Net;
using System.Text.RegularExpressions;
using KanvasKutuphane.DataAccess;
using KanvasKutuphane.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace KanvasKutuphane.Tests.Web;

/// <summary>Uygulamayı geçici bir veritabanıyla, gerçek açılış kodunu kullanarak çalıştırır.</summary>
public sealed class LibraryApp : WebApplicationFactory<Program>
{
    public const string AdminEmail = "yonetici@ornek.com";
    public const string Password = "Deneme123";

    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"kutuphane-test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_databasePath}");
        builder.UseSetting("AdminUser:Email", AdminEmail);
        builder.UseSetting("AdminUser:Password", Password);
    }

    public Browser Anonymous() => new(CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false }));

    public async Task<Browser> SignInAsync(string email)
    {
        var browser = Anonymous();
        var response = await browser.SubmitAsync("/Account/Login", new() { ["Email"] = email, ["Password"] = Password });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return browser;
    }

    public Task<Browser> SignInAsAdminAsync() => SignInAsync(AdminEmail);

    public async Task<string> AddUserAsync(string email, string role)
    {
        using var scope = Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = new AppUser { UserName = email, Email = email };
        Assert.True((await users.CreateAsync(user, Password)).Succeeded);
        Assert.True((await users.AddToRoleAsync(user, role)).Succeeded);
        return user.Id;
    }

    public T Query<T>(Func<KanvasKutuphaneContext, T> query)
    {
        using var scope = Services.CreateScope();
        return query(scope.ServiceProvider.GetRequiredService<KanvasKutuphaneContext>());
    }

    public int Add(object entity) => Query(context =>
    {
        context.Add(entity);
        context.SaveChanges();
        return (int)entity.GetType().GetProperty("Id")!.GetValue(entity)!;
    });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(_databasePath);
    }
}

public sealed partial class Browser(HttpClient client)
{
    public Task<HttpResponseMessage> GetAsync(string url) => client.GetAsync(url);

    public async Task<string> ReadAsync(string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }

    public Task<HttpResponseMessage> PostWithoutTokenAsync(string url, Dictionary<string, string> fields) =>
        client.PostAsync(url, new FormUrlEncodedContent(fields));

    /// <summary>Sayfayı açar, güvenlik belirtecini alır ve formu gönderir.</summary>
    public async Task<HttpResponseMessage> SubmitAsync(string pageUrl, Dictionary<string, string> fields, string postUrl = null)
    {
        var token = TokenPattern().Match(await ReadAsync(pageUrl)).Groups[1].Value;
        return await PostWithoutTokenAsync(postUrl ?? pageUrl, new(fields) { ["__RequestVerificationToken"] = token });
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\".*?value=\"([^\"]+)\"")]
    private static partial Regex TokenPattern();
}

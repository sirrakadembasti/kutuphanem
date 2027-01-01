using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Tests.Services;

public sealed class MemberManagerTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    private static Member NewMember(string email) =>
        new() { FirstName = "Ayşe", LastName = "Kaya", Email = email, IsActive = true };

    [Fact]
    public async Task Add_WithoutJoinDate_UsesToday()
    {
        await _db.Members().AddAsync(NewMember("ayse@ornek.com"));

        var member = Assert.Single(await _db.Members().GetAllAsync());
        Assert.Equal(DateTime.Today, member.JoinDate);
        Assert.True(member.IsActive);
    }

    [Fact]
    public async Task Add_WithUsedEmail_IsRejected()
    {
        _db.AddMember(email: "ali@ornek.com");

        await Assert.ThrowsAsync<BusinessRuleException>(() => _db.Members().AddAsync(NewMember("ALI@ornek.com")));
    }

    [Fact]
    public async Task Update_LegacyDuplicateEmail_CanStillBeEdited()
    {
        _db.AddMember(email: "ayni@ornek.com");
        var member = _db.AddMember(email: "ayni@ornek.com");
        member.FirstName = "Veli";

        await _db.Members().UpdateAsync(member);

        Assert.Equal("Veli", (await _db.Members().GetByIdAsync(member.Id)).FirstName);
    }

    [Fact]
    public async Task Update_WithoutJoinDate_KeepsExistingDate()
    {
        var member = _db.AddMember();
        var joined = member.JoinDate;
        member.JoinDate = default;

        await _db.Members().UpdateAsync(member);

        Assert.Equal(joined, (await _db.Members().GetByIdAsync(member.Id)).JoinDate);
    }

    [Fact]
    public async Task Account_CanBeLinkedToOnlyOneMember()
    {
        _db.Save(new AppUser { Id = "hesap", UserName = "u", Email = "u@ornek.com" });
        var first = NewMember("bir@ornek.com");
        first.AppUserId = "hesap";
        await _db.Members().AddAsync(first);
        var second = NewMember("iki@ornek.com");
        second.AppUserId = "hesap";

        await Assert.ThrowsAsync<BusinessRuleException>(() => _db.Members().AddAsync(second));
        Assert.Equal("bir@ornek.com", (await _db.Members().GetByAppUserIdAsync("hesap")).Email);
    }

    [Fact]
    public async Task Delete_WithActiveLoan_IsRejectedAndLoanSurvives()
    {
        var member = _db.AddMember();
        _db.AddBorrowing(_db.AddBook(), member, DateTime.Today);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _db.Members().DeleteAsync(member.Id));

        Assert.Single(await _db.Borrowings().GetAllAsync());
    }
}

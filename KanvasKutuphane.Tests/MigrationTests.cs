using KanvasKutuphane.DataAccess;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace KanvasKutuphane.Tests;

public class MigrationTests
{
    [Fact]
    public void UpgradingOldDatabase_KeepsDataAndActivatesMembers()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var context = new KanvasKutuphaneContext(
            new DbContextOptionsBuilder<KanvasKutuphaneContext>().UseSqlite(connection).Options);

        context.GetService<IMigrator>().Migrate("20250523084511_AddIdentityTables");
        context.Database.ExecuteSqlRaw("""
            INSERT INTO Books (Id, Title, Author, Genre, Stock) VALUES (1, 'Sefiller', 'Hugo', 'Roman', 3);
            INSERT INTO Members (Id, FirstName, LastName, Email, JoinDate, IsActive) VALUES (1, 'Ali', 'Ak', 'ali@ornek.com', '0001-01-01 00:00:00', 0);
            INSERT INTO Borrowings (Id, BookId, MemberId, BorrowDate, DueDate) VALUES (1, 1, 1, '2025-05-30 12:05:41', '2025-06-13 12:05:41');
            """);

        context.Database.Migrate();

        var loan = context.Borrowings.Include(b => b.Book).Include(b => b.Member).Single();
        Assert.Equal("Sefiller", loan.Book.Title);
        Assert.Equal(new DateTime(2025, 6, 13, 12, 5, 41), loan.DueDate);
        Assert.True(loan.Member.IsActive);
        Assert.Equal("Bilinmiyor", loan.Member.JoinDateText);
    }
}

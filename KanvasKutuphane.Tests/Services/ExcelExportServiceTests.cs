using KanvasKutuphane.Business.Services;
using OfficeOpenXml;

namespace KanvasKutuphane.Tests.Services;

public sealed class ExcelExportServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    private ExcelExportService Service() => new(_db.Books(), _db.Members(), _db.Borrowings());

    private static ExcelWorksheet Open(byte[] content) =>
        new ExcelPackage(new MemoryStream(content)).Workbook.Worksheets[0];

    [Fact]
    public async Task Exports_ContainTheRecords()
    {
        var book = _db.AddBook(title: "Suç ve Ceza");
        _db.AddBorrowing(book, _db.AddMember(), DateTime.Today.AddDays(-20));

        Assert.Equal("Suç ve Ceza", Open(await Service().ExportBooksToExcelAsync()).Cells[2, 2].Text);
        Assert.Equal("Demir", Open(await Service().ExportMembersToExcelAsync()).Cells[2, 3].Text);
        Assert.Equal("Suç ve Ceza", Open(await Service().ExportPopularBooksToExcelAsync()).Cells[2, 2].Text);
        Assert.Equal("Ali Demir", Open(await Service().ExportBorrowedBooksToExcelAsync()).Cells[2, 3].Text);

        var late = Open(await Service().ExportLateReturnsToExcelAsync());
        Assert.Equal(20d, late.Cells[2, 6].GetValue<double>());
        Assert.Equal("Acil Gecikme", late.Cells[2, 7].Text);
        Assert.Equal(DateTime.Today.AddDays(-20), late.Cells[2, 5].GetValue<DateTime>());
    }

    [Fact]
    public async Task Export_WithNoRecords_StillHasHeaders() =>
        Assert.Equal("Kitap ID", Open(await Service().ExportBooksToExcelAsync()).Cells[1, 1].Text);
}

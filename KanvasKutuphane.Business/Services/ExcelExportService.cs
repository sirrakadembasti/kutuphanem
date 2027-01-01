using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KanvasKutuphane.Entities.Models;
using OfficeOpenXml;

namespace KanvasKutuphane.Business.Services
{
    public class ExcelExportService : IExcelExportService
    {
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly IBorrowingService _borrowingService;

        static ExcelExportService()
        {
            // EPPlus bu lisansla yalnızca ticari olmayan kullanımda ücretsizdir.
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public ExcelExportService(IBookService bookService, IMemberService memberService, IBorrowingService borrowingService)
        {
            _bookService = bookService;
            _memberService = memberService;
            _borrowingService = borrowingService;
        }

        public async Task<byte[]> ExportMembersToExcelAsync() => CreateSheet(
            "Üye Listesi",
            new[] { "Üye ID", "Ad", "Soyad", "E-posta", "Telefon", "Kayıt Tarihi", "Durum" },
            (await _memberService.GetAllAsync()).Select(m => new object[]
            {
                m.Id, m.FirstName, m.LastName, m.Email, m.Phone ?? "Belirtilmemiş",
                m.JoinDate == default ? m.JoinDateText : m.JoinDate, m.IsActive ? "Aktif" : "Pasif"
            }));

        public async Task<byte[]> ExportBooksToExcelAsync() => CreateSheet(
            "Kitap Envanteri",
            new[] { "Kitap ID", "Başlık", "Yazar", "Tür", "Stok Miktarı", "Durum" },
            (await _bookService.GetAllAsync()).Select(b => new object[]
            {
                b.Id, b.Title, b.Author, b.Genre, b.Stock, b.Stock > 0 ? "Mevcut" : "Stokta Yok"
            }));

        public async Task<byte[]> ExportBorrowedBooksToExcelAsync() =>
            CreateBorrowingSheet("Ödünç Verilen Kitaplar", await _borrowingService.GetActiveAsync());

        public async Task<byte[]> ExportLateReturnsToExcelAsync() =>
            CreateBorrowingSheet("Geciken İadeler",
                (await _borrowingService.GetOverdueAsync()).OrderByDescending(b => b.DaysLate));

        public async Task<byte[]> ExportPopularBooksToExcelAsync(int count = 10) => CreateSheet(
            "Popüler Kitaplar",
            new[] { "Sıra", "Kitap Başlığı", "Yazar", "Ödünç Alınma Sayısı" },
            (await _borrowingService.GetMostBorrowedBooksAsync(count)).Select((b, i) => new object[]
            {
                i + 1, b.Title, b.Author, b.BorrowCount
            }));

        private static byte[] CreateBorrowingSheet(string name, IEnumerable<Borrowing> borrowings) => CreateSheet(
            name,
            new[] { "Ödünç ID", "Kitap Başlığı", "Üye Adı", "Ödünç Tarihi", "Teslim Tarihi", "Gecikme (Gün)", "Durum" },
            borrowings.Select(b => new object[]
            {
                b.Id, b.Book.Title, b.Member.FullName, b.BorrowDate.Date, b.DueDate.Date, b.DaysLate, b.StatusText
            }));

        private static byte[] CreateSheet(string name, string[] headers, IEnumerable<object[]> rows)
        {
            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add(name);

            for (var column = 0; column < headers.Length; column++)
                sheet.Cells[1, column + 1].Value = headers[column];
            sheet.Cells[1, 1, 1, headers.Length].Style.Font.Bold = true;

            var row = 2;
            foreach (var values in rows)
            {
                for (var column = 0; column < values.Length; column++)
                {
                    var cell = sheet.Cells[row, column + 1];
                    cell.Value = values[column];
                    if (values[column] is DateTime)
                        cell.Style.Numberformat.Format = "dd.mm.yyyy";
                }
                row++;
            }

            sheet.Cells.AutoFitColumns();
            return package.GetAsByteArray();
        }
    }
}

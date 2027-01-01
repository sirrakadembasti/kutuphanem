using KanvasKutuphane.Business.Services;
using KanvasKutuphane.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanvasKutuphane.Web.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class ReportController : Controller
    {
        private const int PopularBookCount = 10;

        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly IBorrowingService _borrowingService;
        private readonly IExcelExportService _excelExportService;

        public ReportController(
            IBookService bookService,
            IMemberService memberService,
            IBorrowingService borrowingService,
            IExcelExportService excelExportService)
        {
            _bookService = bookService;
            _memberService = memberService;
            _borrowingService = borrowingService;
            _excelExportService = excelExportService;
        }

        public async Task<IActionResult> PopularBooks() =>
            View(await _borrowingService.GetMostBorrowedBooksAsync(PopularBookCount));

        public async Task<IActionResult> LateReturns() => View(await _borrowingService.GetOverdueAsync());

        public async Task<IActionResult> BorrowedBooksReport() => View(await _borrowingService.GetActiveAsync());

        public async Task<IActionResult> MemberListReport() => View(await _memberService.GetAllAsync());

        public async Task<IActionResult> BookInventoryReport() => View(await _bookService.GetAllAsync());

        public async Task<IActionResult> MemberBorrowHistory(int? memberId)
        {
            ViewBag.Members = (await _memberService.GetAllAsync()).OrderBy(m => m.FullName).ToList();
            ViewBag.MemberId = memberId;
            return View(memberId == null ? null : await _borrowingService.GetByMemberIdAsync(memberId.Value));
        }

        public async Task<IActionResult> ExportMembersToExcel() =>
            Excel(await _excelExportService.ExportMembersToExcelAsync(), "Uye_Listesi");

        public async Task<IActionResult> ExportBooksToExcel() =>
            Excel(await _excelExportService.ExportBooksToExcelAsync(), "Kitap_Envanteri");

        public async Task<IActionResult> ExportBorrowedBooksToExcel() =>
            Excel(await _excelExportService.ExportBorrowedBooksToExcelAsync(), "Odunc_Verilen_Kitaplar");

        public async Task<IActionResult> ExportPopularBooksToExcel() =>
            Excel(await _excelExportService.ExportPopularBooksToExcelAsync(PopularBookCount), "Populer_Kitaplar");

        public async Task<IActionResult> ExportLateReturnsToExcel() =>
            Excel(await _excelExportService.ExportLateReturnsToExcelAsync(), "Geciken_Iadeler");

        private FileContentResult Excel(byte[] content, string name) => File(
            content,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
}

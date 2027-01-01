using System.Diagnostics;
using KanvasKutuphane.Business.Services;
using KanvasKutuphane.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace KanvasKutuphane.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly IBorrowingService _borrowingService;

        public HomeController(IBookService bookService, IMemberService memberService, IBorrowingService borrowingService)
        {
            _bookService = bookService;
            _memberService = memberService;
            _borrowingService = borrowingService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalBooks = await _bookService.GetTotalBookCountAsync();
            ViewBag.TotalMembers = await _memberService.GetTotalMemberCountAsync();
            ViewBag.ActiveLoans = await _borrowingService.GetActiveLoanCountAsync();
            ViewBag.OverdueLoans = await _borrowingService.GetOverdueLoanCountAsync();

            return View(await _bookService.GetRecentBooksAsync(5));
        }

        // Hata, belirteci eksik bir POST isteğinden de gelebilir; burada yeniden denetlenmemeli.
        [IgnoreAntiforgeryToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Error(int? code)
        {
            var (title, message) = code switch
            {
                404 => ("Sayfa bulunamadı", "Aradığınız sayfa ya da kayıt yok; silinmiş veya adresi değişmiş olabilir."),
                400 => ("İstek geçersiz", "Form süresi dolmuş olabilir. Geri dönüp sayfayı yenileyin ve tekrar deneyin."),
                _ => ("Bir hata oluştu", "İşleminiz tamamlanamadı. Lütfen tekrar deneyin.")
            };
            return View(new ErrorViewModel
            {
                Title = title,
                Message = message,
                RequestId = code == null ? Activity.Current?.Id ?? HttpContext.TraceIdentifier : null
            });
        }
    }
}

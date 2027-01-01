using KanvasKutuphane.Business.Services;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KanvasKutuphane.Web.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class BorrowingsController : Controller
    {
        private readonly IBorrowingService _borrowingService;
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly IEmailService _emailService;
        private readonly ILogger<BorrowingsController> _logger;

        public BorrowingsController(
            IBorrowingService borrowingService,
            IBookService bookService,
            IMemberService memberService,
            IEmailService emailService,
            ILogger<BorrowingsController> logger)
        {
            _borrowingService = borrowingService;
            _bookService = bookService;
            _memberService = memberService;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<IActionResult> Index() => View(await _borrowingService.GetAllAsync());

        [HttpGet]
        public Task<IActionResult> Create(int? bookId, int? memberId) => LendFormAsync(new LendViewModel
        {
            BookId = bookId,
            MemberId = memberId,
            DueDate = DateTime.Today.AddDays(BorrowingManager.DefaultLoanDays)
        });

        [HttpPost]
        public async Task<IActionResult> Create(LendViewModel model)
        {
            if (!ModelState.IsValid)
                return await LendFormAsync(model);

            try
            {
                await _borrowingService.LendAsync(model.BookId!.Value, model.MemberId!.Value, model.DueDate!.Value);
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return await LendFormAsync(model);
            }

            TempData["SuccessMessage"] = "Kitap ödünç verildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Return(int id, string? returnUrl)
        {
            await TryAsync(() => _borrowingService.ReturnAsync(id), "Kitap iade alındı.");
            return BackTo(returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> SendReminder(int id)
        {
            var borrowing = await _borrowingService.GetByIdAsync(id);
            if (borrowing == null) return NotFound();

            if (!borrowing.IsOverdue)
            {
                TempData["ErrorMessage"] = "Bu ödünç gecikmiş değil; hatırlatma gönderilmedi.";
            }
            else if (!_emailService.IsConfigured)
            {
                TempData["ErrorMessage"] = "E-posta ayarları yapılmadığı için hatırlatma gönderilemedi.";
            }
            else
            {
                try
                {
                    await _emailService.SendAsync(
                        borrowing.Member.Email,
                        "Kitap iade hatırlatması",
                        $"Sayın {borrowing.Member.FullName},\n\n" +
                        $"Ödünç aldığınız \"{borrowing.Book.Title}\" kitabının teslim tarihi {borrowing.DueDate:dd.MM.yyyy} idi " +
                        $"({borrowing.DaysLate} gün gecikti). Kitabı en kısa sürede iade etmenizi rica ederiz.\n\nKanvas Kütüphane");
                    TempData["SuccessMessage"] = $"{borrowing.Member.FullName} adlı üyeye hatırlatma gönderildi.";
                }
                catch (Exception ex) when (ex is System.Net.Mail.SmtpException or FormatException)
                {
                    _logger.LogError(ex, "Hatırlatma gönderilemedi (ödünç {BorrowingId})", id);
                    TempData["ErrorMessage"] = "Hatırlatma gönderilemedi. E-posta ayarlarını kontrol edin.";
                }
            }

            return RedirectToAction("LateReturns", "Report");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var borrowing = await _borrowingService.GetByIdAsync(id);
            if (borrowing == null) return NotFound();

            ViewBag.Borrowing = borrowing;
            return View(new BorrowingEditViewModel
            {
                Id = id,
                BorrowDate = borrowing.BorrowDate,
                DueDate = borrowing.DueDate,
                ReturnDate = borrowing.ReturnDate
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BorrowingEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _borrowingService.UpdateAsync(model.Id, model.BorrowDate!.Value, model.DueDate!.Value, model.ReturnDate);
                    TempData["SuccessMessage"] = "Ödünç kaydı güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (BusinessRuleException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            var borrowing = await _borrowingService.GetByIdAsync(model.Id);
            if (borrowing == null) return NotFound();
            ViewBag.Borrowing = borrowing;
            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var borrowing = await _borrowingService.GetByIdAsync(id);
            return borrowing == null ? NotFound() : View(borrowing);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await TryAsync(() => _borrowingService.DeleteAsync(id), "Ödünç kaydı silindi.");
            return RedirectToAction(nameof(Index));
        }

        private async Task TryAsync(Func<Task> action, string successMessage)
        {
            try
            {
                await action();
                TempData["SuccessMessage"] = successMessage;
            }
            catch (BusinessRuleException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
        }

        private IActionResult BackTo(string? returnUrl) =>
            Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));

        private async Task<IActionResult> LendFormAsync(LendViewModel model)
        {
            var members = (await _memberService.GetAllAsync())
                .Where(m => m.IsActive)
                .OrderBy(m => m.FullName)
                .Select(m => new { m.Id, Text = $"{m.FullName} ({m.Email})" });
            var books = (await _bookService.GetAllAsync())
                .Where(b => b.Stock > 0)
                .OrderBy(b => b.Title)
                .Select(b => new { b.Id, Text = $"{b.Title} - {b.Author} ({b.Stock} adet)" });

            ViewBag.Members = new SelectList(members, "Id", "Text");
            ViewBag.Books = new SelectList(books, "Id", "Text");
            return View(model);
        }
    }
}

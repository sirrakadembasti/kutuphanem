using KanvasKutuphane.Business.Services;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KanvasKutuphane.Web.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class AdminController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly IBorrowingService _borrowingService;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(
            IBookService bookService,
            IMemberService memberService,
            IBorrowingService borrowingService,
            UserManager<AppUser> userManager)
        {
            _bookService = bookService;
            _memberService = memberService;
            _borrowingService = borrowingService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalBooks = await _bookService.GetTotalBookCountAsync();
            ViewBag.ActiveMembers = await _memberService.GetActiveMemberCountAsync();
            ViewBag.BorrowedBooks = await _borrowingService.GetActiveLoanCountAsync();
            ViewBag.OverdueReturns = await _borrowingService.GetOverdueLoanCountAsync();

            return View();
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Users()
        {
            var admins = await GetIdsInRoleAsync(Roles.Admin);
            var librarians = await GetIdsInRoleAsync(Roles.Librarian);

            var users = await _userManager.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
            return View(users.Select(u => new UserListItemViewModel(
                u.Id,
                u.Email!,
                admins.Contains(u.Id) ? Roles.Admin : librarians.Contains(u.Id) ? Roles.Librarian : Roles.Member)).ToList());
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> SetRole(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || !Roles.All.Contains(role))
                return NotFound();

            // Yönetici kendi yetkisini kaldıramaz; böylece sistemde her zaman en az bir yönetici kalır.
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = "Kendi rolünüzü değiştiremezsiniz.";
                return RedirectToAction(nameof(Users));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(role))
                await _userManager.AddToRoleAsync(user, role);
            await _userManager.RemoveFromRolesAsync(user, currentRoles.Where(r => r != role));
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["SuccessMessage"] = $"{user.Email} kullanıcısının rolü \"{role}\" olarak değiştirildi.";
            return RedirectToAction(nameof(Users));
        }

        private async Task<HashSet<string>> GetIdsInRoleAsync(string role) =>
            (await _userManager.GetUsersInRoleAsync(role)).Select(u => u.Id).ToHashSet();
    }
}

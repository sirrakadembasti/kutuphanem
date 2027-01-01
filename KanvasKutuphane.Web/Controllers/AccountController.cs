using KanvasKutuphane.Business.Services;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KanvasKutuphane.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IMemberService _memberService;
        private readonly IBorrowingService _borrowingService;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IMemberService memberService,
            IBorrowingService borrowingService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _memberService = memberService;
            _borrowingService = borrowingService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl) => View(new LoginViewModel { ReturnUrl = returnUrl });

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                return Url.IsLocalUrl(model.ReturnUrl)
                    ? LocalRedirect(model.ReturnUrl)
                    : RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", result.IsLockedOut
                ? "Çok fazla hatalı deneme yapıldı. Lütfen 5 dakika sonra tekrar deneyin."
                : "Geçersiz e-posta veya şifre.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!model.AcceptTerms)
                ModelState.AddModelError(nameof(model.AcceptTerms), "Devam etmek için kullanım şartlarını kabul edin.");
            if (!ModelState.IsValid)
                return View(model);

            // E-posta doğrulaması yapılmıyor; bu yüzden hesap hiçbir üye kaydına kendiliğinden bağlanmaz.
            var user = new AppUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, Roles.Member);
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["SuccessMessage"] = "Hesabınız oluşturuldu. Hoş geldiniz!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["SuccessMessage"] = "Şifreniz değiştirildi.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MyBorrowings()
        {
            var member = await _memberService.GetByAppUserIdAsync(_userManager.GetUserId(User)!);
            return View(member == null ? null : await _borrowingService.GetByMemberIdAsync(member.Id));
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        private void AddErrors(IdentityResult result)
        {
            foreach (var description in result.Errors.Select(e => e.Description).Distinct())
                ModelState.AddModelError("", description);
        }
    }
}

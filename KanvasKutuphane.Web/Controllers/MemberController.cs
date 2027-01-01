using KanvasKutuphane.Business.Services;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KanvasKutuphane.Web.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly UserManager<AppUser> _userManager;

        public MemberController(IMemberService memberService, UserManager<AppUser> userManager)
        {
            _memberService = memberService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index() => View(await _memberService.GetAllAsync());

        public async Task<IActionResult> Details(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            if (member == null) return NotFound();

            if (member.AppUserId != null)
                ViewBag.AccountEmail = (await _userManager.FindByIdAsync(member.AppUserId))?.Email;
            return View(member);
        }

        [HttpGet]
        public Task<IActionResult> Create() => FormAsync(new MemberFormViewModel { JoinDate = DateTime.Today });

        [HttpPost]
        public Task<IActionResult> Create(MemberFormViewModel model) =>
            SaveAsync(model, m => _memberService.AddAsync(m.ToMember()), "eklendi");

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            return member == null ? NotFound() : await FormAsync(MemberFormViewModel.From(member));
        }

        [HttpPost]
        public Task<IActionResult> Edit(MemberFormViewModel model) =>
            SaveAsync(model, m => _memberService.UpdateAsync(m.ToMember()), "güncellendi");

        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            return member == null ? NotFound() : View(member);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _memberService.DeleteAsync(id);
                TempData["SuccessMessage"] = "Üye silindi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> SaveAsync(MemberFormViewModel model, Func<MemberFormViewModel, Task> save, string result)
        {
            if (model.AppUserId != null && await _userManager.FindByIdAsync(model.AppUserId) == null)
                ModelState.AddModelError(nameof(model.AppUserId), "Seçilen kullanıcı hesabı bulunamadı.");

            if (!ModelState.IsValid)
                return await FormAsync(model);

            try
            {
                await save(model);
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return await FormAsync(model);
            }

            TempData["SuccessMessage"] = $"{model.FirstName} {model.LastName} {result}.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> FormAsync(MemberFormViewModel model)
        {
            // Yalnızca üye rolündeki ve başka üyeye bağlı olmayan hesaplar seçilebilir.
            var linked = (await _memberService.GetAllAsync())
                .Where(m => m.AppUserId != null && m.Id != model.Id)
                .Select(m => m.AppUserId)
                .ToHashSet();
            var accounts = (await _userManager.GetUsersInRoleAsync(Roles.Member))
                .Where(u => !linked.Contains(u.Id))
                .OrderBy(u => u.Email);

            ViewBag.Accounts = new SelectList(accounts, nameof(AppUser.Id), nameof(AppUser.Email));
            return View(model);
        }
    }
}

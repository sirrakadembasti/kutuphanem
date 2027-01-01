using KanvasKutuphane.Business.Services;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanvasKutuphane.Web.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index() => View(await _bookService.GetAllAsync());

        [AllowAnonymous]
        public Task<IActionResult> Details(int id) => ViewBookAsync(id);

        [HttpGet]
        public IActionResult Create() => View(new Book { Stock = 1 });

        [HttpPost]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid)
                return View(book);

            await _bookService.AddAsync(book);
            TempData["SuccessMessage"] = $"\"{book.Title}\" eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound();

            ViewBag.OriginalStock = book.Stock;
            return View(book);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Book book, int originalStock)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _bookService.UpdateAsync(book, originalStock);
                    TempData["SuccessMessage"] = $"\"{book.Title}\" güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (BusinessRuleException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.OriginalStock = originalStock;
            return View(book);
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        public Task<IActionResult> Delete(int id) => ViewBookAsync(id);

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _bookService.DeleteAsync(id);
                TempData["SuccessMessage"] = "Kitap silindi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> ViewBookAsync(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            return book == null ? NotFound() : View(book);
        }
    }
}

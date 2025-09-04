
using Microsoft.AspNetCore.Mvc;
using GreenPlateMVC.Data;
using Microsoft.EntityFrameworkCore;

namespace GreenPlateMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index() => View();

        public IActionResult Features() => View();

        public async Task<IActionResult> Impact()
        {
            var totalBookings = await _db.MealBookings.CountAsync();
            var totalWasteRice = await _db.WasteLogs.SumAsync(w => (double?)w.RiceKg) ?? 0;
            var totalWasteCurry = await _db.WasteLogs.SumAsync(w => (double?)w.CurryLitres) ?? 0;
            var totalWasteRoti = await _db.WasteLogs.SumAsync(w => (int?)w.RotiCount) ?? 0;

            ViewBag.TotalBookings = totalBookings;
            ViewBag.TotalWasteRice = totalWasteRice;
            ViewBag.TotalWasteCurry = totalWasteCurry;
            ViewBag.TotalWasteRoti = totalWasteRoti;
            return View();
        }

        [HttpGet]
        public IActionResult Contact() => View();

        [HttpPost]
        public async Task<IActionResult> Contact(Models.ContactMessage model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.ContactMessages.Add(model);
            await _db.SaveChangesAsync();
            TempData["ContactSuccess"] = "Thanks! We'll get back to you soon.";
            return RedirectToAction(nameof(Contact));
        }
    }
}

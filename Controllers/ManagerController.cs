
using System.Security.Claims;
using GreenPlateMVC.Data;
using GreenPlateMVC.Models;
using GreenPlateMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenPlateMVC.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly AppDbContext _db;
        public ManagerController(AppDbContext db) { _db = db; }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Dashboard()
        {
            var today = DateTime.Today;
            var mealType = DateTime.Now.TimeOfDay < new TimeSpan(15,0,0) ? MealType.Lunch : MealType.Dinner;

            var bookings = await _db.MealBookings
                .Where(b => b.MealDate == today && b.MealType == mealType)
                .ToListAsync();

            var vm = new ManagerDashboardViewModel
            {
                Title = $"Today's Forecast ({mealType})",
                TotalBookings = bookings.Count,
                SmallCount = bookings.Count(b => b.Portion == PortionSize.Small),
                MediumCount = bookings.Count(b => b.Portion == PortionSize.Medium),
                LargeCount = bookings.Count(b => b.Portion == PortionSize.Large)
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult WasteLog() => View(new WasteLog { Date = DateTime.Today });

        [HttpPost]
        public async Task<IActionResult> WasteLog(WasteLog model)
        {
            if (!ModelState.IsValid) return View(model);
            model.ManagerId = CurrentUserId;
            _db.WasteLogs.Add(model);
            await _db.SaveChangesAsync();
            TempData["WasteSaved"] = "Waste log saved.";
            return RedirectToAction(nameof(WasteLog));
        }

        public async Task<IActionResult> Analytics()
        {
            var last7 = DateTime.Today.AddDays(-6);
            var logs = await _db.WasteLogs
                .Where(w => w.Date >= last7)
                .OrderBy(w => w.Date)
                .ToListAsync();

            // prepare basic series for chart
            ViewBag.Dates = logs.Select(l => l.Date.ToString("dd MMM")).ToArray();
            ViewBag.Rice = logs.Select(l => l.RiceKg).ToArray();
            ViewBag.Curry = logs.Select(l => l.CurryLitres).ToArray();
            ViewBag.Roti = logs.Select(l => (double)l.RotiCount).ToArray();

            // Simple "insight"
            var avgRice = logs.Any() ? logs.Average(l => l.RiceKg) : 0;
            ViewBag.Insight = avgRice > 6 ? "Cook ~10% less rice on weekdays." : "Rice waste within target.";

            return View();
        }
    }
}

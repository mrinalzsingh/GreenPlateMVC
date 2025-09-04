
using System.Security.Claims;
using GreenPlateMVC.Data;
using GreenPlateMVC.Models;
using GreenPlateMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenPlateMVC.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;
        public StudentController(AppDbContext db) { _db = db; }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var today = DateTime.Today;
            var weekStart = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
            var bookingsThisWeek = await _db.MealBookings
                .Where(b => b.StudentId == CurrentUserId && b.MealDate >= weekStart && b.MealDate <= weekStart.AddDays(6))
                .CountAsync();

            // heuristic: each booking ~0.2 plate saved
            var platesSaved = Math.Round(bookingsThisWeek * 0.2, 1);

            ViewBag.BookingsThisWeek = bookingsThisWeek;
            ViewBag.PlatesSaved = platesSaved;

            return View(new BookMealViewModel
            {
                MealDate = today,
                MealType = GetNextMealTypeByTime(),
                Portion = PortionSize.Medium
            });
        }

        private MealType GetNextMealTypeByTime()
        {
            var now = DateTime.Now.TimeOfDay;
            // Lunch ~1 PM, Dinner ~8 PM; choose next
            return now < new TimeSpan(15, 0, 0) ? MealType.Lunch : MealType.Dinner;
        }

        [HttpPost]
        public async Task<IActionResult> BookMeal(BookMealViewModel vm)
        {
            if (!ModelState.IsValid) return View("Dashboard", vm);

            // booking closes 2 hours before mealtime
            var cutoff = vm.MealType == MealType.Lunch ? new TimeSpan(11, 0, 0) : new TimeSpan(18, 0, 0);
            if (vm.MealDate.Date == DateTime.Today && DateTime.Now.TimeOfDay > cutoff)
            {
                vm.Message = "Booking closed for this mealtime (closes 2 hours before).";
                return View("Dashboard", vm);
            }

            var booking = new MealBooking
            {
                StudentId = CurrentUserId,
                MealDate = vm.MealDate.Date,
                MealType = vm.MealType,
                Portion = vm.Portion,
                Status = "Confirmed",
                CreatedAt = DateTime.UtcNow
            };
            _db.MealBookings.Add(booking);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Confirmation), new { id = booking.Id });
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var booking = await _db.MealBookings.Include(b => b.Student).FirstOrDefaultAsync(b => b.Id == id && b.StudentId == CurrentUserId);
            if (booking == null) return RedirectToAction(nameof(Dashboard));

            return View(booking);
        }
    }
}

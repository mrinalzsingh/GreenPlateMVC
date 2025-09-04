
using System.Security.Claims;
using GreenPlateMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenPlateMVC.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Create schema if not exists (simple demo approach; for production use EF migrations)
            context.Database.EnsureCreated();

            if (!context.Users.Any())
            {
                // Seed a Manager and a Student with password "Pass@123"
                var manager = new User
                {
                    Name = "Mess Manager",
                    Email = "manager@greenplate.test",
                    Role = UserRole.Manager,
                    CreatedAt = DateTime.UtcNow
                };
                var student = new User
                {
                    Name = "Test Student",
                    Email = "student@greenplate.test",
                    StudentID = "STU1001",
                    Role = UserRole.Student,
                    CreatedAt = DateTime.UtcNow
                };

                PasswordHasher.CreatePasswordHash("Pass@123", out var managerHash, out var managerSalt);
                manager.PasswordHash = managerHash;
                manager.PasswordSalt = managerSalt;

                PasswordHasher.CreatePasswordHash("Pass@123", out var studentHash, out var studentSalt);
                student.PasswordHash = studentHash;
                student.PasswordSalt = studentSalt;

                context.Users.AddRange(manager, student);
                context.SaveChanges();

                // Seed a few bookings and waste logs
                var today = DateTime.Today;
                context.MealBookings.AddRange(
                    new MealBooking { StudentId = student.Id, MealDate = today, MealType = MealType.Lunch, Portion = PortionSize.Medium, Status = "Confirmed", CreatedAt = DateTime.UtcNow },
                    new MealBooking { StudentId = student.Id, MealDate = today, MealType = MealType.Dinner, Portion = PortionSize.Small, Status = "Confirmed", CreatedAt = DateTime.UtcNow.AddMinutes(-10) },
                    new MealBooking { StudentId = student.Id, MealDate = today.AddDays(-1), MealType = MealType.Lunch, Portion = PortionSize.Large, Status = "Confirmed", CreatedAt = DateTime.UtcNow.AddDays(-1) }
                );

                context.WasteLogs.AddRange(
                    new WasteLog { ManagerId = manager.Id, Date = today.AddDays(-2), RiceKg = 8, CurryLitres = 5, RotiCount = 120 },
                    new WasteLog { ManagerId = manager.Id, Date = today.AddDays(-1), RiceKg = 5, CurryLitres = 4, RotiCount = 90 },
                    new WasteLog { ManagerId = manager.Id, Date = today, RiceKg = 4, CurryLitres = 3, RotiCount = 80 }
                );

                context.SaveChanges();
            }
        }
    }
}

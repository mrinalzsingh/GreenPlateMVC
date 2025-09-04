
using Microsoft.EntityFrameworkCore;
using GreenPlateMVC.Models;

namespace GreenPlateMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<MealBooking> MealBookings => Set<MealBooking>();
        public DbSet<WasteLog> WasteLogs => Set<WasteLog>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    }
}

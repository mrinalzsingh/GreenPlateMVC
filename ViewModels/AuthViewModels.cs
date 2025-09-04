
using System.ComponentModel.DataAnnotations;
using GreenPlateMVC.Models;

namespace GreenPlateMVC.ViewModels
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public class SignupViewModel
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Password), Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; } = UserRole.Student;

        public string? StudentID { get; set; }
        public string? ManagerID { get; set; }
    }

    public class BookMealViewModel
    {
        public DateTime MealDate { get; set; } = DateTime.Today;
        public MealType MealType { get; set; } = MealType.Lunch;
        public PortionSize Portion { get; set; } = PortionSize.Medium;
        public string? Message { get; set; }
    }

    public class ManagerDashboardViewModel
    {
        public int TotalBookings { get; set; }
        public int SmallCount { get; set; }
        public int MediumCount { get; set; }
        public int LargeCount { get; set; }
        public string? Title { get; set; }
    }
}

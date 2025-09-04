
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenPlateMVC.Models
{
    public enum MealType { Lunch = 0, Dinner = 1 }
    public enum PortionSize { Small = 0, Medium = 1, Large = 2 }

    public class MealBooking
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        public User? Student { get; set; }

        [Required]
        public DateTime MealDate { get; set; }

        [Required]
        public MealType MealType { get; set; }

        [Required]
        public PortionSize Portion { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Confirmed";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

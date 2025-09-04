
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenPlateMVC.Models
{
    public class WasteLog
    {
        public int Id { get; set; }

        [Required]
        public int ManagerId { get; set; }

        [ForeignKey(nameof(ManagerId))]
        public User? Manager { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Range(0, 10000)]
        public double RiceKg { get; set; }

        [Range(0, 10000)]
        public double CurryLitres { get; set; }

        [Range(0, 100000)]
        public int RotiCount { get; set; }
    }
}

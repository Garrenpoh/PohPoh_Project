using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public string FacilityDescription { get; set; } = null!;

        [Required]
        public DateTime BookingDateFrom { get; set; }

        [Required]
        public DateTime BookingDateTo { get; set; }

        [Required]
        public string BookedBy { get; set; } = null!;

        [Required]
        public string BookingStatus { get; set; } = null!;
    }
}
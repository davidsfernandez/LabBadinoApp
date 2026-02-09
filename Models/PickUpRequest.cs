using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LabBadinoApp.Enums;

namespace LabBadinoApp.Models
{
    public class PickUpRequest
    {
        public int Id { get; set; }

        public int ClinicId { get; set; }

        [ForeignKey("ClinicId")]
        public Clinic? Clinic { get; set; }

        public int RequestedByUserId { get; set; } // The user who requested it

        [ForeignKey("RequestedByUserId")]
        public User? RequestedByUser { get; set; }

        public UrgencyLevel Urgency { get; set; } = UrgencyLevel.Standard;

        [Required]
        [StringLength(50)]
        public string TimeWindow { get; set; } = string.Empty; // e.g., "09:00 - 12:00"

        [StringLength(500)]
        public string Comments { get; set; } = string.Empty;

        public bool IsCollected { get; set; } = false;

        public DateTime? CollectedAt { get; set; }

        public int? CollectedByUserId { get; set; } // The driver/logistics user

        [ForeignKey("CollectedByUserId")]
        public User? CollectedByUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

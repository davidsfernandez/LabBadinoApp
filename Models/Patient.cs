using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabBadinoApp.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Species { get; set; } = string.Empty; // Canino, Felino, etc.

        [StringLength(50)]
        public string Breed { get; set; } = string.Empty; // Raza

        [StringLength(20)]
        public string Gender { get; set; } = string.Empty; 

        public DateTime? BirthDate { get; set; }

        [StringLength(100)]
        public string OwnerName { get; set; } = string.Empty;

        public int ClinicId { get; set; }

        [ForeignKey("ClinicId")]
        public Clinic? Clinic { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Sample> Samples { get; set; } = new List<Sample>();
    }
}

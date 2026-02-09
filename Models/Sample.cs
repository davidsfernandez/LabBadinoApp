using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LabBadinoApp.Enums;

namespace LabBadinoApp.Models
{
    public class Sample
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public Patient? Patient { get; set; }

        [Required]
        [StringLength(100)]
        public string SampleType { get; set; } = string.Empty; // Sangre, Orina, etc.

        [Required]
        [StringLength(200)]
        public string AnalysisRequested { get; set; } = string.Empty; // Hemograma, Bioquimica, etc.

        public SampleStatus Status { get; set; } = SampleStatus.Pending;

        [StringLength(500)]
        public string ResultSummary { get; set; } = string.Empty; // Short result text

        [StringLength(255)]
        public string ResultFilePath { get; set; } = string.Empty; // Path to PDF

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
    }
}

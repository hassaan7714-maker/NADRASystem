using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NADRASystem.Models
{
    public class CitizenUpdateRequestModel
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        [ForeignKey("Citizen")]
        public int CitizenId { get; set; }

        [Required]
        [ForeignKey("Department")]
        public int RequestedByDepartmentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string RequestedField { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string OldValue { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string NewValue { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;

        public string? AdminComments { get; set; }

        public DateTime? ProcessedDate { get; set; }

        // Navigation properties
        public CitizenModel? Citizen { get; set; }
        public DepartmentModel? Department { get; set; }
    }
}
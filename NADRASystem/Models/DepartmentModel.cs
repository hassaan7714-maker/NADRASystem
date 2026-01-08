using NADRASystem.Models;
using System.ComponentModel.DataAnnotations;

namespace NADRASystem.Models
{
    public class DepartmentModel
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [MaxLength(200)]
        public string DepartmentName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DepartmentType { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navigation property
        public ICollection<CitizenUpdateRequestModel>? UpdateRequests { get; set; }
    }
}
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace NADRASystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }

        public DepartmentModel? Department { get; set; }
    }
}
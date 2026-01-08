using System.ComponentModel.DataAnnotations;

namespace NADRASystem.DTOs
{
    // Authentication DTOs
    public class RegisterDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty; // Admin or DepartmentOfficer

        public int? DepartmentId { get; set; }
    }

    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }

    // Citizen DTOs
    public class CitizenCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$", ErrorMessage = "CNIC must be in format: 12345-1234567-1")]
        public string CNIC { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FatherName { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string MaritalStatus { get; set; } = string.Empty;
    }

    public class CitizenUpdateDto
    {
        [MaxLength(200)]
        public string? FullName { get; set; }

        [MaxLength(200)]
        public string? FatherName { get; set; }

        public string? Gender { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public string? MaritalStatus { get; set; }

        public bool? IsAlive { get; set; }
    }

    public class CitizenResponseDto
    {
        public int CitizenId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string MaritalStatus { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public bool IsAlive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    // Update Request DTOs
    public class UpdateRequestCreateDto
    {
        [Required]
        public int CitizenId { get; set; }

        [Required]
        public string RequestedField { get; set; } = string.Empty;

        [Required]
        public string NewValue { get; set; } = string.Empty;

        public string? Reason { get; set; }
    }

    public class UpdateRequestResponseDto
    {
        public int RequestId { get; set; }
        public int CitizenId { get; set; }
        public string CitizenName { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public int RequestedByDepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string RequestedField { get; set; } = string.Empty;
        public string OldValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
        public string? AdminComments { get; set; }
        public DateTime? ProcessedDate { get; set; }
    }

    public class UpdateRequestProcessDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // Approved or Rejected

        public string? AdminComments { get; set; }
    }

    // Department DTOs
    public class DepartmentCreateDto
    {
        [Required]
        public string DepartmentName { get; set; } = string.Empty;

        [Required]
        public string DepartmentType { get; set; } = string.Empty;
    }

    public class DepartmentResponseDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
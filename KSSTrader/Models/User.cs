using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSSTrader.Models
{
        public class User : BaseModel
        {
            [Required(ErrorMessage = "Name is required")]
            [StringLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "Phone Number is required")]
            [StringLength(20)]
            [Phone(ErrorMessage = "Invalid phone format")]
            public string PhoneNumber { get; set; } = string.Empty;

            [Required(ErrorMessage = "Address is required")]
            [StringLength(200)]
            public string Address { get; set; } = string.Empty;

            [EmailAddress(ErrorMessage = "Invalid email")]
            [StringLength(100)]
            public string? Email { get; set; }

            public string? PasswordHash { get; set; }  // Will store BCrypt hash

        [NotMapped]
        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Minimum 6 characters")]
        public string Password { get; set; } = string.Empty;

        [NotMapped]
        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Navigation (optional for future)
        public List<UserTypeAllocation>? UserTypeAllocations { get; set; }
            
        }
    }
using System.ComponentModel.DataAnnotations;

namespace KSSTrader.Models
{
    public class Role : BaseModel
    {
        [Required]
        [StringLength(50)]
        public string RoleName { get; set; } = string.Empty; // e.g., "Admin", "Cashier", "Manager"

        // Navigation
        public List<UserRole> UserRoles { get; set; } = new();
    }
}
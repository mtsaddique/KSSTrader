using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSSTrader.Models
{
    public class UserRole : BaseModel
    {
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [Required]
        public int RoleId { get; set; }

        [ForeignKey("RoleId")]
        public Role Role { get; set; } = null!;

        // Optional: Date when role was assigned
        public DateTime? AssignedAt { get; set; } = DateTime.Now;

        public int? AssignedBy { get; set; } // Who assigned this role
    }
}
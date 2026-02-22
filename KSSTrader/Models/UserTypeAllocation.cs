namespace KSSTrader.Models
{
    public class UserTypeAllocation : BaseModel
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int UserTypeId { get; set; }
        public UserType UserType { get; set; }
    }
}

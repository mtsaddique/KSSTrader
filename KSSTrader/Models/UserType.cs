namespace KSSTrader.Models
{
    public class UserType : BaseModel
    {
        public string TypeName { get; set; }

        public List<UserTypeAllocation> UserTypeAllocations { get; set; }
    }
}

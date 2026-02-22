namespace KSSTrader.Models
{
    public class BaseModel
    {

        public int? Id { get; set; }
        public string? Description { get; set; }
        public string? Code { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
    }
}

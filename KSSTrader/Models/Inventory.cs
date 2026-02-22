namespace KSSTrader.Models
{
    public class Inventory : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }           // Navigation property (optional)

        public decimal CurrentQuantity { get; set; }   // Can be decimal for e.g. 2.5 kg
        
    }
}

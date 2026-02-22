namespace KSSTrader.Models
{
    public class SaleDetail : BaseEntity
    {
        public int SaleId { get; set; }
        public Sale Sale { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public decimal Quantity { get; set; }
        public decimal SalePrice { get; set; }         // Selling rate at time of sale
        public decimal Total { get; set; }             // Quantity × SalePrice
    }
}

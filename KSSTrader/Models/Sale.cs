namespace KSSTrader.Models
{
    public class Sale : BaseEntity
    {
        public int PartyId { get; set; }               // Customer
        public Party Customer { get; set; }

        public Party Party { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;
        public string SaleInvoiceNo { get; set; }      // Your generated invoice number

        public decimal TotalAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }

        public string PaymentType { get; set; }        // Cash, Credit, Easypaisa, JazzCash...

        public string? Remarks { get; set; }

        public List<SaleDetail> Details { get; set; } = new List<SaleDetail>();
    }
}

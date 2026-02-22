using System.ComponentModel.DataAnnotations.Schema;

namespace KSSTrader.Models
{
    public class Purchase : BaseEntity
    {
        public int PartyId { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;
        public string PurchaseInvoiceNo { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string PaymentType { get; set; }

        public List<PurchaseDetail> Details { get; set; } = new();

        [NotMapped]
        public string? Supplier { get; set; }
    }
}

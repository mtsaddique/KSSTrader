using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace KSSTrader.Models
{
    public class PurchaseDetail : BaseEntity
    {
        public int PurchaseId { get; set; }

        public Purchase Purchase { get; set; }

        public int ProductId { get; set; }
        
        public Product Product { get; set; }

        public decimal Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal Total { get; set; }

        [NotMapped]
        public string Supplier { get; set; }
    }
}

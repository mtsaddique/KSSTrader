namespace KSSTrader.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }               // Medicine name
        public string BatchNo { get; set; }            // Batch number (unique)
        public string Unit { get; set; }               // kg, pieces, bottle, strip etc
        public string Size { get; set; }               // 100g, 500ml, 10x10 tablets etc
        public decimal Price { get; set; }             // Sale price per unit
        public string Purpose { get; set; }            // flu, fever, wound, digestion...
        public string Form { get; set; }               // powder, tablet, liquid, injection...
        public string AnimalType { get; set; }         // cow, buffalo, goat, sheep, dog, cat...

        // Optional helpful fields
        public string CompanyName { get; set; }        // Manufacturer / Brand
        public DateTime? ExpiryDate { get; set; }

        public int Stock { get; set; }
    }
}

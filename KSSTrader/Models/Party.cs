namespace KSSTrader.Models
{
    public class Party : BaseEntity
    {
        public string Name { get; set; }               // Customer/Supplier name
        public string PartyType { get; set; }          // "Customer" or "Supplier"
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string CNIC { get; set; }               // Optional - useful in Pakistan
    }
}

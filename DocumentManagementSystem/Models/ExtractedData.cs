using DocumentManagementSystem.DTOs;

namespace DocumentManagementSystem.DTOs
{
    public class ExtractedData
    {
        public string VendorName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal VATAmount { get; set; }
    }
}

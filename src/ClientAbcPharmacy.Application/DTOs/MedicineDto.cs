using System;

namespace ClientAbcPharmacy.Application.DTOs
{
    public class MedicineDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; } = string.Empty;
        public bool IsExpiringSoon { get; set; }
        public bool IsLowStock { get; set; }
    }
}

using System;

namespace ClientAbcPharmacy.Domain.Entities
{
    /// <summary>
    /// Represents a recorded sale of a specific medicine.
    /// </summary>
    public class SaleRecord
    {
        public Guid Id { get; set; }
        public Guid MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime SaleDate { get; set; }
    }
}

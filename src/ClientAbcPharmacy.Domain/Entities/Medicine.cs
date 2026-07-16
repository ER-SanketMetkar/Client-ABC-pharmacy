using System;

namespace ClientAbcPharmacy.Domain.Entities
{
    /// <summary>
    /// Represents a medicine item in the pharmacy inventory.
    /// </summary>
    public class Medicine
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; } = string.Empty;

        /// <summary>
        /// Gets a value indicating whether the medicine is expiring within 30 days.
        /// </summary>
        public bool IsExpiringSoon(DateTime relativeTo)
        {
            return ExpiryDate.Date < relativeTo.Date.AddDays(30);
        }

        /// <summary>
        /// Gets a value indicating whether the stock of this medicine is low (less than 10 units).
        /// </summary>
        public bool IsLowStock()
        {
            return Quantity < 10;
        }
    }
}

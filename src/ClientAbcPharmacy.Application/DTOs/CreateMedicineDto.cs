using System;
using System.ComponentModel.DataAnnotations;

namespace ClientAbcPharmacy.Application.DTOs
{
    public class CreateMedicineDto
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string Notes { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiry Date is required.")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0, 1000000, ErrorMessage = "Quantity must be a positive number.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 1000000.00, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Brand is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Brand must be between 2 and 100 characters.")]
        public string Brand { get; set; } = string.Empty;
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace ClientAbcPharmacy.Application.DTOs
{
    public class CreateSaleDto
    {
        [Required(ErrorMessage = "Medicine ID is required.")]
        public Guid MedicineId { get; set; }

        [Required(ErrorMessage = "Quantity sold is required.")]
        [Range(1, 1000000, ErrorMessage = "Quantity sold must be at least 1.")]
        public int QuantitySold { get; set; }
    }
}

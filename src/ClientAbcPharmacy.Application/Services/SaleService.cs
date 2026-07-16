using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClientAbcPharmacy.Application.DTOs;
using ClientAbcPharmacy.Application.Interfaces;
using ClientAbcPharmacy.Domain.Entities;
using ClientAbcPharmacy.Domain.Interfaces;

namespace ClientAbcPharmacy.Application.Services
{
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IMedicineRepository _medicineRepository;

        public SaleService(ISaleRepository saleRepository, IMedicineRepository medicineRepository)
        {
            _saleRepository = saleRepository;
            _medicineRepository = medicineRepository;
        }

        public async Task<IEnumerable<SaleRecordDto>> GetSalesAsync()
        {
            var sales = await _saleRepository.GetAllAsync();
            return sales.Select(MapToDto).OrderByDescending(s => s.SaleDate).ToList();
        }

        public async Task<SaleRecordDto> RecordSaleAsync(CreateSaleDto createSaleDto)
        {
            // 1. Fetch medicine
            var medicine = await _medicineRepository.GetByIdAsync(createSaleDto.MedicineId);
            if (medicine == null)
            {
                throw new KeyNotFoundException("Medicine not found.");
            }

            // 2. Validate Expiry
            if (medicine.ExpiryDate.Date < DateTime.Today)
            {
                throw new InvalidOperationException("Cannot sell expired medicine.");
            }

            // 3. Validate Stock
            if (medicine.Quantity < createSaleDto.QuantitySold)
            {
                throw new InvalidOperationException($"Insufficient stock. Available: {medicine.Quantity}, Requested: {createSaleDto.QuantitySold}.");
            }

            // 4. Deduct quantity and update medicine inventory
            medicine.Quantity -= createSaleDto.QuantitySold;
            await _medicineRepository.UpdateAsync(medicine);

            // 5. Create and save sale record
            var sale = new SaleRecord
            {
                Id = Guid.NewGuid(),
                MedicineId = medicine.Id,
                MedicineName = medicine.FullName,
                QuantitySold = createSaleDto.QuantitySold,
                PricePerUnit = medicine.Price,
                TotalPrice = Math.Round(medicine.Price * createSaleDto.QuantitySold, 2),
                SaleDate = DateTime.Now
            };

            await _saleRepository.AddAsync(sale);

            return MapToDto(sale);
        }

        private static SaleRecordDto MapToDto(SaleRecord sale)
        {
            return new SaleRecordDto
            {
                Id = sale.Id,
                MedicineId = sale.MedicineId,
                MedicineName = sale.MedicineName,
                QuantitySold = sale.QuantitySold,
                PricePerUnit = sale.PricePerUnit,
                TotalPrice = sale.TotalPrice,
                SaleDate = sale.SaleDate
            };
        }
    }
}

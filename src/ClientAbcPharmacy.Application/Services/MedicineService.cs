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
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _medicineRepository;

        public MedicineService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository;
        }

        public async Task<IEnumerable<MedicineDto>> GetMedicinesAsync(string? searchQuery = null)
        {
            var medicines = await _medicineRepository.GetAllAsync();
            var currentDate = DateTime.Today;

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var query = searchQuery.Trim().ToLowerInvariant();
                medicines = medicines.Where(m =>
                    m.FullName.ToLowerInvariant().Contains(query) ||
                    m.Brand.ToLowerInvariant().Contains(query)
                );
            }

            return medicines.Select(m => MapToDto(m, currentDate)).ToList();
        }

        public async Task<MedicineDto?> GetMedicineByIdAsync(Guid id)
        {
            var medicine = await _medicineRepository.GetByIdAsync(id);
            if (medicine == null) return null;

            return MapToDto(medicine, DateTime.Today);
        }

        public async Task<MedicineDto> AddMedicineAsync(CreateMedicineDto createMedicineDto)
        {
            var medicine = new Medicine
            {
                Id = Guid.NewGuid(),
                FullName = createMedicineDto.FullName.Trim(),
                Notes = createMedicineDto.Notes?.Trim() ?? string.Empty,
                ExpiryDate = createMedicineDto.ExpiryDate.Date,
                Quantity = createMedicineDto.Quantity,
                Price = Math.Round(createMedicineDto.Price, 2),
                Brand = createMedicineDto.Brand.Trim()
            };

            await _medicineRepository.AddAsync(medicine);

            return MapToDto(medicine, DateTime.Today);
        }

        private static MedicineDto MapToDto(Medicine medicine, DateTime relativeTo)
        {
            return new MedicineDto
            {
                Id = medicine.Id,
                FullName = medicine.FullName,
                Notes = medicine.Notes,
                ExpiryDate = medicine.ExpiryDate,
                Quantity = medicine.Quantity,
                Price = medicine.Price,
                Brand = medicine.Brand,
                IsExpiringSoon = medicine.IsExpiringSoon(relativeTo),
                IsLowStock = medicine.IsLowStock()
            };
        }
    }
}

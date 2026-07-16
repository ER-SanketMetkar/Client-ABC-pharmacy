using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClientAbcPharmacy.Application.DTOs;

namespace ClientAbcPharmacy.Application.Interfaces
{
    public interface IMedicineService
    {
        Task<IEnumerable<MedicineDto>> GetMedicinesAsync(string? searchQuery = null);
        Task<MedicineDto?> GetMedicineByIdAsync(Guid id);
        Task<MedicineDto> AddMedicineAsync(CreateMedicineDto createMedicineDto);
    }
}

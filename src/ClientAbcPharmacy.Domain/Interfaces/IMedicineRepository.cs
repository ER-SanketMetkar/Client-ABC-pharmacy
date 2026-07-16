using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClientAbcPharmacy.Domain.Entities;

namespace ClientAbcPharmacy.Domain.Interfaces
{
    /// <summary>
    /// Contract for medicine data access operations.
    /// </summary>
    public interface IMedicineRepository
    {
        Task<IEnumerable<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(Guid id);
        Task AddAsync(Medicine medicine);
        Task UpdateAsync(Medicine medicine);
    }
}

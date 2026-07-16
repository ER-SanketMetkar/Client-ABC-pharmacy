using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClientAbcPharmacy.Domain.Entities;
using ClientAbcPharmacy.Domain.Interfaces;

namespace ClientAbcPharmacy.UnitTests.Fakes
{
    public class FakeMedicineRepository : IMedicineRepository
    {
        public List<Medicine> Medicines { get; } = new();

        public Task<IEnumerable<Medicine>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Medicine>>(Medicines);
        }

        public Task<Medicine?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(Medicines.FirstOrDefault(m => m.Id == id));
        }

        public Task AddAsync(Medicine medicine)
        {
            Medicines.Add(medicine);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Medicine medicine)
        {
            var index = Medicines.FindIndex(m => m.Id == medicine.Id);
            if (index >= 0)
            {
                Medicines[index] = medicine;
            }
            return Task.CompletedTask;
        }
    }

    public class FakeSaleRepository : ISaleRepository
    {
        public List<SaleRecord> Sales { get; } = new();

        public Task<IEnumerable<SaleRecord>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<SaleRecord>>(Sales);
        }

        public Task AddAsync(SaleRecord sale)
        {
            Sales.Add(sale);
            return Task.CompletedTask;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClientAbcPharmacy.Domain.Entities;
using ClientAbcPharmacy.Domain.Interfaces;
using ClientAbcPharmacy.Infrastructure.Data;

namespace ClientAbcPharmacy.Infrastructure.Repositories
{
    public class JsonMedicineRepository : IMedicineRepository
    {
        private readonly JsonFileContext _fileContext;
        private const string FileName = "medicines.json";

        public JsonMedicineRepository(JsonFileContext fileContext)
        {
            _fileContext = fileContext;
        }

        public async Task<IEnumerable<Medicine>> GetAllAsync()
        {
            return await _fileContext.ReadListAsync<Medicine>(FileName);
        }

        public async Task<Medicine?> GetByIdAsync(Guid id)
        {
            var list = await GetAllAsync();
            return list.FirstOrDefault(m => m.Id == id);
        }

        public async Task AddAsync(Medicine medicine)
        {
            var list = (await GetAllAsync()).ToList();
            list.Add(medicine);
            await _fileContext.WriteListAsync(FileName, list);
        }

        public async Task UpdateAsync(Medicine medicine)
        {
            var list = (await GetAllAsync()).ToList();
            var index = list.FindIndex(m => m.Id == medicine.Id);
            if (index >= 0)
            {
                list[index] = medicine;
                await _fileContext.WriteListAsync(FileName, list);
            }
        }
    }
}

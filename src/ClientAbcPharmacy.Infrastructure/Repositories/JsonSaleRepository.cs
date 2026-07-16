using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClientAbcPharmacy.Domain.Entities;
using ClientAbcPharmacy.Domain.Interfaces;
using ClientAbcPharmacy.Infrastructure.Data;

namespace ClientAbcPharmacy.Infrastructure.Repositories
{
    public class JsonSaleRepository : ISaleRepository
    {
        private readonly JsonFileContext _fileContext;
        private const string FileName = "sales.json";

        public JsonSaleRepository(JsonFileContext fileContext)
        {
            _fileContext = fileContext;
        }

        public async Task<IEnumerable<SaleRecord>> GetAllAsync()
        {
            return await _fileContext.ReadListAsync<SaleRecord>(FileName);
        }

        public async Task AddAsync(SaleRecord sale)
        {
            var list = (await GetAllAsync()).ToList();
            list.Add(sale);
            await _fileContext.WriteListAsync(FileName, list);
        }
    }
}

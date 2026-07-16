using System.Collections.Generic;
using System.Threading.Tasks;
using ClientAbcPharmacy.Domain.Entities;

namespace ClientAbcPharmacy.Domain.Interfaces
{
    /// <summary>
    /// Contract for sale record data access operations.
    /// </summary>
    public interface ISaleRepository
    {
        Task<IEnumerable<SaleRecord>> GetAllAsync();
        Task AddAsync(SaleRecord sale);
    }
}

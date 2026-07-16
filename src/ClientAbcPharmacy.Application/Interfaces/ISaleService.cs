using System.Collections.Generic;
using System.Threading.Tasks;
using ClientAbcPharmacy.Application.DTOs;

namespace ClientAbcPharmacy.Application.Interfaces
{
    public interface ISaleService
    {
        Task<IEnumerable<SaleRecordDto>> GetSalesAsync();
        Task<SaleRecordDto> RecordSaleAsync(CreateSaleDto createSaleDto);
    }
}

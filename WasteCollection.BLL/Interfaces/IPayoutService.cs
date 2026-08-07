using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.BLL.Interfaces
{
  public  interface IPayoutService
    {
        Task<List<PayoutSummaryDTO>> GetPayoutSummaryDTOAsync();
        Task GenerateMonthlyPayoutsAsync();
        Task<List<PayoutSummaryDTO>> GetPayoutSummaryDTOAsync(Guid vendorId);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;

namespace WasteCollection.BLL.Interfaces
{
  
   public interface IVendorService
    {
        Task<List<PendingReuestDTO>> GetPendingRequestsAsync(Guid vendorId);
        Task AssignDriverAsync(Guid requestId, Guid driverId);
        Task<List<DriverDTO>> GetDriversAsync();
        Task<List<AssignedRequestDTO>> GetAssignedRequestsAsync();
        Task AcceptRequestAsync(Guid requestId, Guid vendorId);

        // Looks up the Vendor row that belongs to the logged in user
        Task<Vendor?> GetVendorByUserIdAsync(Guid userId);

        // Vendor-scoped transactions, so a vendor only ever sees its own money
        Task<List<TransactionDTO>> GetTransactionsAsync(Guid vendorId);
    }
}

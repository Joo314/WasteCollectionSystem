using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.BLL.Interfaces
{
    public interface IRequestService
    {
        Task CreateRequestAsync(Guid citizenId, CreateWastePickupRequestDTO dto);

        Task<List<WastePickupRequestDTO>> GetMyRequestsAsync(Guid citizenId);

        Task<List<WasteTypeDTO>> GetWasteTypesAsync();
    }
}
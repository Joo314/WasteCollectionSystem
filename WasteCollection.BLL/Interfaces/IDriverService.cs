using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.Domain.DTOs;

namespace WasteCollection.BLL.Interfaces
{
  public  interface IDriverService
    {
        Task<List<DriverRequestDTO>> GetMyRequestsAsync(Guid driverId);
        Task CompleteRequestAsync(Guid requestId);
        Task<List<DriverScheduleDTO>> GetScheduleAsync(Guid driverId);
    }
}

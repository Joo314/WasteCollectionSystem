using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteCollection.Domain.DTOs;
using WasteCollection.Domain.Entities;

namespace WasteCollection.BLL.Interfaces
{
   public interface IDriverScheduleService
    {
        Task AddScheduleAsync(CreateDriverScheduleDTO dto);

        Task<List<DriverScheduleDTO>> GetSchedulesAsync();
    }
}

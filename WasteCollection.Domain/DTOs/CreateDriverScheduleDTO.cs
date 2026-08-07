using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
   public class CreateDriverScheduleDTO
    {
        public Guid DriverId { get; set; }
        public string Area { get; set; }
        public DateTime Date { get; set; }
    }
}

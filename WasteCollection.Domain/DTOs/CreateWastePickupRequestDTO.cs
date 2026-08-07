using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
   public class CreateWastePickupRequestDTO
    {
        public Guid WasteTypeId { get; set; }
        public double Weight { get; set; }
        public string? Location { get; set; }
    }
}

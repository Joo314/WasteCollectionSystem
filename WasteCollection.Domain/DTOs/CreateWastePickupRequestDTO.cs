using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
   public class CreateWastePickupRequestDTO
    {
        public Guid WasteTypeId { get; set; }
        [Range(0.1, 10000)]
        public double Weight { get; set; }
        public string? Location { get; set; }
    }
}

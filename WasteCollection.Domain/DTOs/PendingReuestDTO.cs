using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
   public class PendingReuestDTO
    {
        public Guid Id { get; set; }
        public string? CitizenName { get; set; }
        public string? WasteTypeName { get; set; }
        public double Weight { get; set; }
        public string? Location { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

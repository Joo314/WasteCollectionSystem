using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
   public class AssignedRequestDTO
    {
        public Guid Id { get; set; }
        public string? CitizenName { get; set; }
        public string? WasteTypeName { get; set; }
        public decimal Price { get; set; }
        public string? Status { get; set; }
    }
}

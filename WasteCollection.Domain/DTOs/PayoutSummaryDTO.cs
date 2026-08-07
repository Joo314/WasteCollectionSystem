using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
     public class PayoutSummaryDTO
    {
        public Guid VendorId { get; set; }
        public string? VendorName { get; set; }
        public decimal TotalPayout { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

    }
}

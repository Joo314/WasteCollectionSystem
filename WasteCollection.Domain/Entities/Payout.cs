using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
     public class Payout
    {
        public Guid Id { get; set; }
        public Guid VendorId { get; set; }
        public Vendor? Vendor { get; set; }
        public decimal TotalAmount { get; set; }
        public int Month { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Year { get; set; }
        
    }
}

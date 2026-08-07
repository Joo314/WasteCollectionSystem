using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
   public class Transaction
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public WastePickupRequest? Request { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Commission { get; set; }
        public decimal VendorAmount{ get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid VendorId { get; set; }
        public Vendor? Vendor { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
   public class Truck
    {
        public Guid Id { get; set; }
        public string? PlateNumber { get; set; }
        public Guid DriverId { get; set; }
        public User? Driver { get; set; }
        public Guid VendorId { get; set; }
        public Vendor? Vendor { get; set; }
        public bool IsSpecial { get; set; }
    }
}

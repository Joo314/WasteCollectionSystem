using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
   public class WastePickupRequest
    {
        public Guid Id { get; set; }
        public Guid CitizenId { get; set; }
        public User? Citizen { get; set; }
        public Guid WasteTypeId { get; set; }
        public WasteType? WasteType { get; set; }
        public double Weight { get; set; }
        [Required]
        public string? Location { get; set; }
        public decimal Price { get; set; }
        public string? Status { get; set; }
        public Guid? VendorId { get; set; }
        public Vendor? Vendor { get; set; }
        public Guid? DriverId { get; set; }
        public User? Driver { get; set; }
        public DateTime CreatedAt { get; set; }
        public Transaction? Transaction { get; set; }
    }
}

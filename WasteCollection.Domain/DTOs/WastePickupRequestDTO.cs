using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace WasteCollection.Domain.DTOs
{
    public class WastePickupRequestDTO
    {
        public Guid Id { get; set; }

        public string? WasteTypeName { get; set; }

        public double Weight { get; set; }

        public string? Location { get; set; }

        public decimal Price { get; set; }

        public string? Status { get; set; }

        public string? VendorName { get; set; }

        public string? DriverName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

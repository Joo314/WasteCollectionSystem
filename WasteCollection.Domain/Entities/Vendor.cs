using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
   public class Vendor
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? OperatingArea { get; set; }
        public Guid Userid { get; set; }
        
        public User? User { get; set; }
        public ICollection<WastePickupRequest>? Requests { get; set; }
        public ICollection<Truck>? Trucks { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
        public ICollection<Payout>? Payouts { get; set; }
    }
}

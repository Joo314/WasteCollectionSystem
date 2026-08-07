using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
   public class WasteType
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public decimal BasePricePerKg { get; set; }
        public bool RequiresSpecialTruck {get; set; }
        public ICollection<WastePickupRequest>? Requests { get; set; }
        public ICollection<PricingRule>? PricingRules { get; set; }
    }
}
 
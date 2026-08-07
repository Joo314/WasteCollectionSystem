using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
    public class PricingRule
    {
        public Guid Id { get; set; }
        public Guid WasteTypeId { get; set; }
        public WasteType? WasteType { get; set; }
        public decimal DistanceFee { get; set; }
        public decimal WeightFee { get; set; }
    }
}

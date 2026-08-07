using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
   public class TransactionDTO
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal VendorAmount { get; set; }
        public decimal Commission {  get; set; }
    }
}

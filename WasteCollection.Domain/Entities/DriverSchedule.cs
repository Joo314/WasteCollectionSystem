using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
   public class DriverSchedule
    {
        public Guid Id { get; set; }
        public Guid DriverId { get; set; }
        public User? Driver { get; set; }
        [Required]
        public string? Area { get; set; }
        public DateTime Date { get; set; }
    }
}

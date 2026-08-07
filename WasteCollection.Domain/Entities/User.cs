using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.Entities
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string? Name { get; set; }
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string? Email { get; set; }
        [Required]

        public string? PasswordHash { get; set; }
        [Required]
        public string? Role { get; set; }
        
        //citizen requests
        public ICollection<WastePickupRequest>? Requests { get; set; }
        //Drivern shedules
        public ICollection<DriverSchedule>? DriverSchedules { get; set; }
        //Driver Assigned Request
        public ICollection<WastePickupRequest>? AssignedRequests { get; set; }
        //VendorAdmin
        public Vendor? Vendor { get; set; }
    }
}

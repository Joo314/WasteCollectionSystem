using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteCollection.Domain.DTOs
{
   public  class AuthResponseDTO
    {
        public string? Token { get; set; }//jwt
        public string? Role { get; set; }
        public Guid UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public DateTime Expiration { get; set; }
    }
}

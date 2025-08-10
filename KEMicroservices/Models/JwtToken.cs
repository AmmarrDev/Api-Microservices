using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class JwtToken
    {
        public string token { get; set; }
        public DateTime validTill { get; set; }
    }
}

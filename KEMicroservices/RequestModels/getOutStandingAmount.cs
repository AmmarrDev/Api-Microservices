using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class getOutStandingAmount
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        [Required]
        public string contractAccount { get; set; }
        public string contractNumber { get; set; }
    }
}

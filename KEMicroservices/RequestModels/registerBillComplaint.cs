using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class registerBillComplaint
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        [Required]
        public string accountNumber { get; set; }
        public string contract { get; set; }
        public string catalogType { get; set; }
        public string codeGroup { get; set; }
        public string code { get; set; }
    }
}

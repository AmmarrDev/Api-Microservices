using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class smsAdvTaxConfiguration
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        public string accountNo { get; set; }
        public string mobileNo { get; set; }
        public string channelUniqueID { get; set; }
        public string channel { get; set; }
        public string alertId { get; set; }
    }
}

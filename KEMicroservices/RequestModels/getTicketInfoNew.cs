using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class getTicketInfoNew
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        public string code { get; set; }
        public string status { get; set; }
        public string resolvedWithinTAT  { get; set; }
        public string resolvedAfterTAT { get; set; }
        public string ticketNo { get; set; }



    }
}

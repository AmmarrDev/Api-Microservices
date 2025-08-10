using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class changeTicketStatusFinal
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        public string ticketNo { get; set; }
        public string nStatus { get; set; }
        public string resolutionHours { get; set; }
        public string status { get; set; }
    }
}

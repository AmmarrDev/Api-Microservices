using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class feedback
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        [Required]
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        public string callTime { get; set; }
        public string IVRDuration { get; set; }
        public string accountNumber { get; set; }
        public string ticketNumber { get; set; }
        public string IBCName { get; set; }
        public string customerType { get; set; }
        public string tariffType { get; set; }
        public string ACW { get; set; }
        public string Q1 { get; set; }
        public string Q2 { get; set; }
        public string Q3 { get; set; }
        public string Q4 { get; set; }
        public string createdby { get; set; }
        public string status { get; set; }

    }
}

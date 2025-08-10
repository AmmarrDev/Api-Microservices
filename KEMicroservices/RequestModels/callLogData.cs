using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class callLogData
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        [Required]
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        public string cnic { get; set; }
        public string agentTransfer { get; set; }
        public string transferReason { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string menuTree { get; set; }
        public string ibcCode { get; set; }
        public string customerType { get; set; }
        public string accountNumber { get; set; }
    }
}

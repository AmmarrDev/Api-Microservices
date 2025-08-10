using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.RequestModels
{
    public class updateLanguage
    {
        [Required]
        [StringLength(6)]
        public string stan { get; set; }
        [Required]
        public string cli { get; set; }
        public string agentId { get; set; }
        public string callId { get; set; }
        public string language { get; set; }
        public int count { get; set; }
    }
}

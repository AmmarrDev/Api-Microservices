using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Models
{
    public class GetLanguage
    {
        public string ANI { get; set; }
        public string LANGUAGE { get; set; }
        public int? INPUT_COUNT { get; set; }
    }
}

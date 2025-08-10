using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Database
{
    [Table(name: ("Language"))]
    public class Language
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        
        [MaxLength(50)]
        public string ani { get; set; }
        
        [MaxLength(10)]
        public string language { get; set; }
        
        public int? inputCount { get; set; }

        [MaxLength(3)]
        public string existence { get; set; }

      
    }
}

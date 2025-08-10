using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Database
{
    [Serializable]
    [Table(name:("Transactions"))]
    public class Transactions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        
        [MaxLength(250)]
        public string transactionName { get; set; }
        
        [MaxLength(6)]
        public string stan { get; set; }
        
        [MaxLength(50)]
        public string ani { get; set; }

        [MaxLength(50)]
        public string agentId { get; set; }

        [MaxLength(100)]
        public string callId { get; set; }

        [MaxLength(250)]
        public string field01 { get; set; }

        [MaxLength(250)]
        public string field02 { get; set; }

        [MaxLength(250)]
        public string field03 { get; set; }

        [MaxLength(250)]
        public string field04 { get; set; }

        [MaxLength(250)]
        public string field05 { get; set; }

        [MaxLength(10)]
        public string serviceResponse { get; set; }
        public DateTime? transactionDateTime { get; set; }

        public string menuTree { get; set; }

        [MaxLength(250)]
        public string ibcCode { get; set; }

        [MaxLength(3)]
        public string customerType { get; set; }

        [MaxLength(13)]
        public string accountNumber { get; set; }
        public int transactionListId { get; set; }
    }
}

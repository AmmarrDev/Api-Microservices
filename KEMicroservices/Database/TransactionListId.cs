using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Database
{
    [Serializable]
    [Table(name: ("TransactionListId"))]
    public class TransactionListId
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [MaxLength(250)]
        public string transactionName { get; set; }

    }
}

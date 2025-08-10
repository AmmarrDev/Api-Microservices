using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Database
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }
        public DbSet<Transactions> transactions { get; set; }
        public DbSet<Language> language { get; set; }
        public DbSet<TransactionListId> transactionListId { get; set; }

    }
}

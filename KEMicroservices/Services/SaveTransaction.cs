using KEMicroservices.Database;
using KEMicroservices.Interfaces;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class SaveTransaction : ISaveTransaction
    {
        ILog log = LogManager.GetLogger(typeof(SaveTransaction));
        private readonly DatabaseContext _dbContext;
        private readonly ICacheService _cacheService;

        public SaveTransaction(DatabaseContext dbContext, ICacheService cacheService)
        {
            this._dbContext = dbContext;
            this._cacheService = cacheService;
        }

        public void INSERT_RECORD(string transactionName, string stan, string cli, string agentId, string callId, string serviceResponse,
            string field01 = null, string field02 = null, string field03 = null, string field04 = null, string field05 = null, int transactionListId = 0)
        {
            log.Debug(stan + " ========================================>");
            log.Debug(stan + " ==> INSERT_RECORD");
            Transactions transaction = new Transactions
            {
                transactionName = transactionName,
                stan = stan,
                ani = cli,
                agentId = agentId,
                callId = callId,
                serviceResponse = serviceResponse,
                field01 = field01,
                field02 = field02,
                field03 = field03,
                field04 = field04,
                field05 = field05,
                transactionListId = transactionListId,
                transactionDateTime = DateTime.Now
            };
            try
            {
                log.Debug(stan + " ==> Inserting record into database");
                _dbContext.transactions.Add(transaction);
                _dbContext.SaveChanges();
                log.Debug(stan + " ==> Record Iserted Successfully in Transaction Logs");
                log.Debug(stan + " ========================================>");
            }
            catch (Exception ex)
            {
                log.Error(stan + " ==> Record Insertion Error");
                log.Error(stan + " ==> " + ex.Message.ToString());
                log.Debug(stan + " ========================================>");
                this._cacheService.SET_CACHE_VALUE(transaction);
            }
        }
    }
}

using KEMicroservices.Database;
using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class CallLogData : ICallLogData
    {
        ILog log = LogManager.GetLogger(typeof(CallLogData));
        private readonly IConfiguration _configuration;
        private readonly DatabaseContext _context;
        private readonly ISaveTransaction _transaction;

        public CallLogData(DatabaseContext context, IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._context = context;
            this._transaction = transaction;
        }

        public int CALL_LOG_DATA(callLogData callLog)
        {
            log.Debug(callLog.stan + " ========================================>");
            log.Debug(callLog + "CALL_LOG_DATA");
            int result = 0;
            string connectionString = this._configuration.GetConnectionString("DBContext");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            log.Debug(callLog.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(callLog));
            try
            {
                Transactions tran = new Transactions
                {
                    transactionName = "CALL_LOG_DATA",
                    stan = callLog.stan,
                    ani = callLog.cli,
                    agentId = callLog.agentId,
                    callId = callLog.callId,
                    field01 = callLog.cnic,
                    field02 = callLog.agentTransfer,
                    field03 = callLog.transferReason,
                    field04 = callLog.startTime,
                    field05 = callLog.endTime,
                    serviceResponse = "success",
                    transactionDateTime = DateTime.Now,
                    accountNumber = callLog.accountNumber,
                    customerType = callLog.customerType,
                    ibcCode = callLog.ibcCode,
                    menuTree = callLog.menuTree,
                    transactionListId = this._configuration.GetSection("transactionListId").GetValue<int>("CALL_LOG_DATA")


                };
                _context.transactions.Add(tran);
                result = _context.SaveChanges();
                log.Debug(callLog + "  ==> Response: Success");


                string[] rows = callLog.menuTree.Split('|');


                log.Debug(callLog.stan + " ==> Inserting into Menu Utilization table");


                foreach (var row in rows)
                {
                    if(row == "")
                    {
                        continue;
                    }

                    var parsed = row.Split(',');


                    string insertQuery = "INSERT INTO MenuUtilization (MenuCode, TranDate, ANI, CallID) " +
                                                            "VALUES (" + parsed[1] + ", CAST('" + parsed[0] + "' as datetime), '" + callLog.cli + "', '" + callLog.callId + "')";

                    log.Debug(callLog.stan + " ==> Reading Insert Query: " + insertQuery);

                    int isInserted = sqlTrans.Transaction(insertQuery, 0);
                    log.Debug(callLog.stan + " ==> Values Inserted Successfully?: " + (isInserted == 1 ? "Yes" : "No"));

                }
            }
            catch (Exception ex)
            {
                log.Error(callLog.stan + " ==> " + ex.Message.ToString());
                result = 0;
            }
            finally { sqlTrans.Dispose(); }
            log.Debug(callLog.stan + " ========================================>");

            return result;
        }
    }
}

using KEMicroservices.Database;
using KEMicroservices.Interfaces;
using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NwRfcNet;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace KEMicroservices.Services
{
    public class Feedback : IFeedback
    {
        ILog log = LogManager.GetLogger(typeof(Feedback));
        private readonly IConfiguration _configuration;
        private readonly DatabaseContext _context;
        private readonly ISaveTransaction _transaction;

        public Feedback(DatabaseContext context, IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._context = context;
            this._transaction = transaction;
        }


        public int FEEDBACK(feedback fdback)
        {
            string connectionString = this._configuration.GetConnectionString("DBContext");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            int result = 0;
            log.Debug(fdback.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(fdback));

            try
            {

                    string feedbackQ1 = "";

                    if(fdback.Q1 == "1")
                    {
                        
                        feedbackQ1 = "Satisfied";

                    }
                    else if(fdback.Q1 == "2")
                    {
                    
                        feedbackQ1 = "Dissatisfied";
                    
                    }

               

                    string insertQuery = "INSERT INTO Feedback (CallTime, IVR_Duration, CLI, Account_Number, Ticket_Number, IBC_Name, Cutomer_Type, Tariff_Type, ACW, Q1, Q2, Q3, Status, Agent_ID) " +
                                        "VALUES ('" + fdback.callTime + "', '" + fdback.IVRDuration + "', '" + fdback.cli + "', '" + fdback.accountNumber + "', '" + fdback.ticketNumber + "', '" + fdback.IBCName + "', '" + fdback.customerType + "', '" + fdback.tariffType + "', '" + fdback.ACW + "', '" + feedbackQ1 + "', '" + fdback.Q2 + "', '" + fdback.Q3 + "' , '" + fdback.status + "', '" + fdback.agentId + "')";
                    
                    log.Debug(fdback.stan + " ==> Reading Insert Query: " + insertQuery);

                    int isInserted = sqlTrans.Transaction(insertQuery, 0);
                    log.Debug(fdback.stan + " ==> Values Inserted Successfully?: " + (isInserted == 1 ? "Yes" : "No"));

                    if(isInserted == 1)
                    {
                        result = 1;
                    }
                

            }
            catch (Exception ex)
            {
                log.Error(fdback.stan + " ==> " + ex.Message.ToString());
                result = 0;
            }
            finally { sqlTrans.Dispose(); }
            log.Debug(fdback.stan + " ========================================>");
            _transaction.INSERT_RECORD("FEEDBACK", fdback.stan, fdback.cli, fdback.agentId, fdback.callId, (result == 0 ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("FEEDBACK"));
            return result;


        }

    }
}

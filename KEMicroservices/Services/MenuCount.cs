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
    public class MenuCount : IMenuCount
    {
        ILog log = LogManager.GetLogger(typeof(MenuCount));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;
        public MenuCount(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }
        public GetMenuCount MENU_COUNT(menuCount menuC)
        {

                string connectionString = this._configuration.GetConnectionString("DBContext");
                sql_transaction sqlTrans = new sql_transaction(connectionString);
                log.Debug(menuC.stan + " ========================================>");
                log.Debug(menuC.stan + "MENU_COUNT");
                GetMenuCount result = null;
                log.Debug(menuC.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(menuC));
                try
                {
                    string query = "select LoadShedding, FaultsandOutage, BillingDetails FROM CustomerMenuUtilization where ANI = '" + menuC.cli + "';";
                    log.Debug(menuC.stan + " ==> Reading Query: " + query);

                    DataTable RecordTable = sqlTrans.Display(query);
                    DataRow row = RecordTable.Rows[0];
                    


                    GetMenuCount mCount = new GetMenuCount
                    {
                        m1 = row["LoadShedding"].ToString(),
                        m2 = row["FaultsandOutage"].ToString(),
                        m3 = row["BillingDetails"].ToString()

                    };

                    result = mCount;

                    log.Debug(menuC.stan + " ==> Response From Database: " + JsonConvert.SerializeObject(result));
                }
                catch (Exception ex)
                {
                    log.Error(menuC.stan + " ==> " + ex.Message.ToString());
                    result = null;
                }
                log.Debug(menuC.stan + " ========================================>");
                _transaction.INSERT_RECORD("MENU_COUNT", menuC.stan, menuC.cli, menuC.agentId, menuC.callId,
                          (result == null ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("MENU_COUNT"));
                return result;
            

        }
    }

}


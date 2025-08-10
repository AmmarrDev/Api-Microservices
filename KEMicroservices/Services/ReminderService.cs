using KEMicroservices.Database;
using KEMicroservices.Interfaces;
using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NwRfcNet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Data;
using System.Threading.Tasks;



namespace KEMicroservices.Services
{
    public class ReminderService : IReminderService
    {
        ILog log = LogManager.GetLogger(typeof(ReminderService));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;

        public ReminderService(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }

        public StarConsumerOutput ZBAPI_STAR_CONSUMER(starConsumer strConsumer)
        {
            log.Debug(strConsumer.stan + " ========================================>");
            log.Debug(strConsumer.stan + " ==> ZBAPI_STAR_CONSUMER");
            StarConsumerMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            StarConsumerOutput result = null;
            log.Debug(strConsumer.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(strConsumer));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_STAR_CONSUMER"))
                    {
                        var inParams = new StarConsumerInput
                        {
                            I_MON = strConsumer.iMon,
                            SYSDATE = DateTime.ParseExact(strConsumer.sysDate, "dd.MM.yyyy", CultureInfo.InvariantCulture)
                        };
                        log.Debug(strConsumer.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));
                        
                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<StarConsumerOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(strConsumer.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(strConsumer.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(strConsumer.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(strConsumer.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_STAR_CONSUMER", strConsumer.stan, strConsumer.cli, strConsumer.agentId, strConsumer.callId,
                                        (result == null ? "failure" : "success"), strConsumer.iMon, strConsumer.sysDate, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_STAR_CONSUMER"));
            return result;
        }

        public StarConsumerCOutput ZBAPI_STAR_CONSUMER_C(starConsumerC strConsumerC)
        {
            log.Debug(strConsumerC.stan + " ========================================>");
            log.Debug(strConsumerC.stan + " ==> ZBAPI_STAR_CONSUMER_C");
            StarConsumerCMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            StarConsumerCOutput result = null;
            string connectionString = this._configuration.GetValue<string>("GCTI_OUTBOUND");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            log.Debug(strConsumerC.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(strConsumerC));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_STAR_CONSUMER_C"))
                    {
                        var inParams = new StarConsumerCInput
                        {
                            SYSDATE = DateTime.ParseExact(strConsumerC.sysDate, "dd.MM.yyyy", CultureInfo.InvariantCulture)
                        };
                        log.Debug(strConsumerC.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));
                        
                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<StarConsumerCOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(strConsumerC.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(strConsumerC.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }


                        if (result.ZHG_STR_IVR_CLI.Count() != 0 || result.ZHG_STR_IVR_CLI5.Count() != 0 || result.ZHG_STR_IVR_CLI10.Count() != 0)
                        {
                            #region VariableInitialization
                            var _autoRectifierConfiguration = this._configuration.GetSection("GCTI_OUTBOUND_CAMPAIGN");
                            int record_id = 0; int chain_id = 0; int chain_n = 0;
                            int contact_info_type = _autoRectifierConfiguration.GetValue<int>("contact_info_type");
                            int record_type = _autoRectifierConfiguration.GetValue<int>("record_type");
                            int record_status = _autoRectifierConfiguration.GetValue<int>("record_status");
                            int call_result = _autoRectifierConfiguration.GetValue<int>("call_result");
                            int attempt = _autoRectifierConfiguration.GetValue<int>("attempt");
                            int daily_from = _autoRectifierConfiguration.GetValue<int>("daily_from");
                            int daily_till = _autoRectifierConfiguration.GetValue<int>("daily_till");
                            int tz_dbid = _autoRectifierConfiguration.GetValue<int>("tz_dbid");
                            #endregion

                            #region RetrievingIDs
                            log.Debug(strConsumerC.stan + " ==> Retrieving record_id and chain_id");
                            string query = "select (ISNULL(max(record_id) ,0) + 1) AS record_id ,(ISNULL(max(chain_id),0) + 1) AS chain_id from Reminder;";
                            log.Debug(strConsumerC.stan + " ==> Reading Query: " + query);

                            DataTable RecordTable = sqlTrans.Display(query);
                            DataRow row = RecordTable.Rows[0];

                            record_id = Int32.Parse(row["record_id"].ToString());
                            chain_id = Int32.Parse(row["chain_id"].ToString());
                            #endregion

                            if (result.ZHG_STR_IVR_CLI.Count() != 0)
                            {
                                foreach (ZHGSTRIVRCLI starC in result.ZHG_STR_IVR_CLI)
                                {
                                    log.Debug(strConsumerC.stan + " ==> record_id: " + record_id + " chain_id: " + chain_id);
                                    string insertQuery = "INSERT INTO Reminder (record_id, contact_info_type, record_type, record_status, call_result, attempt, daily_from, daily_till, tz_dbid, chain_id, chain_n, contact_info, IBC_Code, Contract_Account, Consumer_Name, Bill_Date, Due_Date, Issue_Date, Net_Amount, Value) " +
                                                        "VALUES (" + record_id + ", " + contact_info_type + ", " + record_type + ", " + record_status + ", " + call_result + ", " + attempt + ", " + daily_from + ", " + daily_till + ", " + tz_dbid + ", " + chain_id + ", " + chain_n + ", '" + (starC.MOB_NUMBER.Trim() != "" ? starC.MOB_NUMBER.Trim() : "0") + "', '" + starC.IBCD.Trim() + "', '" + starC.CANO.Trim() + "', '" + starC.CNAM.Trim() + "', '" + starC.BLDT.ToString().Trim() + "', '" + starC.DDAT.ToString().Trim() + "', '" + starC.IDAT.ToString().Trim() + "', '" + starC.NAMT.Trim() + "', '" + starC.VALUT.ToString().Trim() + "')";

                                    log.Debug(strConsumerC.stan + " ==> Reading Insert Query: " + insertQuery);

                                    int isInserted = sqlTrans.Transaction(insertQuery, 0);
                                    log.Debug(strConsumerC.stan + " ==> Values Inserted Successfully?: " + (isInserted == 1 ? "Yes" : "No"));
                                }
                                record_id++; chain_id++;
                            }

                            if (result.ZHG_STR_IVR_CLI5.Count() != 0)
                            {

                                foreach (ZHGSTRIVRCLI starC in result.ZHG_STR_IVR_CLI5)
                                {
                                    log.Debug(strConsumerC.stan + " ==> record_id: " + record_id + " chain_id: " + chain_id);
                                    string insertQuery = "INSERT INTO Reminder (record_id, contact_info_type, record_type, record_status, call_result, attempt, daily_from, daily_till, tz_dbid, chain_id, chain_n, contact_info, IBC_Code, Contract_Account, Consumer_Name, Bill_Date, Due_Date, Issue_Date, Net_Amount, Value) " +
                                                        "VALUES (" + record_id + ", " + contact_info_type + ", " + record_type + ", " + record_status + ", " + call_result + ", " + attempt + ", " + daily_from + ", " + daily_till + ", " + tz_dbid + ", " + chain_id + ", " + chain_n + ", '" + (starC.MOB_NUMBER.Trim() != "" ? starC.MOB_NUMBER.Trim() : "0") + "', '" + starC.IBCD.Trim() + "', '" + starC.CANO.Trim() + "', '" + starC.CNAM.Trim() + "', '" + starC.BLDT.ToString().Trim() + "', '" + starC.DDAT.ToString().Trim() + "', '" + starC.IDAT.ToString().Trim() + "', '" + starC.NAMT.Trim() + "', '" + starC.VALUT.ToString().Trim() + "')";

                                    log.Debug(strConsumerC.stan + " ==> Reading Insert Query: " + insertQuery);

                                    int isInserted = sqlTrans.Transaction(insertQuery, 0);
                                    log.Debug(strConsumerC.stan + " ==> Values Inserted Successfully?: " + (isInserted == 1 ? "Yes" : "No"));
                                }
                                record_id++; chain_id++;
                            }

                            if (result.ZHG_STR_IVR_CLI10.Count() != 0)
                            {

                                foreach (ZHGSTRIVRCLI starC in result.ZHG_STR_IVR_CLI10)
                                {
                                    log.Debug(strConsumerC.stan + " ==> record_id: " + record_id + " chain_id: " + chain_id);
                                    string insertQuery = "INSERT INTO Reminder (record_id, contact_info_type, record_type, record_status, call_result, attempt, daily_from, daily_till, tz_dbid, chain_id, chain_n, contact_info, IBC_Code, Contract_Account, Consumer_Name, Bill_Date, Due_Date, Issue_Date, Net_Amount, Value) " +
                                                        "VALUES (" + record_id + ", " + contact_info_type + ", " + record_type + ", " + record_status + ", " + call_result + ", " + attempt + ", " + daily_from + ", " + daily_till + ", " + tz_dbid + ", " + chain_id + ", " + chain_n + ", '" + (starC.MOB_NUMBER.Trim() != "" ? starC.MOB_NUMBER.Trim() : "0") + "', '" + starC.IBCD.Trim() + "', '" + starC.CANO.Trim() + "', '" + starC.CNAM.Trim() + "', '" + starC.BLDT.ToString().Trim() + "', '" + starC.DDAT.ToString().Trim() + "', '" + starC.IDAT.ToString().Trim() + "', '" + starC.NAMT.Trim() + "', '" + starC.VALUT.ToString().Trim() + "')";

                                    log.Debug(strConsumerC.stan + " ==> Reading Insert Query: " + insertQuery);

                                    int isInserted = sqlTrans.Transaction(insertQuery, 0);
                                    log.Debug(strConsumerC.stan + " ==> Values Inserted Successfully?: " + (isInserted == 1 ? "Yes" : "No"));
                                }
                                record_id++; chain_id++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(strConsumerC.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(strConsumerC.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_STAR_CONSUMER_C", strConsumerC.stan, strConsumerC.cli, strConsumerC.agentId, strConsumerC.callId,
                                        (result == null ? "failure" : "success"), strConsumerC.sysDate, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_STAR_CONSUMER_C"));
            return result;
        }
    }
}

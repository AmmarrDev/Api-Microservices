using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace KEMicroservices.Services
{
    public class SMSConfiguration : ISMSConfiguration
    {
        ILog log = LogManager.GetLogger(typeof(FaultInformation));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;

        public SMSConfiguration(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }

        public string INSER_SMS(smsConfiguration smsConfigure)
        {
            log.Debug(smsConfigure.stan + " ========================================>");
            log.Debug(smsConfigure.stan + " ==> INSER_SMS");
            string result = null;
            log.Debug(smsConfigure.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(smsConfigure));
            try
            {
                string connectionString = this._configuration.GetValue<string>("SMSConfigurationDB");
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    log.Debug("DB Connection Open Successfully");
                    string query = "INSERT INTO M3SMSDB.SMS_TABLE_SCRIPT (BILLINGMONTH, BILLAMOUNT, BILLUNITS, ACCOUNTNO, DUEDATE, MOBILENO, CHANNELUNIQUEID, CHANNEL, AlertId) " +
                                    "VALUES ('" + smsConfigure.billingMonth + "', " + smsConfigure.billAmount + ", " + smsConfigure.billUnits + ", '" + smsConfigure.accountNo + "', TO_DATE('" + smsConfigure.dueDate + "', 'yyyy-mm-dd'), '" + smsConfigure.mobileNo + "', " + smsConfigure.channelUniqueID + ", '" + smsConfigure.channel + "', " + smsConfigure.alertId + ")";

                    log.Debug(smsConfigure.stan + " ==> Reading Query: " + query);
                    OracleCommand cmd = new OracleCommand(query);
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = conn;
                    int isSuccess = cmd.ExecuteNonQuery();
                    log.Debug(smsConfigure.stan + " ==> Is Successfully Inserted? : " + (isSuccess == 1 ? "Yes" : "No"));
                    if (isSuccess == 1)
                        result = "success";
                }
            }
            catch(Exception ex)
            {
                log.Error(smsConfigure.stan + " ==> " + ex.Message.ToString());
                result = null;
            }
            log.Debug(smsConfigure.stan + " ========================================>");
            _transaction.INSERT_RECORD("INSER_SMS", smsConfigure.stan, smsConfigure.cli, smsConfigure.agentId, smsConfigure.callId,
                                        (result == null ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("INSER_SMS"));
            return result;
        }
        public string INSER_SMS_AdvTax(smsAdvTaxConfiguration smsAdvTaxConfigure)
        {
            log.Debug(smsAdvTaxConfigure.stan + " ========================================>");
            log.Debug(smsAdvTaxConfigure.stan + " ==> INSER_SMS_AdvTax");
            string result = null;
            log.Debug(smsAdvTaxConfigure.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(smsAdvTaxConfigure));
            try
            {
                string connectionString = this._configuration.GetValue<string>("SMSConfigurationDB");
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    log.Debug("DB Connection Open Successfully");
                    string query = "INSERT INTO M3SMSDB.SMS_TABLE_SCRIPT (ACCOUNTNO,  MOBILENO, CHANNELUNIQUEID, CHANNEL, AlertId) " +
                                    "VALUES ('" + smsAdvTaxConfigure.accountNo + "',  '" + smsAdvTaxConfigure.mobileNo + "', " + smsAdvTaxConfigure.channelUniqueID + ", '" + smsAdvTaxConfigure.channel + "', " + smsAdvTaxConfigure.alertId + ")";

                    log.Debug(smsAdvTaxConfigure.stan + " ==> Reading Query: " + query);
                    OracleCommand cmd = new OracleCommand(query);
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = conn;
                    int isSuccess = cmd.ExecuteNonQuery();
                    log.Debug(smsAdvTaxConfigure.stan + " ==> Is Successfully Inserted? : " + (isSuccess == 1 ? "Yes" : "No"));
                    if (isSuccess == 1)
                        result = "success";
                }
            }
            catch (Exception ex)
            {
                log.Error(smsAdvTaxConfigure.stan + " ==> " + ex.Message.ToString());
                result = null;
            }
            log.Debug(smsAdvTaxConfigure.stan + " ========================================>");
            _transaction.INSERT_RECORD("INSERT_SMS_ADVTAX", smsAdvTaxConfigure.stan, smsAdvTaxConfigure.cli, smsAdvTaxConfigure.agentId, smsAdvTaxConfigure.callId,
                                        (result == null ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("INSERT_SMS_ADVTAX"));
            return result;
        }

    }
}

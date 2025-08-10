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
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class AutoRectifier: IAutoRectifier
    {
        ILog log = LogManager.GetLogger(typeof(AutoRectifier));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;

        public AutoRectifier(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }

        public TicketInfoNewOutput ZBAPI_SERVICE_TICKET_INFO_NEW(getTicketInfoNew ticketInfo)
        {
            log.Debug(ticketInfo.stan + " ========================================>");
            log.Debug(ticketInfo.stan + " ==> ZBAPI_SERVICE_TICKET_INFO_NEW");
            TicketInfoNewMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            TicketInfoNewOutput returnTable = null;
            string connectionString = this._configuration.GetValue<string>("GCTI_OUTBOUND");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            log.Debug(ticketInfo.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(ticketInfo));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_SERVICE_TICKET_INFO_NEW"))
                    {
                        var inParams = new TicketInfoNewInput
                        {
                            IBC_CODE = ticketInfo.code
                        };
                        log.Debug(ticketInfo.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));
                        
                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<TicketInfoNewOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            returnTable = task.Result;
                            log.Debug(ticketInfo.stan + " ==> Response Received: " + JsonConvert.SerializeObject(returnTable));
                        }
                        else
                        {
                            log.Error(ticketInfo.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            returnTable = null;
                        }

                        if (returnTable.TicketInfoNewTable.Count() != 0)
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
                            log.Debug(ticketInfo.stan + " ==> Retrieving record_id and chain_id");
                            string query = "select (ISNULL(max(record_id) ,0) + 1) AS record_id ,(ISNULL(max(chain_id),0) + 1) AS chain_id from AutoRectifier;";
                            log.Debug(ticketInfo.stan + " ==> Reading Query: " + query);

                            DataTable RecordTable = sqlTrans.Display(query);
                            DataRow row = RecordTable.Rows[0];

                            record_id = Int32.Parse(row["record_id"].ToString());
                            chain_id = Int32.Parse(row["chain_id"].ToString());
                            #endregion

                            foreach(TicketInfoNew ticket in returnTable.TicketInfoNewTable)
                            {
                                log.Debug(ticketInfo.stan + " ==> record_id: " + record_id + " chain_id: " + chain_id);
                                string insertQuery = "INSERT INTO AutoRectifier (record_id, contact_info_type, record_type, record_status, call_result, attempt, daily_from, daily_till, tz_dbid, chain_id, chain_n, contact_info, Resolution_Date, Resolution_Time, Created_By, IBC_Code, Account_Number, Complaint_Number, Complaint_Date, Complaint_Time) " +
                                                    "VALUES (" + record_id + ", " + contact_info_type + ", " + record_type + ", " + record_status + ", " + call_result + ", " + attempt + ", " + daily_from + ", " + daily_till + ", " + tz_dbid + ", " + chain_id + ", " + chain_n + ", '" + (ticket.CONTACT_NUMBER.Trim() != "" ? ticket.CONTACT_NUMBER.Trim() : "0") + "', '" + ticket.COMP_DATE.Trim() + "', '" + ticket.COMP_TIME.Trim() + "', '" + ticket.CREATED_BY.Trim() + "', '" + ticket.IBC.Trim() + "', '" + ticket.CA.Trim() + "', '" + ticket.TICKET_NO.Trim() + "', '" + ticket.DATE_CR.Trim() + "', '" + ticket.TIME_CR.Trim() + "')";

                                log.Debug(ticketInfo.stan + " ==> Reading Insert Query: " + insertQuery);

                                int isInserted = sqlTrans.Transaction(insertQuery, 0);
                                record_id++; chain_id++;
                                log.Debug(ticketInfo.stan + " ==> Values Inserted Successfully?: " + (isInserted == 1 ? "Yes": "No"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ticketInfo.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                returnTable = null;
            }
            finally { sqlTrans.Dispose(); }
            log.Debug(ticketInfo.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_SERVICE_TICKET_INFO_NEW", ticketInfo.stan, ticketInfo.cli, ticketInfo.agentId, ticketInfo.callId, (returnTable == null ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_SERVICE_TICKET_INFO_NEW"));
            return returnTable;
        }

        public ChangeTicketStatusNewOutput ZBAPI_CHNG_TKT_STAT_NEW(changeTicketStatusNew ticketStatusNew)
        {
            log.Debug(ticketStatusNew.stan + " ========================================>");
            log.Debug(ticketStatusNew.stan + " ==> ZBAPI_CHNG_TKT_STAT_NEW");
            ChangeTicketStatusNewMapper.ParameterMapping();
            SapCRMConnectionChangeTicketStatusNew sapCRMConnection = new SapCRMConnectionChangeTicketStatusNew(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            ChangeTicketStatusNewOutput result = null;
            log.Debug(ticketStatusNew.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(ticketStatusNew));
            try
            {
                    conn.Open();
                
                    using (var func = conn.CallRfcFunction("ZBAPI_CHNG_TKT_STAT_NEW"))
                    {
                        var inParams = new ChangeTicketStatusNewInput
                        {
                            TICKTNO = ticketStatusNew.ticketNo,
                            NSTAT = ticketStatusNew.nStatus,
                            RESOLUTIONHOURS = ticketStatusNew.resolutionHours,
                            STATUS = ticketStatusNew.status
                        };
                        log.Debug(ticketStatusNew.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));
                       
                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<ChangeTicketStatusNewOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(ticketStatusNew.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                            conn.Close();
                        }
                        else
                        {
                            log.Error(ticketStatusNew.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                            conn.Close();
                        }

                    }
                
            }
            catch (Exception ex)
            {
                log.Error(ticketStatusNew.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
                conn.Close();

            }
            log.Debug(ticketStatusNew.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_CHNG_TKT_STAT_NEW", ticketStatusNew.stan, ticketStatusNew.cli, ticketStatusNew.agentId, ticketStatusNew.callId, 
                                        (result == null ? "failure" : "success"), ticketStatusNew.ticketNo, ticketStatusNew.nStatus, ticketStatusNew.resolutionHours, ticketStatusNew.status, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_CHNG_TKT_STAT_NEW"));
            return result;
        }

        public ChangeTicketStatusFinalOutput ZBAPI_CHNG_TKT_STAT_HT_LT_FINL(changeTicketStatusFinal ticketStatusFinal)
        {
            log.Debug(ticketStatusFinal.stan + " ========================================>");
            log.Debug(ticketStatusFinal.stan + " ==> ZBAPI_CHNG_TKT_STAT_HT_LT_FINL");
            ChangeTicketStatusFinalMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            ChangeTicketStatusFinalOutput result = null;
            log.Debug(ticketStatusFinal.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(ticketStatusFinal));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_CHNG_TKT_STAT_HT_LT_FINL"))
                    {
                        var inParams = new ChangeTicketStatusFinalInput
                        {
                            TICKTNO = ticketStatusFinal.ticketNo,
                            NSTAT = ticketStatusFinal.nStatus,
                            RESOLUTIONHOURS = ticketStatusFinal.resolutionHours,
                            STATUS = ticketStatusFinal.status
                        };
                        log.Debug(ticketStatusFinal.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));
                        
                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<ChangeTicketStatusFinalOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(ticketStatusFinal.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(ticketStatusFinal.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ticketStatusFinal.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(ticketStatusFinal.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_CHNG_TKT_STAT_HT_LT_FINL", ticketStatusFinal.stan, ticketStatusFinal.cli, ticketStatusFinal.agentId, ticketStatusFinal.callId,
                                        (result == null ? "failure" : "success"), ticketStatusFinal.ticketNo, ticketStatusFinal.nStatus, ticketStatusFinal.resolutionHours, ticketStatusFinal.status, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_CHNG_TKT_STAT_HT_LT_FINL"));
            return result;
        }

        public TicketInfoNewOutput ZBAPI_SERVICE_TICKET_INFO_NEW_CAS(getTicketInfoNewCAS ticketInfoCAS)
        {
            log.Debug(ticketInfoCAS.stan + " ========================================>");
            log.Debug(ticketInfoCAS.stan + " ==> ZBAPI_SERVICE_TICKET_INFO_NEW_CAS");
            TicketInfoNewMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            TicketInfoNewOutput returnTable = null;
            string connectionString = this._configuration.GetValue<string>("GCTI_OUTBOUND");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            log.Debug(ticketInfoCAS.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(ticketInfoCAS));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_SERVICE_TICKET_INFO_NEW"))
                    {
                        var inParams = new TicketInfoNewInput
                        {
                            IBC_CODE = ticketInfoCAS.code
                        };
                        log.Debug(ticketInfoCAS.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<TicketInfoNewOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            returnTable = task.Result;
                            log.Debug(ticketInfoCAS.stan + " ==> Response Received: " + JsonConvert.SerializeObject(returnTable));
                        }
                        else
                        {
                            log.Error(ticketInfoCAS.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            returnTable = null;
                        }

                        if (returnTable.TicketInfoNewTable.Count() != 0)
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
                            log.Debug(ticketInfoCAS.stan + " ==> Retrieving record_id and chain_id");
                            string query = "select (ISNULL(max(record_id) ,0) + 1) AS record_id ,(ISNULL(max(chain_id),0) + 1) AS chain_id from CAS;";
                            log.Debug(ticketInfoCAS.stan + " ==> Reading Query: " + query);

                            DataTable RecordTable = sqlTrans.Display(query);
                            DataRow row = RecordTable.Rows[0];

                            record_id = Int32.Parse(row["record_id"].ToString());
                            chain_id = Int32.Parse(row["chain_id"].ToString());
                            #endregion

                            foreach (TicketInfoNew ticket in returnTable.TicketInfoNewTable)
                            {
                                log.Debug(ticketInfoCAS.stan + " ==> record_id: " + record_id + " chain_id: " + chain_id);
                                string insertQuery = "INSERT INTO CAS (record_id, contact_info_type, record_type, record_status, call_result, attempt, daily_from, daily_till, tz_dbid, chain_id, chain_n, contact_info, Account_Number, IBC_Name, Status, Q1, Q2, Q3, Q4, Ticket_Number) " +
                                                    "VALUES (" + record_id + ", " + contact_info_type + ", " + record_type + ", " + record_status + ", " + call_result + ", " + attempt + ", " + daily_from + ", " + daily_till + ", " + tz_dbid + ", " + chain_id + ", " + chain_n + ", '" + (ticket.CONTACT_NUMBER.Trim() != "" ? ticket.CONTACT_NUMBER.Trim() : "0") + "', '" + ticket.CA.Trim() + "', '" + ticket.IBC.Trim() + "', '" + ticketInfoCAS.status.Trim() + "', '" + ticketInfoCAS.Q1 + "', '" + ticketInfoCAS.Q2 + "', '" + ticketInfoCAS.Q3 + "', '" + ticketInfoCAS.Q4 + "', '" + ticket.TICKET_NO.Trim() + "')";

                                log.Debug(ticketInfoCAS.stan + " ==> Reading Insert Query: " + insertQuery);

                                int isInserted = sqlTrans.Transaction(insertQuery, 0);
                                record_id++;
                                chain_id++;
                                log.Debug(ticketInfoCAS.stan + " ==> Values Inserted Successfully?: " + (isInserted == 1 ? "Yes" : "No"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ticketInfoCAS.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                returnTable = null;
            }
            finally { sqlTrans.Dispose(); }
            log.Debug(ticketInfoCAS.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_SERVICE_TICKET_INFO_NEW_CAS", ticketInfoCAS.stan, ticketInfoCAS.cli, ticketInfoCAS.agentId, ticketInfoCAS.callId, (returnTable == null ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_SERVICE_TICKET_INFO_NEW_CAS"));
            return returnTable;
        }


        public int ZBAPI_SERVICE_TICKET_INFO_NEW_CAS_UPDATE(getTicketInfoNewCAS ticketInfoCASUpdate)
        {
            log.Debug(ticketInfoCASUpdate.stan + " ========================================>");
            log.Debug(ticketInfoCASUpdate + "ZBAPI_SERVICE_TICKET_INFO_NEW_CAS_UPDATE");
            int result = 0;
            string connectionString = this._configuration.GetValue<string>("GCTI_OUTBOUND");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            log.Debug(ticketInfoCASUpdate.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(ticketInfoCASUpdate));
            try
            {
                string updateQuery = "UPDATE CAS SET Q1 = '" + ticketInfoCASUpdate.Q1 + "', Q2 = '" + ticketInfoCASUpdate.Q2 + "', Q3 = '" + ticketInfoCASUpdate.Q3 + "', Q4 = '" + ticketInfoCASUpdate.Q4 + "', status = '" + ticketInfoCASUpdate.status + "' where contact_info = '" + ticketInfoCASUpdate.cli + "'";

                log.Debug(ticketInfoCASUpdate.stan + " ==> Reading Update Query: " + updateQuery);

                int isUpdated = sqlTrans.Transaction(updateQuery, 1);
                log.Debug(ticketInfoCASUpdate.stan + " ==> Values Updated Successfully?: " + (isUpdated != 0 ? "Yes" : "No"));
                result = isUpdated;
            }
            catch (Exception ex)
            {
                log.Error(ticketInfoCASUpdate.stan + " ==> " + ex.Message.ToString());
                result = 0;
            }
            log.Debug(ticketInfoCASUpdate.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_SERVICE_TICKET_INFO_NEW_CAS_UPDATE", ticketInfoCASUpdate.stan, ticketInfoCASUpdate.cli, ticketInfoCASUpdate.agentId, ticketInfoCASUpdate.callId,
                                        (result == 0 ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_SERVICE_TICKET_INFO_NEW_CAS_UPDATE"));
            return result;
        }



        public int ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_STATUS(getTicketInfoNew ticketInfo)
        {
            log.Debug(ticketInfo.stan + " ========================================>");
            log.Debug(ticketInfo + "ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_STATUS");
            int result = 0;
            string connectionString = this._configuration.GetValue<string>("GCTI_OUTBOUND");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            log.Debug(ticketInfo.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(ticketInfo));
            try
            {
                string updateQuery = "UPDATE AutoRectifier SET CustomerAcknowledgement = '" + ticketInfo.status + "' where Complaint_Number = '" + ticketInfo.ticketNo + "'";

                log.Debug(ticketInfo.stan + " ==> Reading Update Query: " + updateQuery);

                int isUpdated = sqlTrans.Transaction(updateQuery, 1);
                log.Debug(ticketInfo.stan + " ==> Values Updated Successfully?: " + (isUpdated != 0 ? "Yes" : "No"));
                result = isUpdated;
            }
            catch (Exception ex)
            {
                log.Error(ticketInfo.stan + " ==> " + ex.Message.ToString());
                result = 0;
            }
            log.Debug(ticketInfo.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_STATUS", ticketInfo.stan, ticketInfo.cli, ticketInfo.agentId, ticketInfo.callId,
                                        (result == 0 ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_STATUS"));
            return result;
        }

        public int ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_TAT(getTicketInfoNew ticketInfo)
        {
            log.Debug(ticketInfo.stan + " ========================================>");
            log.Debug(ticketInfo + "ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_TAT");
            int result = 0;
            string connectionString = this._configuration.GetValue<string>("GCTI_OUTBOUND");
            sql_transaction sqlTrans = new sql_transaction(connectionString);
            log.Debug(ticketInfo.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(ticketInfo));
            try
            {
                string updateQuery = "UPDATE AutoRectifier SET ResolvedWithinTAT = '" + ticketInfo.resolvedWithinTAT + "', ResolvedAfterTAT = '" + ticketInfo.resolvedAfterTAT + "' where Complaint_Number = '" + ticketInfo.ticketNo + "'";

                log.Debug(ticketInfo.stan + " ==> Reading Update Query: " + updateQuery);

                int isUpdated = sqlTrans.Transaction(updateQuery, 1);
                log.Debug(ticketInfo.stan + " ==> Values Updated Successfully?: " + (isUpdated != 0 ? "Yes" : "No"));
                result = isUpdated;
            }
            catch (Exception ex)
            {
                log.Error(ticketInfo.stan + " ==> " + ex.Message.ToString());
                result = 0;
            }
            log.Debug(ticketInfo.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_TAT", ticketInfo.stan, ticketInfo.cli, ticketInfo.agentId, ticketInfo.callId,
                                        (result == 0 ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_TAT"));
            return result;
        }



    }
}

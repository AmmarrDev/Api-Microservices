using log4net;
using Microsoft.Extensions.Configuration;
using NwRfcNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using KEMicroservices.Models;
using KEMicroservices.Database;
using Newtonsoft.Json;

namespace KEMicroservices.Services
{
    public class GetComplaints : IComplaints
    {
        ILog log = LogManager.GetLogger(typeof(GetComplaints));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;

        public GetComplaints(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }

        public GetIRIVRAdvanceOutput ZBAPI_IR_IVR__ADV(getIRIVRAdvance irIvrAdvance)
        {
            log.Debug(irIvrAdvance.stan + " ========================================>");
            log.Debug(irIvrAdvance.stan + " ==> ZBAPI_IR_IVR__ADV");
            GetIRIVRAdvanceMapper.ParameterMapping();
            SapCRMConnectionIRIVRAdvance sapCRMConnection = new SapCRMConnectionIRIVRAdvance(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetIRIVRAdvanceOutput result = null;
            log.Debug(irIvrAdvance.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(irIvrAdvance));
            try
            {
                    conn.Open();
                
                    using (var func = conn.CallRfcFunction("ZBAPI_IR_IVR__ADV"))
                    {
                        var inParams = new GetIRIVRAdvanceInput
                        {
                            CONTRACT = irIvrAdvance.contractAccount,
                            CODE = irIvrAdvance.code
                        };
                        log.Debug(irIvrAdvance.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetIRIVRAdvanceOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(irIvrAdvance.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                            conn.Close();

                        }
                        else
                        {
                            log.Error(irIvrAdvance.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                            conn.Close();

                        }
                }
                
            }
            catch (Exception ex)
            {
                log.Error(irIvrAdvance.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
                conn.Close();

            }
            log.Debug(irIvrAdvance.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_IR_IVR__ADV", irIvrAdvance.stan, irIvrAdvance.cli, irIvrAdvance.agentId, irIvrAdvance.callId,
                                        (result == null ? "failure" : "success"), irIvrAdvance.contractAccount, irIvrAdvance.code, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_IR_IVR__ADV"));
            return result;
        }

        public GetIRIVROutput ZBAPI_IR__IVR(getIRIVR irIvr)
        {
            log.Debug(irIvr.stan + " ========================================>");
            log.Debug(irIvr.stan + " ==> ZBAPI_IR__IVR");
            GetIRIVRMapper.ParameterMapping();
            SapCRMConnectionIRIVR sapCRMConnection = new SapCRMConnectionIRIVR(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetIRIVROutput result = null;
            log.Debug(irIvr.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(irIvr));
            try
            {
                    conn.Open();
                
                    using (var func = conn.CallRfcFunction("ZBAPI_IR__IVR"))
                    {
                        var inParams = new GetIRIVRInput 
                        { 
                            CONTRACT_ACCOUNT = irIvr.contractAccount,
                            CODE = irIvr.code
                        };
                        log.Debug(irIvr.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetIRIVROutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(irIvr.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                            conn.Close();

                        }
                        else
                        {
                            log.Error(irIvr.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                            conn.Close();
                        }
                }
                
            }
            catch (Exception ex)
            {
                log.Error(irIvr.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
                conn.Close();

            }
            log.Debug(irIvr.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_IR__IVR", irIvr.stan, irIvr.cli, irIvr.agentId, irIvr.callId,
                                        (result == null ? "failure" : "success"), irIvr.contractAccount, irIvr.code, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_IR_IVR"));
            return result;
        }

        public GetComplaintStatusOutput ZBAPI_COMPLAINT_STATUS(getComplaintStatus complaintStatus)
        {
            log.Debug(complaintStatus.stan + " ========================================>");
            log.Debug(complaintStatus.stan + " ==> ZBAPI_COMPLAINT_STATUS");
            GetComplaintStatusMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetComplaintStatusOutput result = null;
            log.Debug(complaintStatus.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(complaintStatus));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_COMPLAINT_STATUS"))
                    {
                        var inParams = new GetComplaintStatusInput { COMPLAINT_NUMBER = complaintStatus.complaintNumber };
                        log.Debug(complaintStatus.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetComplaintStatusOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(complaintStatus.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(complaintStatus.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(complaintStatus.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(complaintStatus.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_COMPLAINT_STATUS", complaintStatus.stan, complaintStatus.cli, complaintStatus.agentId, complaintStatus.callId,
                                        (result == null ? "failure" : "success"), complaintStatus.complaintNumber, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_COMPLAINT_STATUS"));
            return result;
        }


        public RegisterComplaintOutput ZBAPI_REGISTER_COMPLAINT_NEW(registerComplaint newComplaint)
        {
            log.Debug(newComplaint.stan + " ========================================>");
            log.Debug(newComplaint.stan + " ==> ZBAPI_REGISTER_COMPLAINT_NEW");
            RegisterComplaintMapper.ParameterMapping();
            SapCRMConnectionRegisterComplaint sapCRMConnection = new SapCRMConnectionRegisterComplaint(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            RegisterComplaintOutput result = null;
            log.Debug(newComplaint.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(newComplaint));

            try
            {

                 conn.Open();


                using (var func = conn.CallRfcFunction("ZBAPI_REGISTER_COMPLAINT_NEW"))
                {
                    var inParams = new RegisterComplaintInput
                    {
                        ACCOUNT_NUMBER = newComplaint.accountNumber,
                        CONTRACT = newComplaint.contract,
                        CAT_ID = newComplaint.catId,
                    };
                    log.Debug(newComplaint.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                    var task = Task.Run(() =>
                    {
                        func.Invoke(inParams);
                        return func.GetOutputParameters<RegisterComplaintOutput>();
                    });


                     bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                    if (isCompletedSuccessfully)
                    {
                            result = task.Result;
                            log.Debug(newComplaint.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                            conn.Close();
                    }
                    else
                    {
                        log.Error(newComplaint.stan + " ==> Time limit exceeded");
                        sapCRMConnection.ReconnectSAPCRM();
                        result = null;
                        conn.Close();

                    }

                }
                    
            }
            catch (Exception ex)
            {
                log.Error(newComplaint.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
                conn.Close();

            }


            log.Debug(newComplaint.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_REGISTER_COMPLAINT_NEW", newComplaint.stan, newComplaint.cli, newComplaint.agentId, newComplaint.callId,
                                         (result == null ? "failure" : "success"), newComplaint.accountNumber, newComplaint.contract, newComplaint.catId, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_REGISTER_COMPLAINT_NEW"));
            return result;
        }


        public GetComplaintStatusNewOutput ZBAPI_COMPLAINT_STATUS_NEW(getComplaintStatusNew complaintStatusNew)
        {
            log.Debug(complaintStatusNew.stan + " ========================================>");
            log.Debug(complaintStatusNew.stan + " ==> ZBAPI_COMPLAINT_STATUS_NEW");
            GetComplaintStatusNewMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetComplaintStatusNewOutput result = null;
            log.Debug(complaintStatusNew.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(complaintStatusNew));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_COMPLAINT_STATUS_NEW"))
                    {
                        var inParams = new GetComplaintStatusNewInput { COMPLAINT_NUMBER = complaintStatusNew.complaintNumber };
                        log.Debug(complaintStatusNew.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetComplaintStatusNewOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(complaintStatusNew.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(complaintStatusNew.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(complaintStatusNew.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(complaintStatusNew.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_COMPLAINT_STATUS_NEW", complaintStatusNew.stan, complaintStatusNew.cli, complaintStatusNew.agentId, complaintStatusNew.callId,
                                        (result == null ? "failure" : "success"), complaintStatusNew.complaintNumber, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_COMPLAINT_STATUS_NEW"));
            return result;
        }


        public GetComplaintCountOutput ZBAPI_GET_TECH_TCK(getComplaintCount complaintCount)
        {
            log.Debug(complaintCount.stan + " ========================================>");
            log.Debug(complaintCount.stan + " ==> ZBAPI_GET_TECH_TCK");
            GetComplaintCountMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetComplaintCountOutput result = null;
            log.Debug(complaintCount.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(complaintCount));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_TECH_TCK"))
                    {
                        var inParams = new GetComplaintCountInput { CA = complaintCount.contractAccount };
                        log.Debug(complaintCount.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetComplaintCountOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                        }
                        else
                        {
                            log.Error(complaintCount.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(complaintCount.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(complaintCount.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_TECH_TCK", complaintCount.stan, complaintCount.cli, complaintCount.agentId, complaintCount.callId,
                                        (result == null ? "failure" : "success"), complaintCount.contractAccount, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_TECH_TCK"));
            return result;
        }

        public GetComplaintBillTCKOutput ZBAPI_GET_BILLING_TCK(getComplaintBillTCK complaintBillTCK)
        {
            log.Debug(complaintBillTCK.stan + " ========================================>");
            log.Debug(complaintBillTCK.stan + " ==> ZBAPI_GET_BILLING_TCK");
            GetComplaintBIllTCKMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetComplaintBillTCKOutput result = null;
            log.Debug(complaintBillTCK.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(complaintBillTCK));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_BILLING_TCK"))
                    {
                        var inParams = new GetComplaintBillTCKInput { CA = complaintBillTCK.contractAccount };

                        log.Debug(complaintBillTCK.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetComplaintBillTCKOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(complaintBillTCK.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(complaintBillTCK.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(complaintBillTCK.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(complaintBillTCK.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_BILLING_TCK", complaintBillTCK.stan, complaintBillTCK.cli, complaintBillTCK.agentId, complaintBillTCK.callId,
                                        (result == null ? "failure" : "success"), complaintBillTCK.contractAccount, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_BILLING_TCK"));
            return result;
        }
        public GetComplaintBillStatusOutput ZBAPI_GET_BILLING_STATUS(getComplaintBillStatus complaintBillStatus)
        {
            log.Debug(complaintBillStatus.stan + " ========================================>");
            log.Debug(complaintBillStatus.stan + " ==> ZBAPI_GET_BILLING_STATUS");
            GetComplaintBIllStatusMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetComplaintBillStatusOutput result = null;
            log.Debug(complaintBillStatus.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(complaintBillStatus));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_BILLING_STATUS"))
                    {
                        var inParams = new GetComplaintBillStatusInput { TICKET_NO = complaintBillStatus.ticketNo };

                        log.Debug(complaintBillStatus.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetComplaintBillStatusOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));
                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(complaintBillStatus.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(complaintBillStatus.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(complaintBillStatus.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(complaintBillStatus.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_BILLING_STATUS", complaintBillStatus.stan, complaintBillStatus.cli, complaintBillStatus.agentId, complaintBillStatus.callId,
                                        (result == null ? "failure" : "success"), complaintBillStatus.ticketNo, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_BILLING_STATUS"));
            return result;
        }

    }
}

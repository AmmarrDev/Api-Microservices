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
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class BillDetail : IBillDetail
    {
        ILog log = LogManager.GetLogger(typeof(BillDetail));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;

        public BillDetail(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }

        public GetConsumerDetailOuput ZBAPI_GET_CONSUMER_DETAILS(getConsumerDetail consumerDetail)
        {
            log.Debug(consumerDetail.stan + " ========================================>");
            log.Debug(consumerDetail.stan + " ==> ZBAPI_GET_CONSUMER_DETAILS");
            GetConsumerDetailMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            GetConsumerDetailOuput result = null;
            log.Debug(consumerDetail.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(consumerDetail));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_CONSUMER_DETAILS"))
                    {
                        var inParams = new GetConsumerDetailInput
                        {
                            ACCOUNT_NUMBER = consumerDetail.accountNumber
                        };
                        log.Debug(consumerDetail.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetConsumerDetailOuput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(consumerDetail.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(consumerDetail.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(consumerDetail.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(consumerDetail.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_CONSUMER_DETAILS", consumerDetail.stan, consumerDetail.cli, consumerDetail.agentId, consumerDetail.callId, 
                                        (result == null ? "failure" : "success"), consumerDetail.accountNumber, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_CONSUMER_DETAILS"));
            return result;
        }

        public GetConsumerBillDetailOuput ZBAPI_GET_CONSUMER_BILL_DETAIL(getConsumerBillDetail billDetail)
        {
            log.Debug(billDetail.stan + " ========================================>");
            log.Debug(billDetail.stan + " ==> ZBAPI_GET_CONSUMER_BILL_DETAIL");
            GetConsumerBillDetailMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            GetConsumerBillDetailOuput returnTable = null;
            log.Debug(billDetail.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(billDetail));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_CONSUMER_BILL_DETAIL"))
                    {
                        var inParams = new GetConsumerBillDetailInput
                        {
                            ACCOUNT_NUMBER = billDetail.accountNumber,
                            DATE = DateTime.ParseExact(billDetail.date, "yyyyMMdd", CultureInfo.InvariantCulture)
                        };
                        log.Debug(billDetail.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetConsumerBillDetailOuput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            returnTable = task.Result;
                            log.Debug(billDetail.stan + " ==> Response Received: " + JsonConvert.SerializeObject(returnTable));
                        }
                        else
                        {
                            log.Error(billDetail.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            returnTable = null;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(billDetail.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                returnTable = null;
            }
            log.Debug(billDetail.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_CONSUMER_BILL_DETAIL", billDetail.stan, billDetail.cli, billDetail.agentId, billDetail.callId, 
                                        (returnTable == null ? "failure" : "success"), billDetail.accountNumber, billDetail.date, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_CONSUMER_BILL_DETAIL"));
            return returnTable;
        }

        public RegisterBillComplaintOutput ZBAPI_REGISTER_BILL__COMP(registerBillComplaint registerBillComplaint)
        {
            log.Debug(registerBillComplaint.stan + " ========================================>");
            log.Debug(registerBillComplaint.stan + " ==> ZBAPI_REGISTER_BILL__COMP");
            RegisterBillComplaintMapper.ParameterMapping();
            SapCRMConnectionRegisterBillComplaint sapCRMConnection = new SapCRMConnectionRegisterBillComplaint(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            RegisterBillComplaintOutput result = null;
            log.Debug(registerBillComplaint.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(registerBillComplaint));
            try
            {

                    conn.Open();

                    using (var func = conn.CallRfcFunction("ZBAPI_REGISTER_BILL__COMP"))
                    {
                        var inParams = new RegisterBillComplaintInput
                        {
                            ACCOUNT_NUMBER = registerBillComplaint.accountNumber,
                            CONTRACT = registerBillComplaint.contract,
                            CATALOG_TYPE = registerBillComplaint.catalogType,
                            CODE_GROUP = registerBillComplaint.codeGroup,
                            CODE = registerBillComplaint.code
                        };
                        log.Debug(registerBillComplaint.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<RegisterBillComplaintOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(registerBillComplaint.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                            conn.Close();
                        }
                        else
                        {
                            log.Error(registerBillComplaint.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                            conn.Close();

                        }
                }
                
            }
            catch (Exception ex)
            {
                log.Error(registerBillComplaint.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
                conn.Close();

            }
            log.Debug(registerBillComplaint.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_REGISTER_BILL__COMP", registerBillComplaint.stan, registerBillComplaint.cli, registerBillComplaint.agentId, registerBillComplaint.callId,
                                        (result == null ? "failure" : "success"), registerBillComplaint.accountNumber, registerBillComplaint.contract, registerBillComplaint.catalogType, registerBillComplaint.codeGroup, registerBillComplaint.code, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_REGISTER_BILL__COMP"));
            return result;
        }

        public GetOutStandingAmountOutput ZBAPI_GET_OUTSTANDING__AMNT(getOutStandingAmount outStandingAmount)
        {
            log.Debug(outStandingAmount.stan + " ========================================>");
            log.Debug(outStandingAmount.stan + " ==> ZBAPI_GET_OUTSTANDING__AMNT");
            GetOutStandingAmountMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetOutStandingAmountOutput result = null;
            log.Debug(outStandingAmount.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(outStandingAmount));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_OUTSTANDING__AMNT"))
                    {
                        var inParams = new GetOutStandingAmountInput
                        {
                            CA = outStandingAmount.contractAccount,
                            CONTRACT = outStandingAmount.contractNumber
                        };
                        log.Debug(outStandingAmount.stan + " ==> Parameters for SAPCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetOutStandingAmountOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(outStandingAmount.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(outStandingAmount.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(outStandingAmount.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(outStandingAmount.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_OUTSTANDING__AMNT", outStandingAmount.stan, outStandingAmount.cli, outStandingAmount.agentId, outStandingAmount.callId,
                                        (result == null ? "failure" : "success"), outStandingAmount.contractAccount, outStandingAmount.contractNumber, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_OUTSTANDING__AMNT"));
            return result;
        }
    }
}

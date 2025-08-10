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
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class CustomerIdentification : ICustomerIdentification
    {
        ILog log = LogManager.GetLogger(typeof(CustomerIdentification));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;

        public CustomerIdentification(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }

        public GetMobileNoOutput ZBAPI_GET_MOBILE__NO(getMobileNo mobileNo)
        {
            log.Debug(mobileNo.stan + " ========================================>");
            log.Debug(mobileNo.stan + " ==> ZBAPI_GET_MOBILE__NO");
            GetMobileNoMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetMobileNoOutput result = null;
            log.Debug(mobileNo.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(mobileNo));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_MOBILE__NO"))
                    {
                        var inParams = new GetMobileNoInput 
                        { 
                            CONTRACT_ACCOUNT = mobileNo.contractAccount 
                        };
                        log.Debug(mobileNo.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetMobileNoOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(mobileNo.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(mobileNo.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(mobileNo.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(mobileNo.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_MOBILE__NO", mobileNo.stan, mobileNo.cli, mobileNo.agentId, mobileNo.callId,
                                        (result == null ? "failure" : "success"), mobileNo.contractAccount, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_MOBILE__NO"));
            return result;
        }

        public GetCAFromCLIOutput ZBAPI_GET_CA_FROM__CLI(getCAFromCLI getCLI)
        {
            log.Debug(getCLI.stan + " ========================================>");
            log.Debug(getCLI.stan + " ==> ZBAPI_GET_CA_FROM__CLI");
            GetCAFromCLIMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetCAFromCLIOutput result = null;
            log.Debug(getCLI.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(getCLI));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_CA_FROM__CLI"))
                    {
                        var inParams = new GetCAFromCLIInput { CLI = getCLI.cli };
                        log.Debug(getCLI.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetCAFromCLIOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(getCLI.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(getCLI.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            result = null;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(getCLI.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                result = null;
            }
            log.Debug(getCLI.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_CA_FROM__CLI", getCLI.stan, getCLI.cli, getCLI.agentId, getCLI.callId,
                                        (result == null ? "failure" : "success"), null, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_CA_FROM__CLI"));
            return result;
        }

        public CheckConsumerCategoryOtput ZBAPI_CHK_CONSUMER_CATEGORY(checkConsumerCategory consumerCategory)
        {
            log.Debug(consumerCategory.stan + " ========================================>");
            log.Debug(consumerCategory.stan + " ==> ZBAPI_CHK_CONSUMER_CATEGORY");
            CheckConsumerCategoryMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            CheckConsumerCategoryOtput result = null;
            log.Debug(consumerCategory.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(consumerCategory));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_CHK_CONSUMER_CATEGORY"))
                    {
                        var inParams = new CheckConsumerCategoryInput { ACCOUNT_NUMBER = consumerCategory.accountNumber };
                        log.Debug(consumerCategory.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<CheckConsumerCategoryOtput>();
                       });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(consumerCategory.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(consumerCategory.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }                       
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(consumerCategory.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(consumerCategory.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_CHK_CONSUMER_CATEGORY", consumerCategory.stan, consumerCategory.cli, consumerCategory.agentId, consumerCategory.callId,
                                        (result == null ? "failure" : "success"), consumerCategory.accountNumber, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_CHK_CONSUMER_CATEGORY"));
            return result;
        }

        public CheckContractAccountOutput ZBAPI_CHECK_CONTRACT_ACCOUNT(checkContractAccount contractAccount)
        {
            log.Debug(contractAccount.stan + " ========================================>");
            log.Debug(contractAccount.stan + " ==> ZBAPI_CHECK_CONTRACT_ACCOUNT");
            CheckContractAccountMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            CheckContractAccountOutput result = null;
            log.Debug(contractAccount.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(contractAccount));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_CHECK_CONTRACT_ACCOUNT"))
                    {
                        var inParams = new CheckContractAccountInput { ACCOUNT_NUMBER = contractAccount.accountNumber };
                        log.Debug(contractAccount.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<CheckContractAccountOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(contractAccount.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(contractAccount.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(contractAccount.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(contractAccount.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_CHECK_CONTRACT_ACCOUNT", contractAccount.stan, contractAccount.cli, contractAccount.agentId, contractAccount.callId,
                                        (result == null ? "failure" : "success"), contractAccount.accountNumber, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_CHECK_CONTRACT_ACCOUNT"));
            return result;
        }

        public CheckContAccountDTSOutput ZBAPI_CHK_CONT_ACCOUNT_DTS(checkContAccountDTS contAccountDTS)
        {
            log.Debug(contAccountDTS.stan + " ========================================>");
            log.Debug(contAccountDTS.stan + " ==> ZBAPI_CHK_CONT_ACCOUNT_DTS");
            CheckContAccountDTSMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            CheckContAccountDTSOutput result = null;
            log.Debug(contAccountDTS.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(contAccountDTS));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_CHK_CONT_ACCOUNT_DTS"))
                    {
                        var inParams = new CheckContAccountDTSInput { ACCOUNT_NUMBER = contAccountDTS.accountNumber };
                        log.Debug(contAccountDTS.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<CheckContAccountDTSOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(contAccountDTS.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(contAccountDTS.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(contAccountDTS.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(contAccountDTS.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_CHK_CONT_ACCOUNT_DTS", contAccountDTS.stan, contAccountDTS.cli, contAccountDTS.agentId, contAccountDTS.callId,
                                        (result == null ? "failure" : "success"), contAccountDTS.accountNumber, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_CHK_CONT_ACCOUNT_DTS"));
            return result;
        }

        public CheckStarConsumerOutput ZBAPI_CHK_STAR_CONSUMER(checkStarConsumer starConsumer)
        {
            log.Debug(starConsumer.stan + " ========================================>");
            log.Debug(starConsumer.stan + " ==> ZBAPI_CHK_STAR_CONSUMER");
            CheckStarConsumerMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            CheckStarConsumerOutput result = null;
            log.Debug(starConsumer.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(starConsumer));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_CHK_STAR_CONSUMER"))
                    {
                        var inParams = new CheckStarConsumerInput 
                        { 
                            ACCOUNT_NUMBER = starConsumer.accountNumber,
                            BP = starConsumer.bp
                        };
                        log.Debug(starConsumer.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<CheckStarConsumerOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(starConsumer.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(starConsumer.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(starConsumer.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(starConsumer.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_CHK_STAR_CONSUMER", starConsumer.stan, starConsumer.cli, starConsumer.agentId, starConsumer.callId,
                                        (result == null ? "failure" : "success"), starConsumer.accountNumber, starConsumer.bp, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_CHK_STAR_CONSUMER"));
            return result;
        }

        public CheckContractDTSOutput ZBAPI_CHK_CONTRACT_DTS(checkContractDTS contractDTS)
        {
            log.Debug(contractDTS.stan + " ========================================>");
            log.Debug(contractDTS.stan + " ==> ZBAPI_CHK_CONTRACT_DTS");
            CheckContractDTSMapper.ParameterMapping();
            SapISUConnection sapISUConnection = new SapISUConnection(_configuration);
            RfcConnection conn = sapISUConnection.CheckSAPISUConnection();
            CheckContractDTSOutput result = null;
            log.Debug(contractDTS.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(contractDTS));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_CHK_CONTRACT_DTS"))
                    {
                        var inParams = new CheckContractDTSInput { CONTRACT = contractDTS.contractNumber };
                        log.Debug(contractDTS.stan + " ==> Parameters for SapISU: " + JsonConvert.SerializeObject(inParams));

                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<CheckContractDTSOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            result = task.Result;
                            log.Debug(contractDTS.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
                        }
                        else
                        {
                            log.Error(contractDTS.stan + " ==> Time limit exceeded");
                            sapISUConnection.ReconnectSAPISU();
                            result = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(contractDTS.stan + " ==> " + ex.Message.ToString());
                sapISUConnection.ReconnectSAPISU();
                result = null;
            }
            log.Debug(contractDTS.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_CHK_CONTRACT_DTS", contractDTS.stan, contractDTS.cli, contractDTS.agentId, contractDTS.callId,
                                        (result == null ? "failure" : "success"), contractDTS.contractNumber, null, null, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_CHK_CONTRACT_DTS"));
            return result;
        }
    }
}

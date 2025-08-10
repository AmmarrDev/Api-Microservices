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
    public class FaultInformation : IFaultInformation
    {
        ILog log = LogManager.GetLogger(typeof(FaultInformation));
        private readonly IConfiguration _configuration;
        private readonly ISaveTransaction _transaction;

        public FaultInformation(IConfiguration configuration, ISaveTransaction transaction)
        {
            this._configuration = configuration;
            this._transaction = transaction;
        }
        public GetNSISDataOutput ZBAPI_GET_NSIS_DATA_2(getNSISData NSISData)
        {
            log.Debug(NSISData.stan + " ========================================>");
            log.Debug(NSISData.stan + " ==> ZBAPI_GET_NSIS_DATA_2");
            GetNSISDataMapper.ParameterMapping();
            SapCRMConnection sapCRMConnection = new SapCRMConnection(_configuration);
            RfcConnection conn = sapCRMConnection.CheckSAPCRMConnection();
            GetNSISDataOutput returnTable = null;
            log.Debug(NSISData.stan + " ==> Request Parameters: " + JsonConvert.SerializeObject(NSISData));
            try
            {
                if (conn != null)
                {
                    using (var func = conn.CallRfcFunction("ZBAPI_GET_NSIS_DATA_2"))
                    {
                        var inParams = new GetNSISDataInput
                        {
                            CONTRACT_ACCOUNT = NSISData.contractAccount,
                            FEEDER_ID = NSISData.feederId,
                            DTS_ID = NSISData.dtsId,
                        };
                        log.Debug(NSISData.stan + " ==> Parameters for SapCRM: " + JsonConvert.SerializeObject(inParams));


                        var task = Task.Run(() =>
                        {
                            func.Invoke(inParams);
                            return func.GetOutputParameters<GetNSISDataOutput>();
                        });

                        bool isCompletedSuccessfully = task.Wait(TimeSpan.FromMilliseconds(this._configuration.GetValue<int>("Timeout")));

                        if (isCompletedSuccessfully)
                        {
                            returnTable = task.Result;
                            log.Debug(NSISData.stan + " ==> Response Received: " + JsonConvert.SerializeObject(returnTable));
                        }
                        else
                        {
                            log.Error(NSISData.stan + " ==> Time limit exceeded");
                            sapCRMConnection.ReconnectSAPCRM();
                            returnTable = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(NSISData.stan + " ==> " + ex.Message.ToString());
                sapCRMConnection.ReconnectSAPCRM();
                returnTable = null;
            }
            log.Debug(NSISData.stan + " ========================================>");
            _transaction.INSERT_RECORD("ZBAPI_GET_NSIS_DATA_2", NSISData.stan, NSISData.cli, NSISData.agentId, NSISData.callId,
                                        (returnTable == null ? "failure" : "success"), NSISData.contractAccount, NSISData.feederId, NSISData.dtsId, null, null, this._configuration.GetSection("transactionListId").GetValue<int>("ZBAPI_GET_NSIS_DATA_2"));
            return returnTable;
        }
    }
}

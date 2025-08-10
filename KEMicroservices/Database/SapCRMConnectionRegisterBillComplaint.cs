using log4net;
using Microsoft.Extensions.Configuration;
using NwRfcNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace KEMicroservices.Database
{
    public class SapCRMConnectionRegisterBillComplaint
    {

        static ILog log = LogManager.GetLogger(typeof(SapCRMConnection));
        private static RfcConnection _conn;
        private readonly string _connectionHost;
        private readonly string _logonUserName;
        private readonly string _logonPassword;
        private readonly string _logonClient;
        private readonly string _systemNumber;
        private readonly string _systemId;
        private readonly string _trace;

        public SapCRMConnectionRegisterBillComplaint(IConfiguration configuration)
        {
            var _sapConfiguration = configuration.GetSection("SAPCRMConnectionRegisterComplaint");
            string _encryptionKey = configuration.GetValue<string>("encryptionKey");
            this._connectionHost = _sapConfiguration.GetValue<string>("connectionHost_CRM");
            this._logonUserName = _sapConfiguration.GetValue<string>("logonUserName_CRM");
            this._logonPassword = EncDec.Decrypt(_sapConfiguration.GetValue<string>("logonPassword_CRM"), _encryptionKey);
            this._logonClient = _sapConfiguration.GetValue<string>("logonClient_CRM");
            this._systemNumber = _sapConfiguration.GetValue<string>("UseSystemNumber_CRM");
            this._systemId = _sapConfiguration.GetValue<string>("UseSystemId_CRM");
            this._trace = _sapConfiguration.GetValue<string>("trace_CRM");
        }



        private RfcConnection createSAPCRMConnection()
        {
            try
            {
                _conn = new RfcConnection(
                builder => builder
                .UseConnectionHost(_connectionHost)
                .UseSystemNumber(_systemNumber)
                .UseSystemId(_systemId)
                .UseLogonUserName(_logonUserName)
                .UseLogonPassword(_logonPassword)
                .UseLogonClient(_logonClient)
                .UseTrace(_trace));
                return _conn;
            }
            catch (Exception ex)
            {
                log.Error("Exception in opening SAP CRM Connection");
                log.Error(ex.Message.ToString());
                return null;
            }
        }

        public RfcConnection CheckSAPCRMConnection()
        {
            if (_conn != null)
                return _conn;
            else
                return createSAPCRMConnection();
        }
        public void ReconnectSAPCRM()
        {
            createSAPCRMConnection();
        }
    }
}


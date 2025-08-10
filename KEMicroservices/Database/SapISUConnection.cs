using log4net;
using Microsoft.Extensions.Configuration;
using NwRfcNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Database
{
    public class SapISUConnection
    {
        static ILog log = LogManager.GetLogger(typeof(SapISUConnection));
        private static RfcConnection _conn;
        private readonly string _connectionHost;
        private readonly string _logonUserName;
        private readonly string _logonPassword;
        private readonly string _logonClient;
        private readonly string _systemNumber;
        private readonly string _systemId;
        private readonly string _trace;

        public SapISUConnection(IConfiguration configuration)
        {
            var _sapConfiguration = configuration.GetSection("SAPISUConnection");
            string _encryptionKey = configuration.GetValue<string>("encryptionKey");
            this._connectionHost = _sapConfiguration.GetValue<string>("connectionHost_ISU");
            this._logonUserName = _sapConfiguration.GetValue<string>("logonUserName_ISU");
            this._logonPassword = EncDec.Decrypt(_sapConfiguration.GetValue<string>("logonPassword_ISU"), _encryptionKey);
            this._logonClient = _sapConfiguration.GetValue<string>("logonClient_ISU");
            this._systemNumber = _sapConfiguration.GetValue<string>("UseSystemNumber_ISU");
            this._systemId = _sapConfiguration.GetValue<string>("UseSystemId_ISU");
            this._trace = _sapConfiguration.GetValue<string>("trace_ISU");
        }

        private RfcConnection createSAPISUConnection()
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
                _conn.Open();
                return _conn;
            }
            catch (Exception ex)
            {
                log.Error("Exception in opening SAP ISU Connection");
                log.Error(ex.Message.ToString());
                return null;
            }
        }

        public RfcConnection CheckSAPISUConnection()
        {
            if (_conn != null)
                return _conn;
            else
                return createSAPISUConnection();
        }
        public void ReconnectSAPISU()
        {
            createSAPISUConnection();
        }
    }
}

using KEMicroservices.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface ISaveTransaction
    {
        void INSERT_RECORD(string transactionName, string stan, string cli, string agentId, string callId, string serviceResponse,
            string field01 = null, string field02 = null, string field03 = null, string field04 = null, string field05 = null, int transactionListId = 0);
    }
}

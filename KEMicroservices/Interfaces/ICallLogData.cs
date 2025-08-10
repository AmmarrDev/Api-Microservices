using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface ICallLogData
    {
        int CALL_LOG_DATA(callLogData callLog);
    }
}

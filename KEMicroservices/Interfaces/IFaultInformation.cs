using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface IFaultInformation
    {
        GetNSISDataOutput ZBAPI_GET_NSIS_DATA_2(getNSISData NSISData);
    }
}

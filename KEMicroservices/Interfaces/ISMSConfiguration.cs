using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface ISMSConfiguration
    {
        string INSER_SMS(smsConfiguration smsConfigure);
        string INSER_SMS_AdvTax(smsAdvTaxConfiguration smsAdvTaConfigure);
    }
}

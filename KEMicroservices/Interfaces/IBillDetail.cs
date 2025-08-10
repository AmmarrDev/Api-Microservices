using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface IBillDetail
    {
        GetConsumerDetailOuput ZBAPI_GET_CONSUMER_DETAILS(getConsumerDetail consumerDetail);
        GetConsumerBillDetailOuput ZBAPI_GET_CONSUMER_BILL_DETAIL(getConsumerBillDetail billDetail);
        RegisterBillComplaintOutput ZBAPI_REGISTER_BILL__COMP(registerBillComplaint registerBillComplaint);
        GetOutStandingAmountOutput ZBAPI_GET_OUTSTANDING__AMNT(getOutStandingAmount outStandingAmount);
    }
}

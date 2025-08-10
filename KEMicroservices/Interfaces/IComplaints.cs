using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface IComplaints
    {
        GetIRIVRAdvanceOutput ZBAPI_IR_IVR__ADV(getIRIVRAdvance irIvrAdvance);
        GetIRIVROutput ZBAPI_IR__IVR(getIRIVR irIvr);
        GetComplaintStatusOutput ZBAPI_COMPLAINT_STATUS(getComplaintStatus complaintStatus);
        RegisterComplaintOutput ZBAPI_REGISTER_COMPLAINT_NEW(registerComplaint newComplaint);
        GetComplaintStatusNewOutput ZBAPI_COMPLAINT_STATUS_NEW(getComplaintStatusNew complaintStatusNew);
        GetComplaintCountOutput ZBAPI_GET_TECH_TCK(getComplaintCount complaintCount);

        GetComplaintBillTCKOutput ZBAPI_GET_BILLING_TCK(getComplaintBillTCK complaintBIllTCK);

        GetComplaintBillStatusOutput ZBAPI_GET_BILLING_STATUS(getComplaintBillStatus complaintBIllStatus);
    }
}

using KEMicroservices.Interfaces;
using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using log4net;
using Newtonsoft.Json;

namespace KEMicroservices.Controllers
{
    [Authorize]
    [Route("api/complaints")]
    [ApiController]
    public class ComplaintsController : ControllerBase
    {
        ILog log = LogManager.GetLogger(typeof(ComplaintsController));
        private readonly IComplaints _complaints;
        public ComplaintsController(IComplaints complaints)
        {
            this._complaints = complaints;
        }

        [HttpPost]
        [Route("getIRIVRAdvance")]
        public ActionResult getIRIVRAdvance(getIRIVRAdvance irIvrAdvance)
        {
            GetIRIVRAdvanceOutput result = _complaints.ZBAPI_IR_IVR__ADV(irIvrAdvance);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }

        [HttpPost]
        [Route("getIRIVR")]
        public ActionResult getIRIVR(getIRIVR irIvr)
        {
            GetIRIVROutput result = _complaints.ZBAPI_IR__IVR(irIvr);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }

        [HttpPost]
        [Route("getComplaintStatus")]
        public ActionResult getComplaintStatus(getComplaintStatus complaintStatus)
        {
            GetComplaintStatusOutput result = _complaints.ZBAPI_COMPLAINT_STATUS(complaintStatus);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }

        [HttpPost]
        [Route("registerComplaint")]
        public ActionResult registerComplaint(registerComplaint newComplaint)
        {
            RegisterComplaintOutput result = _complaints.ZBAPI_REGISTER_COMPLAINT_NEW(newComplaint);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }

        [HttpPost]
        [Route("getComplaintStatusNew")]
        public ActionResult getComplaintStatusNew(getComplaintStatusNew complaintStatusNew)
        {
            GetComplaintStatusNewOutput result = _complaints.ZBAPI_COMPLAINT_STATUS_NEW(complaintStatusNew);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }

        [HttpPost]
        [Route("getComplaintCount")]
        public ActionResult getComplaintCount(getComplaintCount complaintCount)
        {
            GetComplaintCountOutput result = _complaints.ZBAPI_GET_TECH_TCK(complaintCount);
            log.Debug(complaintCount.stan + " ==> Response Received: " + JsonConvert.SerializeObject(result));
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                var count = 0;
                foreach (GetTicketsTable res in result.TICKETS)
                {
                    if(res.STATUS.ToString().Trim() == "Open")
                    {
                        count = count + 1;
                    }
                }
                result.OPEN_TICKET_COUNT = count;
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }
        [HttpPost]
        [Route("getComplaintBillTCK")]
        public ActionResult getComplaintBillTCK(getComplaintBillTCK complaintBillTCK)
        {
            GetComplaintBillTCKOutput result = _complaints.ZBAPI_GET_BILLING_TCK(complaintBillTCK);
            dynamic finalResponse = new ExpandoObject();
            log.Info("Result of ZBAPI_GET_BILLING_TCK: " + result);
            if (result != null)
            {
                
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }
        [HttpPost]
        [Route("getComplaintBillStatus")]
        public ActionResult getComplaintBillStatus(getComplaintBillStatus complaintBillStatus)
        {
             GetComplaintBillStatusOutput result = _complaints.ZBAPI_GET_BILLING_STATUS(complaintBillStatus);
            dynamic finalResponse = new ExpandoObject();
            log.Info("Result of ZBAPI_GET_BILLING_STATUS: " + result);
            if (result != null)
            {
                
                finalResponse.responseCode = "success";
                finalResponse.response = result;
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                finalResponse.response = null;
                return NotFound(finalResponse);
            }
        }
    }
}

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

namespace KEMicroservices.Controllers
{
    [Authorize]
    [Route("api/bill")]
    [ApiController]
    public class BillDetailController : ControllerBase
    {
        private readonly IBillDetail _billDetail;
        public BillDetailController(IBillDetail billDetail)
        {
            this._billDetail = billDetail;
        }

        [HttpPost]
        [Route("getConsumerDetail")]
        public ActionResult getConsumerDetail(getConsumerDetail consumerDetail)
        {
            GetConsumerDetailOuput result = _billDetail.ZBAPI_GET_CONSUMER_DETAILS(consumerDetail);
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
        [Route("getBillDetail")]
        public ActionResult getConsumerBillDetail(getConsumerBillDetail billDetail)
        {
            GetConsumerBillDetailOuput result = _billDetail.ZBAPI_GET_CONSUMER_BILL_DETAIL(billDetail);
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
        [Route("registerBillComplaint")]
        public ActionResult registerBillComplaint(registerBillComplaint registerBillComplaint)
        {
            RegisterBillComplaintOutput result = _billDetail.ZBAPI_REGISTER_BILL__COMP(registerBillComplaint);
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
        [Route("getOutStandingAmount")]
        public ActionResult getOutStandingAmount(getOutStandingAmount outStandingAmount)
        {
            GetOutStandingAmountOutput result = _billDetail.ZBAPI_GET_OUTSTANDING__AMNT(outStandingAmount);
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
    }
}

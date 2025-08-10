using KEMicroservices.Interfaces;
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
    [Route("api/sms")]
    [ApiController]
    public class SMSConfigurationController : ControllerBase
    {
        private readonly ISMSConfiguration _smsConfiguration;
        public SMSConfigurationController(ISMSConfiguration smsConfiguration)
        {
            this._smsConfiguration = smsConfiguration;
        }

        [HttpPost]
        [Route("sendSMS")]
        public ActionResult sendSMS(smsConfiguration smsConfigure)
        {
            string result = _smsConfiguration.INSER_SMS(smsConfigure);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = "Record Inserted Successfully";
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
        [Route("sendAdvTaxSMS")]
        public ActionResult sendAdvTaxSMS(smsAdvTaxConfiguration smsAdvTaxConfigure)
        {
            string result = _smsConfiguration.INSER_SMS_AdvTax(smsAdvTaxConfigure);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = "Record Inserted Successfully";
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

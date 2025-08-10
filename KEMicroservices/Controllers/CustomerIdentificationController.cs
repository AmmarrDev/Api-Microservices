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
    [Route("/")]
    [Route("api/customer")]
    [ApiController]
    public class CustomerIdentificationController : ControllerBase
    {
        private readonly ICustomerIdentification _customerIdentification;
        public CustomerIdentificationController(ICustomerIdentification customerIdentification)
        {
            this._customerIdentification = customerIdentification;
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Index()
        {
            return base.Content("<div><h1>Powered By C Square Consulting (Pvt.) Ltd</h1></div>", "text/html");
        }

        [HttpPost]
        [Route("getMobileNumber")]
        public ActionResult getMobileNumber(getMobileNo mobileNo)
        {
            GetMobileNoOutput result = _customerIdentification.ZBAPI_GET_MOBILE__NO(mobileNo);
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
        [Route("getCAFromCLI")]
        public ActionResult getCAFromCLI(getCAFromCLI getCLI)
        {
            GetCAFromCLIOutput result = _customerIdentification.ZBAPI_GET_CA_FROM__CLI(getCLI);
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
        [Route("checkConsumerCategory")]
        public ActionResult checkConsumerCategory(checkConsumerCategory consumerCategory)
        {
            CheckConsumerCategoryOtput result = _customerIdentification.ZBAPI_CHK_CONSUMER_CATEGORY(consumerCategory);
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
        [Route("checkContractAccount")]
        public ActionResult checkContractAccount(checkContractAccount contractAccount)
        {
            CheckContractAccountOutput result = _customerIdentification.ZBAPI_CHECK_CONTRACT_ACCOUNT(contractAccount);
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
        [Route("checkAccountDTS")]
        public ActionResult checkAccountDTS(checkContAccountDTS contAccountDTS)
        {
            CheckContAccountDTSOutput result = _customerIdentification.ZBAPI_CHK_CONT_ACCOUNT_DTS(contAccountDTS);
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
        [Route("checkStarConsumer")]
        public ActionResult checkStarConsumer(checkStarConsumer starConsumer)
        {
            CheckStarConsumerOutput result = _customerIdentification.ZBAPI_CHK_STAR_CONSUMER(starConsumer);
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
        [Route("checkContractDTS")]
        public ActionResult checkContractDTS(checkContractDTS contractDTS)
        {
            CheckContractDTSOutput result = _customerIdentification.ZBAPI_CHK_CONTRACT_DTS(contractDTS);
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

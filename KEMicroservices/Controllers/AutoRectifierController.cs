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
    [Route("api/autoRectifier")]
    [ApiController]
    public class AutoRectifierController : ControllerBase
    {
        private readonly IAutoRectifier _autoRectifier;
        public AutoRectifierController(IAutoRectifier autoRectifier)
        {
            this._autoRectifier = autoRectifier;
        }

        [HttpPost]
        [Route("getTicketInfoNew")]
        public ActionResult getTicketInfo(getTicketInfoNew ticketInfo)
        {
            TicketInfoNewOutput result = _autoRectifier.ZBAPI_SERVICE_TICKET_INFO_NEW(ticketInfo);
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
        [Route("changeTicketStatusNew")]
        public ActionResult changeTicketStatusNew(changeTicketStatusNew ticketStatusNew)
        {
            ChangeTicketStatusNewOutput result = _autoRectifier.ZBAPI_CHNG_TKT_STAT_NEW(ticketStatusNew);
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
        [Route("changeTicketStatusFinal")]
        public ActionResult changeTicketStatusFinal(changeTicketStatusFinal ticketStatusFinal)
        {
            ChangeTicketStatusFinalOutput result = _autoRectifier.ZBAPI_CHNG_TKT_STAT_HT_LT_FINL(ticketStatusFinal);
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
        [Route("getTicketInfoNewCAS")]
        public ActionResult getTicketInfoCAS(getTicketInfoNewCAS ticketInfoCAS)
        {
            TicketInfoNewOutput result = _autoRectifier.ZBAPI_SERVICE_TICKET_INFO_NEW_CAS(ticketInfoCAS);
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
        [Route("getTicketInfoNewCASUpdate")]
        public ActionResult getTicketInfoNewCAUpdate(getTicketInfoNewCAS ticketInfoCASUpdate)
        {
            int result = _autoRectifier.ZBAPI_SERVICE_TICKET_INFO_NEW_CAS_UPDATE(ticketInfoCASUpdate);
            dynamic finalResponse = new ExpandoObject();
            if (result != 0)
            {
                finalResponse.responseCode = "success";
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                return NotFound(finalResponse);
            }
        }

        [HttpPost]
        [Route("getTicketInfoNewStatusUpdate")]
        public ActionResult getTicketInfoNewStatusUpdate(getTicketInfoNew ticketInfo)
        {
            int result = _autoRectifier.ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_STATUS(ticketInfo);
            dynamic finalResponse = new ExpandoObject();
            if (result != 0)
            {
                finalResponse.responseCode = "success";
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                return NotFound(finalResponse);
            }
        }

        [HttpPost]
        [Route("getTicketInfoNewTATUpdate")]
        public ActionResult getTicketInfoNewTATUpdate(getTicketInfoNew ticketInfo)
        {
            int result = _autoRectifier.ZBAPI_SERVICE_TICKET_INFO_NEW_UPDATE_TAT(ticketInfo);
            dynamic finalResponse = new ExpandoObject();
            if (result != 0)
            {
                finalResponse.responseCode = "success";
                return Ok(finalResponse);
            }
            else
            {
                finalResponse.responseCode = "error";
                return NotFound(finalResponse);
            }
        }
    }
}

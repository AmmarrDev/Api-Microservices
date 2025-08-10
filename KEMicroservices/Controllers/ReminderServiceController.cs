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
    [Route("api/reminderService")]
    [ApiController]
    public class ReminderServiceController : ControllerBase
    {
        private readonly IReminderService _reminderService;
        public ReminderServiceController(IReminderService reminderService)
        {
            this._reminderService = reminderService;
        }

        [HttpPost]
        [Route("starConsumer")]
        public ActionResult starConsumer(starConsumer strConsumer)
        {
            StarConsumerOutput result = _reminderService.ZBAPI_STAR_CONSUMER(strConsumer);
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
        [Route("starConsumerC")]
        public ActionResult starConsumerC(starConsumerC strConsumerC)
        {
            StarConsumerCOutput result = _reminderService.ZBAPI_STAR_CONSUMER_C(strConsumerC);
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

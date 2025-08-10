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
    [Route("api/callLogData")]
    [ApiController]
    public class CallLogDataController : ControllerBase
    {
        private readonly ICallLogData _callLog;

        public CallLogDataController(ICallLogData callLog)
        {
            this._callLog = callLog;
        }

        [HttpPost]
        public ActionResult callLogData(callLogData callLog)
        {
            int result = _callLog.CALL_LOG_DATA(callLog);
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

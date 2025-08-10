using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Controllers
{
    [Route("api/feedback")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {

        private readonly IFeedback _feedback;

        public FeedbackController(IFeedback fdback)
        {
            this._feedback = fdback;
        }

        [HttpPost]
        public ActionResult callLogData(feedback fdback)
        {
            int result = _feedback.FEEDBACK(fdback);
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

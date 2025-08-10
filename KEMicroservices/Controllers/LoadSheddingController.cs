using KEMicroservices.Interfaces;
using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Dynamic;

namespace KEMicroservices.Controllers
{
    [Authorize]
    [Route("api/loadShedding")]
    [ApiController]
    public class LoadSheddingController : ControllerBase
    {
        private readonly ILoadShedding _loadShedding;
        public LoadSheddingController(ILoadShedding loadShedding)
        {
            this._loadShedding = loadShedding;
        }

        [HttpPost]
        [Route("getFeederData")]
        public ActionResult getFeederData(getFeederData feederData)
        {
            GetFeederData result = this._loadShedding.GET_FEEDER_DATA(feederData);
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

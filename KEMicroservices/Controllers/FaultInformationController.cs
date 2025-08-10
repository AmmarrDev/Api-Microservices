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
    [Route("api/faultInfo")]
    [ApiController]
    public class FaultInformationController : ControllerBase
    {
        private readonly IFaultInformation _faultInformation;
        public FaultInformationController(IFaultInformation faultInformation)
        {
            this._faultInformation = faultInformation;
        }

        [HttpPost]
        [Route("getNSISData")]
        public ActionResult getNSISData(getNSISData NSISData)
        {
            GetNSISDataOutput result = _faultInformation.ZBAPI_GET_NSIS_DATA_2(NSISData);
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

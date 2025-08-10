using KEMicroservices.Database;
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
    [Route("api/language")]
    [ApiController]
    public class LanguageController : ControllerBase
    {
        private readonly ILanguage _language;
        public LanguageController(ILanguage language)
        {
            this._language = language;
        }

        [HttpPost]
        [Route("getLanguage")]
        public ActionResult getLanguage(getLanguage getLang)
        {
            Language result = _language.GET_LANGUAGE(getLang);
            dynamic finalResponse = new ExpandoObject();
            if (result != null)
            {
                if(result.existence == null)
                {
                    result.existence = "yes";
                    finalResponse.responseCode = "success";
                }
                else
                {
                    finalResponse.responseCode = "failure";
                }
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
        [Route("setLanguage")]
        public ActionResult setLanguage(setLanguage setLang)
        {
            int result = _language.SET_LANGUAGE(setLang);
            dynamic finalResponse = new ExpandoObject();
            if (result != 0)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = true;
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
        [Route("updateLanguage")]
        public ActionResult updateLanguage(updateLanguage updateLang)
        {
            int result = _language.UPDATE_LANGUAGE(updateLang);
            dynamic finalResponse = new ExpandoObject();
            if (result != 0)
            {
                finalResponse.responseCode = "success";
                finalResponse.response = true;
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

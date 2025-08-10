using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KEMicroservices.Models;
using System.Dynamic;


namespace KEMicroservices.Controllers
{
    [Authorize]
    [Route("api/menuCount")]
    [ApiController]

    public class MenuCountController: ControllerBase
    {
        private readonly IMenuCount _menuCount;

        public MenuCountController(IMenuCount menuCount)
        {
            this._menuCount = menuCount;
        }

        [HttpPost]
        public ActionResult menuCount(menuCount menuC)
        {
            GetMenuCount result = _menuCount.MENU_COUNT(menuC);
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

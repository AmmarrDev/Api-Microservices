using KEMicroservices.Interfaces;
using KEMicroservices.RequestModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Controllers
{
    [AllowAnonymous]
    [Route("api/authentication")]
    [ApiController]
    public class AuthenticationController : Controller
    {
        private readonly IJwtHandler _jwtHandler;

        public AuthenticationController(IJwtHandler jwtHandler)
        {
            this._jwtHandler = jwtHandler;
        }

        [HttpPost]
        public ActionResult generateToken([FromBody] Authentication auth)
        {
            var token = _jwtHandler.generateToken(auth);
            if (token == null)
                return Unauthorized();
            return Ok(token);
        }

    }
}

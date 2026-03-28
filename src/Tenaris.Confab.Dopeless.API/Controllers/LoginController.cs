using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using System;
using System.Net;
using System.Threading.Tasks;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;

namespace Tenaris.Confab.Dopeless.API.Controllers
{
   
    public class LoginController : Controller
    {
        private readonly IApplicationServiceUser applicationServiceUser;        

        public LoginController(IApplicationServiceUser applicationServiceUser)
        {
            this.applicationServiceUser = applicationServiceUser;                        
        }

        [HttpPost]
        [Route("login")]
        [AllowAnonymous]
        public ActionResult<ResponseUserDTO> Login([FromBody] RequestUserDTO request)
        {                                    
            var response = applicationServiceUser.Login(request);

            if (!response.IsAuthenticate)
                return BadRequest(response);

            return Ok(response);

        }

    }
}

using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;
using Tenaris.Confab.Dopeless.Application.Service;

namespace Tenaris.Confab.Dopeless.API.Controllers
{
    [Route("inspection")]
    public class InspectionController : Controller
    {
        private readonly IMapper mapper;
        private readonly IApplicationServiceInspection applicationServiceInspection;
        public InspectionController(IApplicationServiceInspection applicationServiceInspection, IMapper mapper)
        {
            this.mapper = mapper;
            this.applicationServiceInspection = applicationServiceInspection;
        }
        

        [HttpGet]
        [Route("GetTool/{code}")]
        [Authorize]
        public ActionResult<ToolDTO> GetTool(string code)
        {

            ErrorDTO errorDto = new();
            var result = applicationServiceInspection.GetTool(code, ref errorDto);

            if (result == null)
                return BadRequest(new ToolDTO() { Error = errorDto });

            return Ok(result);

        }

        [HttpPost]
        [Route("GetDefects")]
        [Authorize]
        public ActionResult<ResponseDefectsDTO> GetDefects([FromBody] RequestDefectsDTO request)
        {            
            ErrorDTO errorDto = new();

            var defects = applicationServiceInspection.GetDefects(request, ref errorDto);

            var response = new ResponseDefectsDTO
            {
                Error = errorDto,
                Defects = defects
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }


        [HttpPost]
        [Route("GetDefectsDone")]
        [Authorize]
        public ActionResult<ResponseDefectsDoneDTO> GetDefectsDone([FromBody] RequestDefectsDoneDTO request)
        {
            ErrorDTO errorDto = new();

            var defects = applicationServiceInspection.GetDefectsDone(request, ref errorDto);

            var response = new ResponseDefectsDoneDTO
            {
                Error = errorDto,
                DefectsDone = defects
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetReasons")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetReasons()
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetReasons(ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetTypesSolder")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetTypesSolder()
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetTypesSolder(ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetTypesMTE")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetTypesMTE()
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetTypesMTE(ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetPendenciesMTE")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetPendenciesMTE()
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetPendenciesMTE(ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetWorkflowsMTE/{userCode}/{typeMTE}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetWorkflowsMTE(int userCode, string typeMTE)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetWorkflowsMTE(userCode, typeMTE, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetPulmao/{idPlant}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetPulmao(string idPlant)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetPulmao(idPlant, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetCourtyard")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetCourtyard()
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetCourtyard(ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetCourt/{courtyard}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetCourt(string courtyard)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetCourt(courtyard, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpGet]
        [Route("GetPart/{courtyard}/{court}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetPart(string courtyard, int court)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInspection.GetPart(courtyard, court, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }

    }
}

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
    [Route("pipe")]
    public class PipeController : Controller
    {
        private readonly IMapper mapper;
        private readonly IApplicationServicePipe applicationServicePipe;
        public PipeController(IApplicationServicePipe applicationServicePipe, IMapper mapper)
        {
            this.mapper = mapper;
            this.applicationServicePipe = applicationServicePipe;
        }      

        [HttpGet]
        [Route("GetPieceConfab/{pieceThird}")]
        [Authorize]
        public ActionResult<PieceConfabDTO> GetPieceConfab(string pieceThird)
        {

            ErrorDTO errorDto = new();
            var result = applicationServicePipe.GetPieceConfab(pieceThird, ref errorDto);            

            if (result == null)
                return BadRequest(new PieceConfabDTO() {Error = errorDto});

            return Ok(result);

        }

        [HttpGet]
        [Route("GetPieceURC/{pieceURC}")]
        [Authorize]
        public ActionResult<PieceConfabDTO> GetPieceURC(string pieceURC)
        {

            ErrorDTO errorDto = new();
            var result = applicationServicePipe.GetPieceURC(pieceURC, ref errorDto);

            if (result == null)
                return BadRequest(new PieceConfabDTO() { Error = errorDto });

            return Ok(result);

        }
        

        [HttpGet]
        [Route("GetPipes/{orderNumber}")]
        [Authorize]
        public ActionResult<ResponsePipesDTO> GetPipes(string orderNumber)
        {

            ErrorDTO errorDto = new();
            var result = applicationServicePipe.GetPipes(orderNumber);

            if (result.Error != null)
                return BadRequest(result);

            return Ok(result);

        }

        [HttpPost]
        [Route("GetAccessories")]
        [Authorize]
        public ActionResult<ResponseAccessoriesDTO> GetAccessories([FromBody] RequestAccessoriesDTO request)
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;

            var userCode = identity.Claims
                .Where(x => x.Type == ClaimTypes.NameIdentifier)
                .FirstOrDefault()?.Value;

            ErrorDTO errorDto = new();
            List<AccessoriesDTO> accessoriesDTO = new();

            var resultEntry = applicationServicePipe.GetAcessories(userCode, request, ref accessoriesDTO, ref errorDto);

            var response = new ResponseAccessoriesDTO
            {
                Error = errorDto,
                Accessories = accessoriesDTO
            };

            if (response.Error != null)
                return BadRequest(response);

            return Ok(response);

        }


        [HttpGet]
        [Route("GetPieceByTag/{tag}")]
        [Authorize]
        public ActionResult<ResponsePieceTrackingDTO> GetPieceByTag(string tag)
        {
            ErrorDTO errorDto = null;
            var result = applicationServicePipe.GetPieceByTag(tag, ref errorDto);

            if (errorDto != null)
                return BadRequest(new ResponsePieceTrackingDTO() { Error = errorDto });

            return Ok(result);

        }

        [HttpPost]
        [Route("AddPipe")]
        [Authorize]
        public ActionResult<ResponseCreateDTO> AddPipe([FromBody] RequestAddPipeDTO request)
        {
            var resultAdd = applicationServicePipe.AddPipe(request);

            if (!resultAdd.status)
                return BadRequest(resultAdd);

            return Ok(resultAdd);
        }

        [HttpGet]
        [Route("GetPieceInformation/{tag}")]
        [Authorize]
        public ActionResult<ResponsePieceInformationDTO> GetPieceInformation(string tag)
        {
            ErrorDTO errorDto = null;
            var result = applicationServicePipe.GetPieceInformation(tag, ref errorDto);

            if (errorDto != null)
                return BadRequest(new ResponsePieceInformationDTO() { Error = errorDto });

            return Ok(result);

        }

        [HttpPost]
        [Route("GetPositionStation")]
        [Authorize]
        public ActionResult<ResponsePositionStationDTO> GetPositionStation([FromBody] RequestStructureFactory request)
        {
            ErrorDTO errorDto = null;
            var result = applicationServicePipe.GetPositionStation(request, ref errorDto);

            if (errorDto != null)
                return BadRequest(new ResponsePositionStationDTO() { Error = errorDto });

            return Ok(result);

        }

        [HttpGet]
        [Route("GetTracking/{pipenumber}/{ordernumber}")]
        [Authorize]
        public ActionResult<ResponseTrackingDTO> GetTracking(string pipenumber, string ordernumber)
        {
            ErrorDTO errorDto = null;
            var result = applicationServicePipe.GetTracking(pipenumber, ordernumber, ref errorDto);

            if (errorDto != null)
                return BadRequest(new ResponseTrackingDTO() { Error = errorDto });

            return Ok(result);

        }
    }
}

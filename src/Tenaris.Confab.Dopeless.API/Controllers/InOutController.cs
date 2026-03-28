using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;
using Tenaris.Confab.Dopeless.Application.Service;

namespace Tenaris.Confab.Dopeless.API.Controllers
{
    [Route("inout")]
    public class InOutController : Controller
    {
        private readonly IMapper mapper;
        private readonly IApplicationServiceInOut applicationServiceInOut;
        private readonly ILogService logService;
             
        public InOutController(IApplicationServiceInOut applicationServiceInOut, IMapper mapper, ILogService logService)
        {
            this.mapper = mapper;
            this.applicationServiceInOut = applicationServiceInOut;
            this.logService = logService;
        }

        [HttpPost]
        [Route("PieceReaded")]
        [Authorize]
        public ActionResult<ResponsePieceDTO> PieceReaded([FromBody] RequestPieceDTO request)
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;

            var userCode = identity.Claims
                .Where(x => x.Type == ClaimTypes.NameIdentifier)
                .FirstOrDefault()?.Value;


            var askForConfirmation = request.AskForConfirmation;
            var askForConfirmationMTE = request.askForConfirmationMTE;
            var askForConfirmationReturn = request.AskForConfirmationReturn;

            var askForConfirmationPulmaoD = request.AskForConfirmationPulmaoD;
            var askForConfirmationPulmaoG = request.AskForConfirmationPulmaoG;


            ErrorDTO errorDto = new();
            List<InspectionDTO> inspectionDTO = new();
            List<AccessoriesDTO> accessoriesDTO = new();
            List<NotesDTO> notesDTO = new();
            List<GenericDTO> consumables = new();

            var resultEntry = applicationServiceInOut.PieceReaded(userCode, request, ref askForConfirmationReturn, ref askForConfirmationMTE, ref askForConfirmationPulmaoD, ref askForConfirmationPulmaoG, ref accessoriesDTO, ref inspectionDTO, ref notesDTO, ref consumables, ref errorDto);

            var response = new ResponsePieceDTO
            {
                Status = resultEntry,
                PieceNumber = request.PieceNumber,
                AskForConfirmation = askForConfirmation,
                AskForConfirmationMTE = askForConfirmationMTE,
                AskForConfirmationReturn = askForConfirmationReturn,
                AskForConfirmationPulmaoD = askForConfirmationPulmaoD,
                AskForConfirmationPulmaoG = askForConfirmationPulmaoG,
                ContextError = errorDto?.context,
                MsgError = errorDto?.description,
                TypeError = errorDto?.type,
                RequestError = errorDto?.request,
                Inspections = inspectionDTO,
                Accessories= accessoriesDTO,
                Notes= notesDTO,
                Consumables= consumables,
            };

            if (!response.Status)
                return BadRequest(response);

            return Ok(response);

        }

        [HttpPost]
        [Route("PieceEntry")]
        [Authorize]
        public ActionResult<ResponsePieceDTO> PieceEntry([FromBody] RequestPieceDTO request)
        {

            this.logService.RegistrarInfo("PieceEntry", "", request);

            var identity = HttpContext.User.Identity as ClaimsIdentity;

            var userCode = identity.Claims
                .Where(x => x.Type == ClaimTypes.NameIdentifier)
                .FirstOrDefault()?.Value;

            
            var askForConfirmation = request.AskForConfirmation;            
            var askForConfirmationReturn = request.AskForConfirmationReturn;
            var askConfirmTransfAplic = request.AskConfirmTransfAplic;
            var askConfirmTransfTuboXAplic = request.AskConfirmTransfTuboXAplic;
            var askForConfirmationMTE = request.askForConfirmationMTE;



            ErrorDTO errorDto = new();
            bool registerMTE = false;
            bool transferMTE = false;
            bool registerPulmao = false;
            var resultEntry = applicationServiceInOut.PieceEntry(userCode, request, request.ConfirmNewInput, ref askForConfirmation, ref askForConfirmationReturn, ref askForConfirmationMTE, ref askConfirmTransfAplic, ref askConfirmTransfTuboXAplic, ref registerMTE, ref transferMTE, ref registerPulmao, ref errorDto);

            var response = new ResponsePieceDTO
            {
                Status = resultEntry,
                PieceNumber = request.PieceNumber,
                AskForConfirmation = askForConfirmation,
                AskForConfirmationReturn = askForConfirmationReturn,
                AskConfirmTransfAplic = askConfirmTransfAplic,
                AskConfirmTransfTuboXAplic = askConfirmTransfTuboXAplic,
                AskForConfirmationMTE = askForConfirmationMTE,
                ContextError = errorDto?.context,
                MsgError = errorDto?.description,
                TypeError = errorDto?.type,
                RequestError = errorDto?.request,
                RegisterMTE = registerMTE,
                TransferMTE= transferMTE,
                RegisterPulmao = registerPulmao
            };

            if (!response.Status)
                return BadRequest(response);

            return Ok(response);

        }


        [HttpGet]
        [Route("GetBusiness/{idUser}/{station}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetBusiness(int idUser, string station)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInOut.GetBusiness(idUser, station, ref errorDto);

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
        [Route("GetPlant/{idUser}/{business}/{station}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetPlant(int idUser, string business, string station)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInOut.GetPlant(idUser, business, station, ref errorDto);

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
        [Route("GetPlantType/{business}/{plant}/{producttype}/{surface}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetPlantType(string business, string plant, string producttype, string surface)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInOut.GetPlantType(business, plant, producttype, surface, ref errorDto);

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
        [Route("GetProductType/{idUser}/{business}/{plant}/{station}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetProductType(int idUser, string business, string plant, string producttype, string station)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInOut.GetProductType(idUser, business, plant, station, ref errorDto);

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
        [Route("GetSurface/{idUser}/{business}/{plant}/{producttype}/{station}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetSurface(int idUser, string business, string plant, string producttype, string station)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInOut.GetSurface(idUser, business, plant, producttype, station, ref errorDto);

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
        [Route("GetStation/{idUser}/{business}/{plant}/{planttype}/{producttype}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetStation(int idUser, string business, string plant, string planttype, string producttype)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceInOut.GetStation(idUser, business, plant, planttype, producttype, ref errorDto);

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

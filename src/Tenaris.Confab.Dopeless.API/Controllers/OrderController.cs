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
    [Route("order")]
    public class OrderController : Controller
    {
        private readonly IMapper mapper;
        private readonly IApplicationServiceOrder applicationServiceOrder;
        public OrderController(IApplicationServiceOrder applicationServiceOrder, IMapper mapper)
        {
            this.mapper = mapper;
            this.applicationServiceOrder = applicationServiceOrder;
        }
       
        [HttpPost]
        [Route("GetApplicationData")]
        [Authorize]
        public ActionResult<ResponsePieceDTO> GetApplicationData([FromBody] RequestApplicationDataDTO request)
        {
            ErrorDTO errorDto = new();
            var resultEntry = applicationServiceOrder.GetApplicationData(request, ref errorDto);

            if(resultEntry ==null)
                return BadRequest(null);

            return Ok(resultEntry);
        }

        [HttpGet]
        [Route("GetApplication/{pieceNumber}")]
        [Authorize]
        public ActionResult<ResponseApplicationDTO> GetApplication(string pieceNumber)
        {
            var result = applicationServiceOrder.GetApplication(pieceNumber);

            if (result.ApplicationWork == null)
                return BadRequest(result);

            return Ok(result);

        }

        [HttpPost]
        [Route("CreateOrder")]
        [Authorize]
        public ActionResult<ResponseCreateDTO> CreateOrder([FromBody] RequestApplicationDataDTO request)
        {            
            var resultEntry = applicationServiceOrder.CreateOrder(request);

            if (!resultEntry.status)
                return BadRequest(resultEntry);

            return Ok(resultEntry);
        }


        [HttpGet]
        [Route("GetRoute/{plant}/{plantType}/{productType}/{surface}/{orderNumber}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetRoute(string plant, string plantType, string productType, string surface, string orderNumber)
        {
            ErrorDTO errorDto = new();
            
            var data = applicationServiceOrder.GetRoute(plant, plantType, productType, surface, orderNumber, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            return Ok(response);

        }

        [HttpGet]
        [Route("GetSuppliersByConsumable/{plant}/{plantType}/{productType}/{surface}/{orderNumber}/{typeConsumable}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetSuppliersByConsumable(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceOrder.GetSuppliersByConsumable(plant, plantType, productType, surface, orderNumber, typeConsumable, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            return Ok(response);

        }

        [HttpGet]
        [Route("GetCodesMaterialBySupplier/{plant}/{plantType}/{productType}/{surface}/{orderNumber}/{typeConsumable}/{supplier}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetCodesMaterialBySupplier(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, string supplier)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceOrder.GetCodesMaterialBySupplier(plant, plantType, productType, surface, orderNumber, typeConsumable, supplier, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            return Ok(response);

        }

        [HttpGet]
        [Route("GetBatchesMaterialBySupplier/{plant}/{plantType}/{productType}/{surface}/{orderNumber}/{typeConsumable}/{supplier}/{codeMaterial}")]
        [Authorize]
        public ActionResult<ResponseGenericDTO> GetBatchesMaterialBySupplier(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, string supplier, string codeMaterial)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceOrder.GetBatchesMaterialBySupplier(plant, plantType, productType, surface, orderNumber, typeConsumable, supplier, codeMaterial, ref errorDto);

            var response = new ResponseGenericDTO
            {
                Error = errorDto,
                ListData = data
            };

            return Ok(response);

        }


        [HttpGet]
        [Route("GetRouteConsumable/{plant}/{plantType}/{productType}/{surface}/{orderNumber}/{typeConsumable}")]
        [Authorize]
        public ActionResult<ResponseRouteConsumableDTO> GetRouteConsumable(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable)
        {
            ErrorDTO errorDto = new();

            var data = applicationServiceOrder.GetRouteConsumable(plant, plantType, productType, surface, orderNumber, typeConsumable, ref errorDto);

            var response = new ResponseRouteConsumableDTO
            {
                Error = errorDto,
                Data = data
            };

            return Ok(response);

        }
    }
}

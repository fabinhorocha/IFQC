using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Dopeless.Application.DTO;

namespace Tenaris.Confab.Dopeless.Application.Interfaces
{
    public interface IApplicationServiceOrder
    {
        ResponseApplicationDataDTO? GetApplicationData(RequestApplicationDataDTO appData, ref ErrorDTO errorMessageDto);

        ResponseApplicationDTO GetApplication(string piecenumber);

        ResponseCreateDTO CreateOrder(RequestApplicationDataDTO appData);

        List<GenericDTO> GetRoute(string plant, string plantType, string productType, string surface, string orderNumber, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetSuppliersByConsumable(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetCodesMaterialBySupplier(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, string supplier, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetBatchesMaterialBySupplier(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, string supplier, string codeMaterial, ref ErrorDTO errorMessageDto);

        RouteConsumableDTO GetRouteConsumable(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, ref ErrorDTO errorMessageDto);
    }
}

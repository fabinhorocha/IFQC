using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services;

namespace Tenaris.Confab.Dopeless.Application.Service
{
    public class ApplicationServiceOrder : IApplicationServiceOrder
    {

        private readonly ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService;
        private readonly ITrackingService trackingService;
        private readonly ISRQF1Service sRQF1Service;
        private readonly IMapper mapper;
        public ApplicationServiceOrder(ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService, ISRQF1Service sRQF1Service, ITrackingService trackingService, IMapper mapper)
        {
            this.sRQF1_BeneficiamentosService = sRQF1_BeneficiamentosService;
            this.trackingService = trackingService;
            this.sRQF1Service = sRQF1Service;
            this.mapper = mapper;
        }        

        public ResponseApplicationDataDTO? GetApplicationData(RequestApplicationDataDTO appData, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var appDataResult = this.sRQF1Service.GetApplicationData(appData.Order, appData.Plant, appData.PlantType, appData.ProductType, appData.Surface, appData.PieceNumber, ref errorMessage);

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            if (appDataResult != null)
            {
                return new ResponseApplicationDataDTO
                {
                    IdBatch = int.MinValue,
                    OrderName = appDataResult.p_obra + " " + appDataResult.p_linha + " " + appDataResult.p_entre,
                    Length = appDataResult.p_comprimento_nom,
                    Diameter = appDataResult.p_unid_diametro == "\"" ? appDataResult.p_diametro * 25.4 : appDataResult.p_diametro,
                    Thickness = appDataResult.p_unid_espessura == "\"" ? appDataResult.p_espessura * 25.4 : appDataResult.p_espessura,
                    Norm = appDataResult.p_norma,
                    Grade = appDataResult.p_grau,
                    Customer = appDataResult.p_cliente,
                    Courtyard = appDataResult.p_patio,
                    Court = appDataResult.p_quadra,
                    Part = appDataResult.p_lote,
                    Run = appDataResult.p_corrida,
                    TotalOrder = appDataResult.p_total_pedido,
                    TotalWeight = appDataResult.p_total_peso,
                    TotalLength = appDataResult.p_total_comprimento,
                    TotalParts = appDataResult.p_total_pecas,
                    WeightTheory = appDataResult.p_peso_teorico,
                    TolMaxLengthAplic = appDataResult.p_tol_max_comprimento
                };
            }

            return null;
        }        

        public ResponseApplicationDTO GetApplication(string piecenumber)
        {
            Error errorMessage = null;
            var result = mapper.Map<ResponseApplicationDTO>(this.sRQF1_BeneficiamentosService.GetApplication(piecenumber, ref errorMessage));

            if (result == null)
                result = new ResponseApplicationDTO();

            result.Error = errorMessage == null ? null : mapper.Map<ErrorDTO>(errorMessage);

            return result;
        }


        public ResponseCreateDTO CreateOrder(RequestApplicationDataDTO appData)
        {
            ErrorDTO errorMessageDto = null;
            Error errorMessage = null;

            var order = this.trackingService.GetApplicationInformation(appData.Order, ref errorMessage);
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);
            if(errorMessage!=null) return new ResponseCreateDTO { status = false, Error = errorMessageDto };
            if (order != null) return new ResponseCreateDTO { status = true, Error = errorMessageDto };

            
            var appDataSRQ = GetApplicationData(appData, ref errorMessageDto);
            if (appDataSRQ == null) return new ResponseCreateDTO { status = false, Error = errorMessageDto };

            var idMachine = 89;
            var heatTreatmentType = "F6";
            var result = this.trackingService.CreateOrder(
                idMachine,
                appDataSRQ.OrderName,
                appDataSRQ.Customer,
                appDataSRQ.Norm,
                appDataSRQ.Diameter,
                appDataSRQ.Thickness,
                appDataSRQ.Length,
                appDataSRQ.Grade,
                appData.ProductType,
                heatTreatmentType,
                ref errorMessage
                );

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return new ResponseCreateDTO
            {
                status = result,
                Error  = errorMessageDto
            };
        }

        public List<GenericDTO> GetRoute(string plant, string plantType, string productType, string surface, string orderNumber, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_apli_nr_obra = orderNumber.Split(' ')[0],
                p_apli_nr_linha = orderNumber.Split(' ')[1],
                p_apli_ct_entre = orderNumber.Split(' ')[2],
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = plant,
                p_cada_cd_tp_fabrica = plantType,
                p_tipr_cd = productType,
                p_cada_cd_superficie = surface,

            };

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1_BeneficiamentosService.GetRoute(dataPieceModel, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetSuppliersByConsumable(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_apli_nr_obra = orderNumber.Split(' ')[0],
                p_apli_nr_linha = orderNumber.Split(' ')[1],
                p_apli_ct_entre = orderNumber.Split(' ')[2],
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = plant,
                p_cada_cd_tp_fabrica = plantType,
                p_tipr_cd = productType,
                p_cada_cd_superficie = surface,

            };

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetSuppliersByConsumable(typeConsumable, dataPieceModel, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetCodesMaterialBySupplier(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, string supplier,  ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_apli_nr_obra = orderNumber.Split(' ')[0],
                p_apli_nr_linha = orderNumber.Split(' ')[1],
                p_apli_ct_entre = orderNumber.Split(' ')[2],
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = plant,
                p_cada_cd_tp_fabrica = plantType,
                p_tipr_cd = productType,
                p_cada_cd_superficie = surface,

            };

            var codes = this.sRQF1Service.GetCodesMaterialBySupplier(typeConsumable, supplier, dataPieceModel, ref errorMessage);
            var genericData = new List<GenericDTO>();

            codes.ForEach(f =>
            {
                genericData.Add(new GenericDTO
                {
                    Id = 0,
                    Code = f.COD_MATERIAL,
                    Description = f.COD_MATERIAL
                });
            });
           
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetBatchesMaterialBySupplier(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, string supplier, string codeMaterial, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_apli_nr_obra = orderNumber.Split(' ')[0],
                p_apli_nr_linha = orderNumber.Split(' ')[1],
                p_apli_ct_entre = orderNumber.Split(' ')[2],
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = plant,
                p_cada_cd_tp_fabrica = plantType,
                p_tipr_cd = productType,
                p_cada_cd_superficie = surface,

            };

            var batches = this.sRQF1Service.GetBatchesMaterialBySupplier(typeConsumable, supplier, codeMaterial, dataPieceModel, ref errorMessage);

            var genericData = new List<GenericDTO>();

            batches.ForEach(f =>
            {
                genericData.Add(new GenericDTO
                {
                    Id = 0,
                    Code = f.LOTE_MATERIAL,
                    Description = f.LOTE_MATERIAL
                });
            });

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public RouteConsumableDTO GetRouteConsumable(string plant, string plantType, string productType, string surface, string orderNumber, string typeConsumable, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_apli_nr_obra = orderNumber.Split(' ')[0],
                p_apli_nr_linha = orderNumber.Split(' ')[1],
                p_apli_ct_entre = orderNumber.Split(' ')[2],
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = plant,
                p_cada_cd_tp_fabrica = plantType,
                p_tipr_cd = productType,
                p_cada_cd_superficie = surface,

            };

            var data = mapper.Map<RouteConsumableDTO>(this.sRQF1Service.GetRouteConsumable(typeConsumable, dataPieceModel, ref errorMessage));            
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return data;
        }
    }
}

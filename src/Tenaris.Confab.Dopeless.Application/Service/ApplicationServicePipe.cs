using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Repositorys;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services;

namespace Tenaris.Confab.Dopeless.Application.Service
{
    public class ApplicationServicePipe : IApplicationServicePipe
    {

        private readonly ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService;
        private readonly ITrackingService trackingService;
        private readonly ISRQF1Service sRQF1Service;
        private readonly IMapper mapper;
        public ApplicationServicePipe(ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService, ISRQF1Service sRQF1Service, ITrackingService trackingService, IMapper mapper)
        {
            this.sRQF1_BeneficiamentosService = sRQF1_BeneficiamentosService;
            this.sRQF1Service = sRQF1Service;
            this.trackingService = trackingService;
            this.mapper = mapper;
        }

        public PieceConfabDTO GetPieceConfab(string pieceThird, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var piece = mapper.Map<PieceConfabDTO>(this.sRQF1_BeneficiamentosService.GetPieceConfab(pieceThird, ref errorMessage));

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return piece;
        }

        public PieceConfabDTO GetPieceURC(string pieceThird, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var piece = mapper.Map<PieceConfabDTO>(this.sRQF1Service.GetPieceURC(pieceThird, ref errorMessage));

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return piece;
        }


        public ResponsePipesDTO GetPipes(string ordernumber)
        {
            ResponsePipesDTO responsePipes = new ResponsePipesDTO();

            Error errorMessage = null;
            var result = mapper.Map<List<PipesDTO>>(this.sRQF1Service.GetPipes(ordernumber, ref errorMessage));

            responsePipes.Pipes = result;
            responsePipes.Error = errorMessage == null ? null : mapper.Map<ErrorDTO>(errorMessage);

            return responsePipes;
        }

        public bool GetAcessories(string userCode, RequestAccessoriesDTO request, ref List<AccessoriesDTO> accessories, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;
            BuscaAcessorioXFabricaSRQModel buscaAcessorioXFabricaSRQModel = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_tubo_dt_aa = Convert.ToInt32(request.PieceNumber.Split(' ')[0]),
                p_tubo_cd_fa = request.PieceNumber.Split(' ')[1],
                p_tubo_nr_se = Convert.ToInt32(request.PieceNumber.Split(' ')[2]),               
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = request.Plant,
                p_cada_cd_tp_fabrica = request.PlantType,
                p_tipr_cd = request.ProductType,
                p_cada_cd_superficie = P_CADA_CD_SUPERFICIE_ENUM.N,
                p_potr_cd = request.Station,                
                p_usuario = userCode
            };

            var resulAcessories = sRQF1_BeneficiamentosService.GetAccessories(
                dataPieceModel,
                ref buscaAcessorioXFabricaSRQModel,
                ref errorMessage
                );

            if (buscaAcessorioXFabricaSRQModel != null && buscaAcessorioXFabricaSRQModel.CursorResult != null
                && buscaAcessorioXFabricaSRQModel.p_listar_acessorios_disp != null && buscaAcessorioXFabricaSRQModel.p_listar_acessorios_disp.CursorResult != null && buscaAcessorioXFabricaSRQModel.p_listar_acessorios_disp.CursorResult.Count > 0)
            {
                var typeAccessorie = buscaAcessorioXFabricaSRQModel.CursorResult[0].CADA_CD_TP_ACESSORIO;
                var typeSubAccessorie = buscaAcessorioXFabricaSRQModel.CursorResult[0].CADA_CD_SUB_TP_ACESS;
                accessories = mapper.Map<List<AccessoriesDTO>>(buscaAcessorioXFabricaSRQModel.p_listar_acessorios_disp.CursorResult);

                accessories.ForEach(accessory =>
                {
                    accessory.Type = typeAccessorie;
                    accessory.SubType = typeSubAccessorie;
                });
            }

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return resulAcessories;
        }

        public ResponsePieceTrackingDTO GetPieceByTag(string tag, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;
            var result = mapper.Map<ResponsePieceTrackingDTO>(trackingService.GetPieceByTag(tag, ref errorMessage));

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return result;

        }

        public ResponseCreateDTO AddPipe(RequestAddPipeDTO requestAddPipeDTO)
        {
            Error errorMessage = null;            

            var dataBene = sRQF1Service.GetDataBene(
               requestAddPipeDTO.OrderNumber, requestAddPipeDTO.Plant, requestAddPipeDTO.PlantType, requestAddPipeDTO.ProductType, requestAddPipeDTO.Surface, requestAddPipeDTO.PipeName, ref errorMessage );
            var errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);
            if (dataBene == null) return new ResponseCreateDTO { status = false, Error = errorMessageDto };

            errorMessage = null;
            var validPieceEntry = trackingService.ValidatePieceEntry(requestAddPipeDTO.PipeName, ref errorMessage);
            if(validPieceEntry == null && errorMessage != null)
            {
                errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);
                return new ResponseCreateDTO { status = false, Error = errorMessageDto };
            }

            var result = false;

            //Update
            if (validPieceEntry != null && validPieceEntry.orderContent == requestAddPipeDTO.OrderNumber)
            {

                result = trackingService.UpdatePipe(
                    validPieceEntry.idTracking,
                    requestAddPipeDTO.Srq,
                    requestAddPipeDTO.Torno,
                    requestAddPipeDTO.Inspection,
                    requestAddPipeDTO.PM,
                    requestAddPipeDTO.Phosphate,
                    requestAddPipeDTO.Balance,
                    requestAddPipeDTO.Plant,
                    requestAddPipeDTO.PlantType,
                    requestAddPipeDTO.ProductType,
                    requestAddPipeDTO.Surface,
                    false,
                    dataBene.p_peso ?? -1,
                    dataBene.p_compr ?? -1,
                    ref errorMessage
                    );

                var idStation= this.trackingService.GetStationByTag(requestAddPipeDTO.FireTag, ref errorMessage);
                errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);
                if (idStation == null) return new ResponseCreateDTO { status = false, Error = errorMessageDto };

                if (!trackingService.SetStationId(validPieceEntry.idTracking, (int)idStation, ref errorMessage)) {
                    errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);
                    return new ResponseCreateDTO { status = false, Error = errorMessageDto };
                }

            }
            else //Insert
            {
                var idTracking = this.trackingService.GetTrackingByTag(requestAddPipeDTO.FireTag, ref errorMessage);
                errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);
                if (idTracking == null) return new ResponseCreateDTO { status = false, Error = errorMessageDto };

                result = trackingService.AddPipe(
                    requestAddPipeDTO.OrderNumber,
                    requestAddPipeDTO.PipeName,
                    requestAddPipeDTO.Srq,
                    requestAddPipeDTO.Torno,
                    requestAddPipeDTO.Inspection,
                    requestAddPipeDTO.PM,
                    requestAddPipeDTO.Phosphate,
                    requestAddPipeDTO.Balance,
                    dataBene.p_compr,
                    dataBene.p_peso,
                    dataBene.p_patio,
                    dataBene.p_lote,
                    dataBene.p_quadra,
                    dataBene.p_diam_tubo,
                    dataBene.p_espe_tubo,
                    dataBene.p_corr_cd,
                    (int)idTracking,
                    requestAddPipeDTO.Plant,
                    requestAddPipeDTO.PlantType,
                    requestAddPipeDTO.ProductType,
                    requestAddPipeDTO.Libera,
                    requestAddPipeDTO.Surface,
                    ref errorMessage
                    );
            }

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return new ResponseCreateDTO
            {
                status = result,
                Error = errorMessageDto
            };

        }

        public ResponsePieceInformationDTO GetPieceInformation(string tag, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var idTracking = trackingService.GetTrackingByTag(tag, ref errorMessage);
            var piece = mapper.Map<ResponsePieceInformationDTO>(trackingService.GetPieceInformation(Convert.ToInt32(idTracking), ref errorMessage));

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return piece;

        }

        public ResponsePositionStationDTO GetPositionStation(RequestStructureFactory request, ref ErrorDTO errorMessageDto)
        {

            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = request.Plant,
                p_tdca_cd_tp_fabrica = request.IdProductType,
                p_cada_cd_tp_fabrica = request.PlantType,
                p_tipr_cd = request.ProductType,
                p_tdca_cd_superficie = request.IdSurface,
                p_cada_cd_superficie = request.Surface,
                p_tubo_dt_aa = Convert.ToInt32(request.PieceNumber.Split(' ')[0]),
                p_tubo_cd_fa = request.PieceNumber.Split(' ')[1],
                p_tubo_nr_se = Convert.ToInt32(request.PieceNumber.Split(' ')[2]),
                p_apli_nr_obra = request.OrderName.Split(' ')[0],
                p_apli_nr_linha = request.OrderName.Split(' ')[1],
                p_apli_ct_entre = request.OrderName.Split(' ')[2],

            };

            var data = mapper.Map<ResponsePositionStationDTO>(this.sRQF1Service.GetPositionStation(dataPieceModel, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return data;
        }

        public List<ResponseTrackingDTO> GetTracking(string pipeNumber, string orderNumber, ref ErrorDTO errorMessageDto)
        {

            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_tubo_dt_aa = Convert.ToInt32(pipeNumber.Split(' ')[0]),
                p_tubo_cd_fa = pipeNumber.Split(' ')[1],
                p_tubo_nr_se = Convert.ToInt32(pipeNumber.Split(' ')[2]),
                p_apli_nr_obra = orderNumber.Split(' ')[0],
                p_apli_nr_linha = orderNumber.Split(' ')[1],
                p_apli_ct_entre = orderNumber.Split(' ')[2],

            };

            var result = mapper.Map<List<ResponseTrackingDTO>>(this.sRQF1Service.GetTracking(dataPieceModel, ref errorMessage));

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return result;
        }
    }

}

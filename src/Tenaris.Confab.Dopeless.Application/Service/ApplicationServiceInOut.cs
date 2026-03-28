using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.Log.Services;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;

namespace Tenaris.Confab.Dopeless.Application.Service
{
    public class ApplicationServiceInOut : IApplicationServiceInOut
    {

        private readonly ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService;
        private readonly ISRQF1Service sRQF1Service;
        private readonly IMapper mapper;
        private readonly ILogService logService;
        public ApplicationServiceInOut(ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService, ISRQF1Service sRQF1Service, IMapper mapper, ILogService logService)
        {
            this.sRQF1_BeneficiamentosService = sRQF1_BeneficiamentosService;
            this.sRQF1Service = sRQF1Service;
            this.mapper = mapper;
            this.logService= logService;
        }

        public List<GenericDTO> GetBusiness(int idUser, string station, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetBusiness(idUser, station, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetPlant(int idUser, string business, string station, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetPlant(idUser, business, station, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetPlantType(string business, string plant, string productType, string surface, ref ErrorDTO errorMessageDto)
        {
            //var genericData = new List<GenericDTO>
            //{
            //    new GenericDTO
            //    {
            //        Code = "C",
            //        Description = "CASING",
            //        Id = 0

            //    }
            //};
            
            //return genericData;

            Error errorMessage = null;

            var typePlant = this.sRQF1Service.GetPlantType(business, plant, productType, surface, ref errorMessage);


            var genericData = new List<GenericDTO>() { new GenericDTO { Code= typePlant, Description = typePlant, Id = 0  } };
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetStation(int idUser, string business, string plant, string plantType, string productType, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetStation(idUser, business, plant, plantType, productType, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetSurface(int idUser, string business, string plant, string productType, string station, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetSurface(idUser, business, plant, productType, station, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetProductType(int idUser, string business, string plant, string station, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetProductType(idUser, business, plant, station, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public bool PieceEntry(string userCode, RequestPieceDTO pieceDto, bool confirmNewInput, ref bool askForConfirmation, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askConfirmTransfAplic, ref bool askConfirmTransfTuboXAplic, ref bool registerMTE, ref bool transferMTE, ref bool registerPulmao, ref ErrorDTO errorMessageDto)
        {
       
            Error errorMessage = null;
            SituacaoLiberacaoModel situacaoLiberacao = null;

            var accessories = new List<ManterTuboXAcessSRQModel>();
            var inspections = new List<RegistrarInspecaoModel>();
            var notes = new List<RegistrarObsModel>();
            var consumables = new List<RegistrarConsumivelModel>();
            GerarMTEModel registerMTEData = null;
            RegistrarTuboPulmaoModel registrarTuboPulmaoModel = null;


            if (pieceDto.Accessories != null)
                accessories = mapper.Map<List<ManterTuboXAcessSRQModel>>(pieceDto.Accessories);

            if (pieceDto.Inspections != null)
                inspections = mapper.Map<List<RegistrarInspecaoModel>>(pieceDto.Inspections);

            if (pieceDto.Notes != null)
                notes = mapper.Map<List<RegistrarObsModel>>(pieceDto.Notes);

            if (pieceDto.Consumables != null)
                consumables = mapper.Map<List<RegistrarConsumivelModel>>(pieceDto.Consumables);

            if (pieceDto.RegisterMTEData != null)
            {
                registerMTEData = mapper.Map<GerarMTEModel>(pieceDto.RegisterMTEData);
            }

            if (pieceDto.RegisterPulmaoData != null)
            {
                registrarTuboPulmaoModel = mapper.Map<RegistrarTuboPulmaoModel>(pieceDto.RegisterPulmaoData);
            }


            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_tubo_dt_aa = Convert.ToInt32(pieceDto.PieceNumber.Split(' ')[0]),
                p_tubo_cd_fa = pieceDto.PieceNumber.Split(' ')[1],
                p_tubo_nr_se = Convert.ToInt32(pieceDto.PieceNumber.Split(' ')[2]),
                p_apli_nr_obra = pieceDto.OrderName.Split(' ')[0],
                p_apli_nr_linha= pieceDto.OrderName.Split(' ')[1],
                p_apli_ct_entre= pieceDto.OrderName.Split(' ')[2],
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = pieceDto.Plant,
                p_cada_cd_tp_fabrica = pieceDto.PlantType,
                p_tipr_cd = pieceDto.ProductType,
                p_cada_cd_superficie = pieceDto.Surface,
                p_potr_cd = pieceDto.Station,
                p_olar_patio = pieceDto.Courtyard,
                p_olar_quadra = pieceDto.Court == null ? null : Convert.ToInt32(pieceDto.Court),
                p_olar_lote = pieceDto.Part == null ? null : Convert.ToInt32(pieceDto.Part),
                p_usuario = userCode
            };

            var resulConfirm = sRQF1_BeneficiamentosService.ConfirmPieceEntry(
                dataPieceModel,
                accessories,
                inspections,
                notes,
                consumables,
                registerMTEData,
                registrarTuboPulmaoModel,
                confirmNewInput,
                ref situacaoLiberacao,
                ref askForConfirmation,
                ref askForConfirmationReturn,
                ref askForConfirmationMTE,
                ref askConfirmTransfAplic,
                ref askConfirmTransfTuboXAplic,
                ref errorMessage
                );

            registerMTE = situacaoLiberacao?.p_situacao == P_STATUS_UDT_ENUM.SAMTE || 
                (situacaoLiberacao?.p_situacao == P_STATUS_UDT_ENUM.RJ && situacaoLiberacao?.p_transfere == "S" && pieceDto.Station == POTR_CD_ENUM.SAIFB) ? true : false;
            transferMTE = situacaoLiberacao?.p_transfere == "S" ? true : false;
            registerPulmao = situacaoLiberacao?.p_situacao == P_STATUS_UDT_ENUM.SIPUL || situacaoLiberacao?.p_situacao == P_STATUS_UDT_ENUM.CURA ? true : false;
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return resulConfirm;
        }

        public bool PieceReaded(string userCode, RequestPieceDTO pieceDto, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askForConfirmationPulmaoD, ref bool askForConfirmationPulmaoG, ref List<AccessoriesDTO> accessories, ref List<InspectionDTO> inspections, ref List<NotesDTO> notes, ref List<GenericDTO> consumables, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;
            BuscaAcessorioXFabricaSRQModel buscaAcessorioXFabricaSRQModel = null;
            List<CarregarGridInspecaoCursorModel> carregarGridInspecoesCursorModel = null;
            List<RetornaObsUDTDestinoSRQCursorModel> retornaObsUDTDestinoSRQCursorModel = null;
            List<BuscarRotaConsumiveisSRQCursorModel> buscarRotaConsumiveisSRQCursorModel = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_tubo_dt_aa = Convert.ToInt32(pieceDto.PieceNumber.Split(' ')[0]),
                p_tubo_cd_fa = pieceDto.PieceNumber.Split(' ')[1],
                p_tubo_nr_se = Convert.ToInt32(pieceDto.PieceNumber.Split(' ')[2]),
                p_apli_nr_obra = pieceDto.OrderName.Split(' ')[0],
                p_apli_nr_linha = pieceDto.OrderName.Split(' ')[1],
                p_apli_ct_entre = pieceDto.OrderName.Split(' ')[2],
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = pieceDto.Plant,
                p_cada_cd_tp_fabrica = pieceDto.PlantType,
                p_tipr_cd = pieceDto.ProductType,
                p_cada_cd_superficie = pieceDto.Surface,
                p_potr_cd = pieceDto.Station,
                p_usuario = userCode
            };

            var resulConfirm = sRQF1_BeneficiamentosService.ConfirmPieceReaded(
                dataPieceModel,
                ref askForConfirmationReturn,
                ref askForConfirmationMTE,
                ref askForConfirmationPulmaoD,
                ref askForConfirmationPulmaoG,
                ref buscaAcessorioXFabricaSRQModel,
                ref carregarGridInspecoesCursorModel,
                ref retornaObsUDTDestinoSRQCursorModel,
                ref buscarRotaConsumiveisSRQCursorModel,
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

            if (carregarGridInspecoesCursorModel != null && carregarGridInspecoesCursorModel.Count > 0)
                inspections = mapper.Map<List<InspectionDTO>>(carregarGridInspecoesCursorModel);

            if (retornaObsUDTDestinoSRQCursorModel != null && retornaObsUDTDestinoSRQCursorModel.Count > 0)
                notes = mapper.Map<List<NotesDTO>>(retornaObsUDTDestinoSRQCursorModel);

            if (buscarRotaConsumiveisSRQCursorModel != null && buscarRotaConsumiveisSRQCursorModel.Count > 0)
                consumables = mapper.Map<List<GenericDTO>>(buscarRotaConsumiveisSRQCursorModel);

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return resulConfirm;
        }

    }
}

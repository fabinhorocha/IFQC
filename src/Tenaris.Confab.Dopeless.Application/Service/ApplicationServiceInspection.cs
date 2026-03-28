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

namespace Tenaris.Confab.Dopeless.Application.Service
{
    public class ApplicationServiceInspection : IApplicationServiceInspection
    {

        private readonly ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService;
        private readonly ISRQF1Service sRQF1Service;
        private readonly IMapper mapper;
        public ApplicationServiceInspection(ISRQF1_BeneficiamentosService sRQF1_BeneficiamentosService, ISRQF1Service sRQF1Service, IMapper mapper)
        {
            this.sRQF1_BeneficiamentosService = sRQF1_BeneficiamentosService;
            this.sRQF1Service = sRQF1Service;
            this.mapper = mapper;
        }        

        public ToolDTO GetTool(string code, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var tool = mapper.Map<ToolDTO>(this.sRQF1Service.GetTool(code, ref errorMessage));

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return tool;
        }

        public ToolDTO GetTool(RequestDefectsDTO request, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = request.Plant,
                p_cada_cd_tp_fabrica = request.PlantType,
                p_tipr_cd = request.ProductType,
                p_cada_cd_superficie = P_CADA_CD_SUPERFICIE_ENUM.N,
                p_potr_cd = request.Station,
                
            };

            var tool = mapper.Map<ToolDTO>(this.sRQF1_BeneficiamentosService.GetDefects(dataPieceModel, ref errorMessage));

            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return tool;
        }

        public List<DefectsDTO> GetDefects(RequestDefectsDTO request, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = request.Plant,
                p_cada_cd_tp_fabrica = request.PlantType,
                p_tipr_cd = request.ProductType,
                p_cada_cd_superficie = request.Surface,
                p_potr_cd = request.Station,

            };

            var defects = mapper.Map<List<DefectsDTO>>(this.sRQF1_BeneficiamentosService.GetDefects(dataPieceModel, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return defects;
        }

        public List<DefectsDoneDTO> GetDefectsDone(RequestDefectsDoneDTO request, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var dataPieceModel = new DadosPadraoTuboModel
            {
                p_empr_cd = P_EMPR_CD_ENUM.COIN,
                p_fabr_cd = request.Plant,
                p_cada_cd_tp_fabrica = request.PlantType,
                p_tipr_cd = request.ProductType,
                p_cada_cd_superficie = request.Surface,
                p_potr_cd = request.Station,
                p_tubo_dt_aa = Convert.ToInt32(request.PieceNumber.Split(' ')[0]),
                p_tubo_cd_fa = request.PieceNumber.Split(' ')[1],
                p_tubo_nr_se = Convert.ToInt32(request.PieceNumber.Split(' ')[2]),

            };

            var defects = mapper.Map<List<DefectsDoneDTO>>(this.sRQF1_BeneficiamentosService.GetDefectsDone(dataPieceModel, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return defects;
        }

        

        public List<GenericDTO> GetReasons(ref ErrorDTO errorMessageDto)
        {
            return GetGenericData(55, ref  errorMessageDto);
        }

        public List<GenericDTO> GetTypesSolder(ref ErrorDTO errorMessageDto)
        {
            return GetGenericData(41, ref errorMessageDto);
        }

        private List<GenericDTO> GetGenericData(int id, ref ErrorDTO errorMessageDto)
        {

            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetCadastro(id, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetTypesMTE(ref ErrorDTO errorMessageDto)
        {
            return GetGenericData(73, ref errorMessageDto);
        }

        public List<GenericDTO> GetPendenciesMTE(ref ErrorDTO errorMessageDto)
        {
            return GetGenericData(77, ref errorMessageDto);
        }

        public List<GenericDTO> GetWorkflowsMTE(int idUser, string typeMTE, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetWorkflowMTE(idUser, typeMTE, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetPulmao(string idPlant,  ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetPulmao(idPlant, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetCourtyard(ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetPatio(ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetCourt(string courtyard, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetQuadra(courtyard, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        public List<GenericDTO> GetPart(string courtyard, int court, ref ErrorDTO errorMessageDto)
        {
            Error errorMessage = null;

            var genericData = mapper.Map<List<GenericDTO>>(this.sRQF1Service.GetLote(courtyard, court, ref errorMessage));
            errorMessageDto = mapper.Map<ErrorDTO>(errorMessage);

            return genericData;
        }

        
    }

}

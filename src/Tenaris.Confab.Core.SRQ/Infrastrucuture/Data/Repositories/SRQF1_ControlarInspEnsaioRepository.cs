using AutoMapper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.ExternalTraceability;
using Tenaris.Confab.Core.SRQ.Domain.Models.InspecaoEnsaio;
using Tenaris.Confab.Core.SRQ.Domain.Models.TubosPulmao;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys
{
    public class SRQF1_ControlarInspEnsaioRepository : ISRQF1_ControlarInspEnsaioRepository
    {
        private readonly IBaseRepository baseRepository;
        private readonly ILogService logger;
        private readonly IMapper mapper;

        public SRQF1_ControlarInspEnsaioRepository(IConfiguration configuration, IBaseRepository baseRepository, ILogService logger, IMapper mapper)
        {
            this.baseRepository = baseRepository;
            this.logger = logger;
            this.mapper = mapper;
        }


        public bool PR_REMOVER_SELECAO_INSPECAO(RemoverSelecaoInspecaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_CONTROLAR_INSP_ENSAIO_SRQ.PR_REMOVER_SELECAO_INSPECAO", model);
        }

        public bool PR_CONTROLAR_FREQ_ENSAIO_SRQ(ControlarFreqEnsaioModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_CONTROLAR_INSP_ENSAIO_SRQ.PR_CONTROLAR_FREQ_ENSAIO_SRQ", model);
        }

        public bool PR_REMOVER_CONTROLE_FREQUENCIA(RemoverControleFreqModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_CONTROLAR_INSP_ENSAIO_SRQ.PR_REMOVER_CONTROLE_FREQUENCIA", model);
        }

        public bool FN_DEFINE_TUBO_PASSAGEM(int pTuboDTAA, string pTuboCDFA, int pTuboNRSE, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[3, 4]
           {

                {
                    (object) "P_TUBO_DT_AA",
                    (object) "NUMBER",
                    (object) 2,
                    (object) pTuboDTAA
                },
                 {
                    (object) "P_TUBO_CD_FA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) pTuboCDFA
                },
                {
                    (object) "P_TUBO_NR_SE",
                    (object) "NUMBER",
                    (object) 6,
                    (object) pTuboNRSE
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.PKG_CONTROLAR_INSP_ENSAIO_SRQ.FN_DEFINE_TUBO_PASSAGEM", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_VERIFICAR_POSTO_EXTRA(VerificarPostoExtraModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_CONTROLAR_INSP_ENSAIO_SRQ.PR_VERIFICAR_POSTO_EXTRA", model);
        }
    }
}

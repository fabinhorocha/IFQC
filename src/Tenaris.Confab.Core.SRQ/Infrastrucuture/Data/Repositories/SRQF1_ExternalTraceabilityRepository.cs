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
using Tenaris.Confab.Core.SRQ.Domain.Models.Servicos;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys
{
    public class SRQF1_ExternalTraceabilityRepository : ISRQF1_ExternalTraceabilityRepository
    {
        private readonly IBaseRepository baseRepository;
        private readonly ILogService logger;
        private readonly IMapper mapper;

        public SRQF1_ExternalTraceabilityRepository(IConfiguration configuration, IBaseRepository baseRepository, ILogService logger, IMapper mapper)
        {
            this.baseRepository = baseRepository;
            this.logger = logger;
            this.mapper = mapper;
        }

        public bool PR_VERIFICA_DADOS_CHECAGEM(VerificarDadosChecagemModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_EXTERNAL_TRACEABILITY_SRQ.PR_VERIFICA_DADOS_CHECAGEM", model);
        }

        public bool PR_VERIFICA_CHECK_ETIQUETA(VerificaCheckEtiquetaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_EXTERNAL_TRACEABILITY_SRQ.PR_VERIFICA_CHECK_ETIQUETA", model);
        }

        public bool FN_RETORNA_PIE_EX(RetornaPIEExModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[2, 4]
            {
                {
                    (object) "P_PIE_CD",
                    (object) "VARCHAR2",
                    (object) 20,
                    (object) model.p_pie_cd
                },
                {
                    (object) "P_PIE_CD_REV",
                    (object) "NUMBER",
                    (object) 3,
                    (object) model.p_pie_cd_rev
                }

            };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_RETORNA_PIE_EX", arr_str_in, dbConn, ref p_ret);

            return p_ret;

        }

        public bool FN_DEFINE_ARREDONDAMENTO(int pCasas, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[1, 4]
            {
               
                {
                    (object) "P_CASAS",
                    (object) "NUMBER",
                    (object) 3,
                    (object) pCasas
                }

            };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_DEFINE_ARREDONDAMENTO", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_GERAR_PIPE_TRACER_SRQ(RegistrarPipeTracerModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_EXTERNAL_TRACEABILITY_SRQ.PR_GERAR_PIPE_TRACER_SRQ", model);
        }

        public bool PR_EXCLUIR_H_INSTR_LOG_SRQ(ExcluirHInstrLogModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_EXTERNAL_TRACEABILITY_SRQ.PR_EXCLUIR_H_INSTR_LOG_SRQ", model);
        }

        public bool FN_VERIFICAR_EBS(VerificarEBSModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[5, 4]
           {

                {
                    (object) "P_PIE_CD",
                    (object) "VARCHAR2",
                    (object) 20,
                    (object) model.p_pie_cd
                },
                 {
                    (object) "P_PIE_CD_REV",
                    (object) "NUMBER",
                    (object) 3,
                    (object) model.p_pie_cd_rev
                },
                {
                    (object) "P_APLI_NR_OBRA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_apli_nr_obra
                },
                {
                    (object) "P_APLI_NR_LINHA",
                    (object) "VARCHAR2",
                    (object) 2,
                    (object) model.p_apli_nr_linha
                },
                {
                    (object) "P_APLI_CT_ENTRE",
                    (object) "VARCHAR2",
                    (object) 3,
                    (object) model.p_apli_ct_entre
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.PKG_EXTERNAL_TRACEABILITY_SRQ.FN_VERIFICAR_EBS", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool FN_VERIFICAR_BISEL(VerificarBiselModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[5, 4]
           {

                {
                    (object) "P_PIE_CD",
                    (object) "VARCHAR2",
                    (object) 20,
                    (object) model.p_pie_cd
                },
                 {
                    (object) "P_PIE_CD_REV",
                    (object) "NUMBER",
                    (object) 3,
                    (object) model.p_pie_cd_rev
                },
                {
                    (object) "P_APLI_NR_OBRA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_apli_nr_obra
                },
                {
                    (object) "P_APLI_NR_LINHA",
                    (object) "VARCHAR2",
                    (object) 2,
                    (object) model.p_apli_nr_linha
                },
                {
                    (object) "P_APLI_CT_ENTRE",
                    (object) "VARCHAR2",
                    (object) 3,
                    (object) model.p_apli_ct_entre
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.PKG_EXTERNAL_TRACEABILITY_SRQ.FN_VERIFICAR_BISEL", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }
    }
}

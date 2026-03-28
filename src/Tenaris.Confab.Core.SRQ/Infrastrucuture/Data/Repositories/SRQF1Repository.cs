using AutoMapper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys
{
    public class SRQF1Repository : ISRQF1Repository
    {
        private readonly IBaseRepository baseRepository;
        private readonly ILogService logger;
        private readonly IMapper mapper;

        public SRQF1Repository(IConfiguration configuration, IBaseRepository baseRepository, ILogService logger, IMapper mapper)
        {
            this.baseRepository = baseRepository;
            this.logger = logger;
            this.mapper = mapper;
        }

        public bool PR_BUSCAR_UDT_SRQ(BuscarUdtSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_UDT_SRQ", model, true);
        }

        public bool PR_BUSCA_ACESSORIOXFABRICA_SRQ(BuscaAcessorioXFabricaSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCA_ACESSORIOXFABRICA_SRQ", model, withCursor: true);
        }

        public bool PR_MANTER_INSPXINST_BENEF(ManterInspXInstBenefModel model, OracleConnection dbConn, bool withCursor)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_MANTER_INSPXINST_BENEF", model, withCursor);
        }

        public bool PR_LIB_POTR_CARREGAR_CONSU_SRQ(LibPotrCarregarConsuModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_LIB_POTR_CARREGAR_CONSU_SRQ", model);
        }

        public bool PR_BUSCAR_FX_CLASSIF_SRQ(BuscarFXClassifModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_FX_CLASSIF_SRQ", model);
        }

        public bool PR_CONSULTAR_QUALI_VENCIDA_SRQ(ConsultarQualiVencidaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pr_consultar_quali_vencida_srq", model);
        }

        public bool PR_MANTER_SITUACAOXTUBO_SRQ(ManterSituacaoxTuboSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_MANTER_SITUACAOXTUBO_SRQ", model);
        }

        public bool PR_EXCLUIR_SITUACAOXTUBO_SRQ(ExcluirSituacaoxTuboSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_EXCLUIR_SITUACAOXTUBO_SRQ", model);
        }

        public bool PR_GERAR_DADOS_ETIQUETA_SRQ(GerarDadosEtiquetaSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_GERAR_DADOS_ETIQUETA_SRQ", model);
        }
        public bool PR_RECUPERAR_DAD_ETI_APLIC_SRQ(RecuperarDadEtiAplicSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_RECUPERAR_DAD_ETI_APLIC_SRQ", model, false);
        }

        public bool PR_GERAR_DADOS_ETIQ_SRQ(GerarDadosEtiqSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_GERAR_DADOS_ETIQ_SRQ", model, false);
        }

        public bool PR_CARREGAR_GRID_INSPECAO(CarregarGridInspecaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_CARREGAR_GRID_INSPECAO", model, true);
        }

        public bool PR_RECUPERAR_DADOS_INSTRUMENTO(RecuperarDadosInstrumentoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_RECUPERAR_DADOS_INSTRUMENTO", model, true);
        }

        public bool PR_VALIDAR_URC_SRQ(RecuperarTuboConfabModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_VALIDAR_URC_SRQ", model);
        }

        public bool PR_BUSCAR_COMPR_TUBO_SRQ(BuscarComprTuboModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_COMPR_TUBO_SRQ ", model);
        }

        public bool FN_BENEF_HABILITAR_CONSUM_SRQ(BenefHabilitarConsumModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[12, 4]
           {

                {
                    (object) "AIS_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                 {
                    (object) "AIS_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                 {
                    (object) "AIN_TDCA_CD_TP_FABRICA",
                    (object) "NUMBER",
                    (object) 3,
                    (object) model.p_tdca_cd_tp_fabrica
                },
                 {
                    (object) "AIS_CADA_CD_TP_FABRICA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_tp_fabrica
                },
                 {
                    (object) "AIS_TIPR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tipr_cd
                },
                 {
                    (object) "AIN_TDCA_CD_SUPERFICIE",
                    (object) "NUMBER",
                    (object) 3,
                    (object) model.p_tdca_cd_superficie
                },
                 {
                    (object) "P_CADA_CD_SUPERFICIE",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_superficie
                },
                 {
                    (object) "AIS_LOPR_CD",
                    (object) "VARCHAR2",
                    (object) 15,
                    (object) model.p_lopr_cd
                },
                 {
                    (object) "AIS_APLI_NR_OBRA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_apli_nr_obra
                },
                 {
                    (object) "AIS_APLI_NR_LINHA",
                    (object) "VARCHAR2",
                    (object) 2,
                    (object) model.p_apli_nr_linha
                },
                 {
                    (object) "AIS_APLI_CT_ENTRE",
                    (object) "VARCHAR2",
                    (object) 3,
                    (object) model.p_apli_ct_entre
                },
                 {
                    (object) "AIS_POTR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_potr_cd
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.FN_BENEF_HABILITAR_CONSUM_SRQ", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_VERIFICAR_PIE_PUBLICADO_SRQ(VerificarPiePublicadoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_VERIFICAR_PIE_PUBLICADO_SRQ ", model);
        }

        public bool PR_VERIFICAR_SEGUE_SEQ_ROTA(VerificarSegueSeqRotaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_VERIFICAR_SEGUE_SEQ_ROTA ", model);
        }

        public bool PR_ATUALIZAR_QUAL_PESSOAL(AtualizarQualPessoalModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_ATUALIZAR_QUAL_PESSOAL ", model);
        }

        public bool PR_RECUPERAR_VLR_INSP_PROG_SRQ(RecuperarVlrInspProgModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_RECUPERAR_VLR_INSP_PROG_SRQ ", model);
        }

        public bool PR_RECUPERAR_DADOS_BENE_SRQ(RecuperarDadosBeneSRQModel model, OracleConnection dbConn)
        {

            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_RECUPERAR_DADOS_BENE_SRQ", model);

        }

        public bool PR_CONSULTAR_POSTO_LIBERADO(ConsultarPostoLiberadoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_CONSULTAR_POSTO_LIBERADO", model);
        }

        public bool PR_VERIFICAR_TUBO_EXISTE_SRQ(VerificarTuboExisteModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_VERIFICAR_TUBO_EXISTE_SRQ", model);
        }

        public bool PR_INSERIR_CONTORNO_BLOQ_PASS(InserirContornoBloqModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_INSERIR_CONTORNO_BLOQ_PASS", model);
        }

        public bool PR_BUSCAR_APLICACAO_NOVA(BuscarAplicacaoNovaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_APLICACAO_NOVA", model, true);
        }

        public bool PR_RECUPERAR_APLIC_TUBO_SRQ(RecuperarAplicTuboSrqModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_RECUPERAR_APLIC_TUBO_SRQ", model);
        }

        public bool PR_BUSCAR_TOTAIS_BENE_SRQ(BuscarTotaisBeneSrqModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_TOTAIS_BENE_SRQ", model, true);
        }

        public bool PR_BUSCAR_TUBO_CONSULTA_SRQ(BuscarTuboConsultaSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_TUBO_CONSULTA_SRQ", model, true);
        }

        public bool PR_LISTA_UDT_DISPONIVEIS_BENEF(BuscarTuboConsultaSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_LISTA_UDT_DISPONIVEIS_BENEF", model, true);
        }

        public bool PR_BUSCAR_WORKFLOW_MTE(BuscarWorkflowMTESRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_WORKFLOW_MTE", model, true);
        }

        public List<CadastroSRQModel> TB_BUSCAR_CADASTRO(int tdca_cd, OracleConnection dbConn)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = $"select tdca_cd, cada_cd, cada_descr from cadastro where tdca_cd = {tdca_cd}";
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                var cadastro  = new List<CadastroSRQModel>();
                while (reader.Read())
                {
                    var model = new CadastroSRQModel();
                    foreach (var p in model.GetType().GetProperties())
                    {
                        p.SetValue(model, reader[p.Name] is DBNull ? null : reader[p.Name], null);
                    }

                    cadastro.Add(model);
                }


                reader.Close();


                return cadastro;

            }

        }

        public bool PR_VERIFICAR_TRANSF_APLIC(VerificarTransfAplicSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_VERIFICAR_TRANSF_APLIC", model);
        }

        public bool PR_VERIFICAR_TRANSF_TUBOXAPLIC(VerificarTransfTuboXAplicSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_VERIFICAR_TRANSF_TUBOXAPLIC", model);
        }

        public bool PR_BUSCAR_PULMAO_F1(BuscarPulmaoF1SRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_PULMAO_F1", model, true);
        }

        public bool PR_BUSCAR_INFO_PATIO(BuscarPatioSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_INFO_PATIO", model, true);
        }

        public bool PR_BUSCAR_INFO_QUADRA(BuscarQuadraSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_INFO_QUADRA", model, true);
        }

        public bool PR_BUSCAR_INFO_LOTE(BuscarLoteSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_INFO_LOTE", model, true);
        }

        public bool PR_BUSCAR_ACESSO_ESTR_FAB(BuscarAcessoStrFabSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_ACESSO_ESTR_FAB", model, true);
        }

        public bool FN_BENEF_HABILITAR_CONSUM_SRQ(HabilitarConsumSRQModel habilitarConsumSRQModel, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[12, 4]
           {

                {
                    (object) "ais_empr_cd",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) habilitarConsumSRQModel.AIS_EMPR_CD
                },
                 {
                    (object) "ais_fabr_cd",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) habilitarConsumSRQModel.AIS_FABR_CD
                },
                {
                    (object) "ain_tdca_cd_tp_fabrica",
                    (object) "NUMBER",
                    (object) 3,
                    (object) habilitarConsumSRQModel.AIN_TDCA_CD_TP_FABRICA
                },
                {
                    (object) "ais_cada_cd_tp_fabrica",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) habilitarConsumSRQModel.AIS_CADA_CD_TP_FABRICA
                },
                {
                    (object) "ais_tipr_cd",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) habilitarConsumSRQModel.AIS_TIPR_CD
                },
                {
                    (object) "ain_tdca_cd_superficie",
                    (object) "NUMBER",
                    (object) 3,
                    (object) habilitarConsumSRQModel.AIN_TDCA_CD_SUPERFICIE
                },
                {
                    (object) "ais_cada_cd_superficie",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) habilitarConsumSRQModel.AIS_CADA_CD_SUPERFICIE
                },
                {
                    (object) "ais_lopr_cd",
                    (object) "VARCHAR2",
                    (object) 15,
                    (object) habilitarConsumSRQModel.AIS_LOPR_CD
                },
                {
                    (object) "ais_apli_nr_obra",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) habilitarConsumSRQModel.AIS_APLI_NR_OBRA
                },
                {
                    (object) "ais_apli_nr_linha",
                    (object) "VARCHAR2",
                    (object) 2,
                    (object) habilitarConsumSRQModel.AIS_APLI_NR_LINHA
                },
                {
                    (object) "ais_apli_ct_entre",
                    (object) "VARCHAR2",
                    (object) 3,
                    (object) habilitarConsumSRQModel.AIS_APLI_CT_ENTRE
                },
                {
                    (object) "ais_potr_cd",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) habilitarConsumSRQModel.AIS_POTR_CD
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.FN_BENEF_HABILITAR_CONSUM_SRQ", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public string FN_RECUPERAR_CADA_CD_TP_FAB(BuscarAcessoStrFabSRQModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[4, 4]
           {

                {
                    (object) "p_empresa",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                 {
                    (object) "p_fabrica",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                {
                    (object) "p_tipo_produto",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tipr_cd
                },
                {
                    (object) "p_superficie",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_superficie
                }                                   
           };

            string p_ret = "";

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.FN_RECUPERAR_CADA_CD_TP_FAB", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }
        public bool PR_BUSCAR_FORNECXTP_CONS_SRQ(BuscarFornecTpConsSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_FORNECXTP_CONS_SRQ", model, true);
        }

        public bool PR_BUSCAR_CONSU_PARAM_SRQ(BuscarConsuParamSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_CONSU_PARAM_SRQ", model, true);
        }

        public RotaConsumivelSRQModel TB_BUSCAR_ROTAXCONSUMIVEIS_SRQ(BuscarConsuParamSRQModel model, OracleConnection dbConn)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {

                var sql = $"SELECT DISTINCT RC.ROCO_QTDE, RC.TUME_CD "+
                            $"FROM SRQF1.ROTAXCONSUMIVEIS_SRQ RC, SRQF1.ROTA_SRQ R, SRQF1.CADASTRO CC "+
                             $"WHERE R.APLI_CT_ENTRE = '{model.p_apli_ct_entre}' "+
                                $"AND R.APLI_NR_LINHA = '{model.p_apli_nr_linha}' "+
                                $"AND R.APLI_NR_OBRA = '{model.p_apli_nr_obra}' "+
                                $"AND R.EMPR_CD = '{model.p_empr_cd}' "+
                                $"AND R.FABR_CD = '{model.p_fabr_cd}' "+
                                $"AND R.CADA_CD_TP_FABRICA = '{model.p_cd_tp_fabrica}' "+
                                $"AND R.CADA_CD_SUPERFICIE = '{model.p_cd_superficie}' "+
                                $"AND R.TDCA_CD_TP_FABRICA = 97 "+
                                $"AND R.TDCA_CD_SUPERFICIE = 96 "+
                                $"AND R.TIPR_CD = '{model.p_tipr_cd}' "+
                                $"AND RC.ROTA_ID = R.ROTA_ID " +
                                $"AND RC.ROTA_SEQ = R.ROTA_SEQ "+
                                $"AND RC.CADA_CD_TP_CONSUMIVEL = CC.CADA_CD "+
                                $"AND RC.TDCA_CD_TP_CONSUMIVEL = CC.TDCA_CD "+
                                $"AND CC.TDCA_CD = 126 "+
                                $"AND CC.CADA_CD = '{model.p_cada_cd_tp_consumivel}' "+
                                $"AND RC.DATA_EXCLUSAO IS NULL "+
                                $"AND ROWNUM = 1";

                cmd.CommandText = sql;
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                var rotaConsumivelSRQModel = new List<RotaConsumivelSRQModel>();
                while (reader.Read())
                {
                    var rc = new RotaConsumivelSRQModel();
                    foreach (var p in rc.GetType().GetProperties())
                    {
                        p.SetValue(rc, reader[p.Name] is DBNull ? null : reader[p.Name], null);
                    }

                    rotaConsumivelSRQModel.Add(rc);
                }


                reader.Close();


                return rotaConsumivelSRQModel.Count > 0 ? rotaConsumivelSRQModel.First() : null;

            }

        }

        public bool PR_BUSCAR_ROTAXCONSUMIVEIS_SRQ(BuscarRotaConsumiveisSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_ROTAXCONSUMIVEIS_SRQ", model, true);
        }

        public bool PR_BUSCAR_REL_HIST_UDT_SRQ(BaseModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_BUSCAR_REL_HIST_UDT_SRQ", model, true);
        }

        public PosicaoPostoModel TB_BUSCAR_POSICAO_POSTO_SRQ(DadosPadraoTuboModel model, OracleConnection dbConn)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = @$"SELECT POTR_CD ULTIMO_LIBERADO,
                                       (SELECT POTR_CD
                                          FROM SRQF1.ROTA_SRQ R1, SRQF1.ROTAXPOSTO_SRQ RP1
                                         WHERE APLI_NR_OBRA = '{model.p_apli_nr_obra}'
                                           AND APLI_NR_LINHA = '{model.p_apli_nr_linha}'
                                           AND APLI_CT_ENTRE = '{model.p_apli_ct_entre}'
                                           AND EMPR_CD = '{model.p_empr_cd}'
                                           AND FABR_CD = '{model.p_fabr_cd}'
                                           AND TIPR_CD = '{model.p_tipr_cd}'
                                           AND TDCA_CD_SUPERFICIE = {model.p_tdca_cd_superficie}
                                           AND CADA_CD_SUPERFICIE = '{model.p_cada_cd_superficie}'
                                           AND TDCA_CD_TP_FABRICA = {model.p_tdca_cd_tp_fabrica}
                                           AND CADA_CD_TP_FABRICA = '{model.p_cada_cd_tp_fabrica}'
                                           AND R1.ROTA_ID = RP1.ROTA_ID
                                           AND R1.ROTA_SEQ = RP1.ROTA_SEQ
                                           AND ROPO_SEQ = (SELECT ROPO_SEQ
                                                             FROM SRQF1.ROTA_SRQ R, SRQF1.ROTAXPOSTO_SRQ RP
                                                            WHERE APLI_NR_OBRA = '{model.p_apli_nr_obra}'
                                                              AND APLI_NR_LINHA = '{model.p_apli_nr_linha}'
                                                              AND APLI_CT_ENTRE = '{model.p_apli_ct_entre}'
                                                              AND EMPR_CD = '{model.p_empr_cd}'
                                                              AND FABR_CD = '{model.p_fabr_cd}'
                                                              AND TIPR_CD = '{model.p_tipr_cd}'
                                                              AND TDCA_CD_SUPERFICIE = {model.p_tdca_cd_superficie}
                                                              AND CADA_CD_SUPERFICIE = '{model.p_cada_cd_superficie}'
                                                              AND TDCA_CD_TP_FABRICA = {model.p_tdca_cd_tp_fabrica}
                                                              AND CADA_CD_TP_FABRICA = '{model.p_cada_cd_tp_fabrica}'
                                                              AND R.ROTA_ID = RP.ROTA_ID
                                                              AND R.ROTA_SEQ = RP.ROTA_SEQ
                                                              AND POTR_CD = L.POTR_CD) + 1) PROXIMO_POSTO
 
                                  FROM SRQF1.LIB_POSTO_SRQ L
                                WHERE APLI_NR_OBRA = '{model.p_apli_nr_obra}'
                                   AND APLI_NR_LINHA = '{model.p_apli_nr_linha}'
                                   AND APLI_CT_ENTRE = '{model.p_apli_ct_entre}'
                                   AND TUBO_DT_AA = {model.p_tubo_dt_aa}
                                   AND TUBO_CD_FA = '{model.p_tubo_cd_fa}'
                                   AND TUBO_NR_SE = {model.p_tubo_nr_se}
                                   AND EMPR_CD = '{model.p_empr_cd}'
                                   AND FABR_CD = '{model.p_fabr_cd}'
                                   AND TIPR_CD = '{model.p_tipr_cd}'
                                   AND TDCA_CD_SUPERFICIE = {model.p_tdca_cd_superficie}
                                   AND CADA_CD_SUPERFICIE = '{model.p_cada_cd_superficie}'
                                   AND TDCA_CD_TP_FABRICA = {model.p_tdca_cd_tp_fabrica}
                                   AND CADA_CD_TP_FABRICA = '{model.p_cada_cd_tp_fabrica}'
                                   AND LIPO_DT_LIBERACAO =
                                       (SELECT MAX(LIPO_DT_LIBERACAO)
                                          FROM SRQF1.LIB_POSTO_SRQ L
                                         WHERE APLI_NR_OBRA = '{model.p_apli_nr_obra}'
                                           AND APLI_NR_LINHA = '{model.p_apli_nr_linha}'
                                           AND APLI_CT_ENTRE = '{model.p_apli_ct_entre}'
                                           AND TUBO_DT_AA = {model.p_tubo_dt_aa}
                                           AND TUBO_CD_FA = '{model.p_tubo_cd_fa}'
                                           AND TUBO_NR_SE = {model.p_tubo_nr_se}
                                           AND EMPR_CD = '{model.p_empr_cd}'
                                           AND FABR_CD = '{model.p_fabr_cd}'
                                           AND TIPR_CD = '{model.p_tipr_cd}'
                                           AND TDCA_CD_SUPERFICIE = {model.p_tdca_cd_superficie}
                                           AND CADA_CD_SUPERFICIE = '{model.p_cada_cd_superficie}'
                                           AND TDCA_CD_TP_FABRICA = {model.p_tdca_cd_tp_fabrica}
                                           AND CADA_CD_TP_FABRICA = '{model.p_cada_cd_tp_fabrica}')";
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                var posto = new PosicaoPostoModel();
                while (reader.Read())
                {
                    posto.ULTIMO_LIBERADO = reader["ULTIMO_LIBERADO"] is DBNull ? null : reader["ULTIMO_LIBERADO"].ToString();
                    posto.PROXIMO_POSTO = reader["PROXIMO_POSTO"] is DBNull ? null : reader["PROXIMO_POSTO"].ToString();
                }

                reader.Close();

                return posto;

            }

        }
    }

}
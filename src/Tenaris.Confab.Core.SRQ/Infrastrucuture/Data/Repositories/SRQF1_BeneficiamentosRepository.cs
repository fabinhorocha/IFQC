using AutoMapper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Data.Common;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Core.SRQ.Domain.Models.Exceptions;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys
{
    public class SRQF1_BeneficiamentosRepository : ISRQF1_BeneficiamentosRepository
    {
        private readonly IBaseRepository baseRepository;
        private readonly ILogService logger;
        private readonly IMapper mapper;

        public SRQF1_BeneficiamentosRepository(IConfiguration configuration, IBaseRepository baseRepository, ILogService logger, IMapper mapper)
        {
            this.baseRepository = baseRepository;
            this.logger = logger;
            this.mapper = mapper;
        }

        public bool PR_CONSISTIR_UDT_BENEF_SRQ(ConsitirUdtBeneficiamentoSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_CONSISTIR_UDT_BENEF_SRQ", model);
        }

        public bool PR_RECUPERAR_APLICXTUBO(RecuperarAplicXTuboModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_RECUPERAR_APLICXTUBO", model);
        }
        public bool PR_VERIFICAR_ROTA_FABRICA_SRQ(VerificarRotaFabricaSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_VERIFICAR_ROTA_FABRICA_SRQ", model);
        }

        public bool PR_RETORNO_TUBO_LINHA_BENEF(RetornaTuboLinhaBenefModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_RETORNO_TUBO_LINHA_BENEF", model);
        }

        public bool PR_VERIFICA_PASSAGEM_COM_MTE(VerificaPassagemComMTEModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_VERIFICA_PASSAGEM_COM_MTE", model);
        }

        public bool FN_DEFINE_VALIDACAO(string p_valida, OracleConnection dbConn, ref float result)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = $"select srqf1.pkg_beneficiamentos_srq.fn_define_validacao('{p_valida}') from dual";
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                result = Convert.ToSingle(((DbCommand)(object)cmd).ExecuteScalar());

                reader.Close();


                return true;

            }

        }

        public bool PR_VERIFICA_NOVA_ENTRADA(VerificaNovaEntradaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_VERIFICA_NOVA_ENTRADA", model);
        }

        public bool REGISTRAR_PASSAGEM_SRQ(RegistrarPassagemModel model, List<ManterTuboXAcessSRQModel> listManterTubo, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                var modelPassagem = mapper.Map<RegistrarPassagemUDT_E_LipoIDModel>(model);

                if (!PR_REGISTRAR_PASSAGEM_UDT_E_RETORNA_LIPO_ID(modelPassagem, listManterTubo, dbConn, ref errorMessage)) return false;
                else if (modelPassagem.v_lib_posto_id == null && listManterTubo != null && listManterTubo.Count > 0)
                {
                    model.p_retorno = "Ocorreu um erro ao registrar a passagem do UDT, o posto não foi liberado.";
                    throw new BusinessException("REGISTRAR_PASSAGEM_SRQ -> PR_REGISTRAR_PASSAGEM_UDT_E_RETORNA_TIPO_ID", TIPO_ERRO.EXCLAMATION, model.p_retorno, model);
                }
                else if (modelPassagem.p_ret_cod == -1)
                {
                    model.p_retorno = modelPassagem.p_ret_msg;
                    throw new BusinessException("REGISTRAR_PASSAGEM_SRQ -> PR_REGISTRAR_PASSAGEM_UDT_E_RETORNA_TIPO_ID", TIPO_ERRO.EXCLAMATION, model.p_retorno, model);
                }

                if (listManterTubo != null && listManterTubo.Count > 0)
                {
                    foreach (var modelManterTubo in listManterTubo)
                    {
                        modelManterTubo.p_acao = P_TIPO_ACAO_ENUM.IN;
                        modelManterTubo.p_lipo_id = modelPassagem.v_lib_posto_id;

                        if (!VALIDAR_ACESSORIO(model, modelManterTubo, dbConn, ref errorMessage)) return false;

                        if (!MANTER_TUBOXACESS(model, modelManterTubo, dbConn, ref errorMessage)) return false;


                        model.p_lpac_id_gerado = modelManterTubo.p_lpac_id_gerado;
                        model.p_retorno = "";
                    }
                }

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("REGISTRAR_PASSAGEM_SRQ", ex, model, ref errorMessage);

                return false;
            }
        }


        private bool VALIDAR_ACESSORIO(RegistrarPassagemModel model, ManterTuboXAcessSRQModel manterTubo, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {

                var validarAcessorioModel = new ValidarAcessorioSRQModel();
                validarAcessorioModel.p_apli_ct_entre = model.p_apli_ct_entre;
                validarAcessorioModel.p_apli_nr_linha = model.p_apli_nr_linha;
                validarAcessorioModel.p_apli_nr_obra = model.p_apli_nr_obra;
                validarAcessorioModel.p_cada_cd_superficie = model.p_cada_cd_superficie;
                validarAcessorioModel.p_cada_cd_tp_fabrica = model.p_cada_cd_tp_fabrica;
                validarAcessorioModel.p_cada_cd_tp_udt = model.p_cada_cd_tp_acessorio;
                validarAcessorioModel.p_empr_cd = model.p_empr_cd;
                validarAcessorioModel.p_fabr_cd = model.p_fabr_cd;
                validarAcessorioModel.p_potr_cd = model.p_potr_cd;
                validarAcessorioModel.p_tipr_cd = model.p_tipr_cd;
                validarAcessorioModel.p_udt_dt_aa = manterTubo.p_udt_dt_aa;
                validarAcessorioModel.p_udt_cd_fa = manterTubo.p_udt_cd_fa;
                validarAcessorioModel.p_udt_nr_se = manterTubo.p_udt_nr_se;

                if (!PR_VALIDAR_ACESSORIO_SRQ(validarAcessorioModel, dbConn))
                {
                    model.p_retorno = "Ocorreu um erro ao Validr o acessório.";
                    throw new BusinessException("VALIDAR_ACESSORIO -> PR_VALIDAR_ACESSORIO_SRQ", TIPO_ERRO.EXCLAMATION, model.p_retorno, validarAcessorioModel);
                }
                else if (validarAcessorioModel.p_ret_cod == null || validarAcessorioModel.p_ret_cod < 1)
                {
                    model.p_retorno = validarAcessorioModel.p_ret_msg;
                    throw new BusinessException("VALIDAR_ACESSORIO -> PR_VALIDAR_ACESSORIO_SRQ", TIPO_ERRO.EXCLAMATION, model.p_retorno, validarAcessorioModel);
                }


                logger.RegistrarInfo("VALIDAR_ACESSORIO -> PR_VALIDAR_ACESSORIO_SRQ", "", validarAcessorioModel);

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("VALIDAR_ACESSORIO -> PR_VALIDAR_ACESSORIO_SRQ", ex, manterTubo, ref errorMessage);

                return false;
            }
        }

        private bool MANTER_TUBOXACESS(RegistrarPassagemModel model, ManterTuboXAcessSRQModel manterTubo, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                if (!PR_MANTER_TUBOXACESS_SRQ(manterTubo, dbConn))
                {
                    model.p_retorno = "Ocorreu um erro ao Manter Tubo X Acess SRQ.";
                    throw new BusinessException("MANTER_TUBOXACESS -> PR_MANTER_TUBOXACESS_SRQ", TIPO_ERRO.EXCLAMATION, model.p_retorno, manterTubo);
                }
                else if (!string.IsNullOrEmpty(manterTubo.p_retorno) && manterTubo.p_retorno.Trim() != "null")
                {
                    model.p_retorno = manterTubo.p_retorno;
                    throw new BusinessException("MANTER_TUBOXACESS -> PR_MANTER_TUBOXACESS_SRQ", TIPO_ERRO.EXCLAMATION, model.p_retorno, manterTubo);
                }

                logger.RegistrarInfo("MANTER_TUBOXACESS -> PR_MANTER_TUBOXACESS_SRQ", "", manterTubo);

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("MANTER_TUBOXACESS -> PR_MANTER_TUBOXACESS_SRQ", ex, manterTubo, ref errorMessage);

                return false;
            }
        }

        private bool PR_REGISTRAR_PASSAGEM_UDT_E_RETORNA_LIPO_ID(RegistrarPassagemUDT_E_LipoIDModel model, List<ManterTuboXAcessSRQModel> listManterTubo, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                if (!baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_REGISTRAR_PASSAGEM_UDT", model, true))
                    throw new BusinessException("PR_REGISTRAR_PASSAGEM_UDT_E_RETORNA_LIPO_ID -> PR_REGISTRAR_PASSAGEM_UDT", TIPO_ERRO.EXCLAMATION, "Erro ao Registrar passagem de UDT no SRQ .", model);

                if (listManterTubo != null && listManterTubo.Count > 0)
                {
                    using (OracleCommand cmd = dbConn.CreateCommand())
                    {

                        if (model.p_ret_cod != -1)
                        {

                            cmd.CommandText = $"select srqf1.pkg_beneficiamentos_srq.fn_retorna_lipo_id() from dual";
                            cmd.CommandType = CommandType.Text;
                            cmd.BindByName = true;

                            model.v_lib_posto_id = cmd.ExecuteScalar() == null ? null : Convert.ToInt64(cmd.ExecuteScalar());
                        }


                    }
                }

                return true;

            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("PR_REGISTRAR_PASSAGEM_UDT_E_RETORNA_LIPO_ID", ex, model, ref errorMessage);
                return false;
            }

        }

        private bool PR_MANTER_TUBOXACESS_SRQ(ManterTuboXAcessSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_TUBOXACESS_SRQ", model, false);
        }

        public bool PR_VALIDAR_ACESSORIO_SRQ(ValidarAcessorioSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_VALIDAR_ACESSORIO_SRQ", model, withCursor: false);
        }

        public bool PR_RECUPERAR_ACESSORIOS(RecuperarAcessorioSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_RECUPERAR_ACESSORIOS", model, withCursor: true);
        }

        public bool PR_MANTER_USUXINSPECAO_SRQ(ManterUsuXInspecaoSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_USUXINSPECAO_SRQ", model);
        }

        public bool PR_MANTER_H_INSP_ANEXO(ManterHInspAnexoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_H_INSP_ANEXO", model);
        }

        public bool PR_REGISTRAR_PASSAGEM_UDT(RegistrarPassagemUDTModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_REGISTRAR_PASSAGEM_UDT", model);
        }

        public bool PR_MANTER_H_INSP_EXEC_SRQ(MaterHInspExecModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_H_INSP_EXEC_SRQ", model);
        }

        public bool PR_APROVA_DEFEITOS_D_S(AprovarDefeitosModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_APROVA_DEFEITOS_D_S", model);
        }

        public bool PR_EXISTE_PULMAO(ExistePulmaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_EXISTE_PULMAO", model);
        }

        public bool PR_GERAR_MTE(GerarMTEModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_GERAR_MTE", model);
        }

        public bool PR_REGISTRAR_TUBO_PULMAO(RegistrarTuboPulmaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_REGISTRAR_TUBO_PULMAO", model);
        }

        public bool PR_MANTER_H_INSP_INSTRU_SRQ(ManterHInspInstruModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_MANTER_H_INSP_INSTRU_SRQ", model);
        }

        public bool PR_RESOLVE_POSTO_EXTRA(ResolvePostoExtraModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_RESOLVE_POSTO_EXTRA", model);
        }

        public bool FN_VERIFICA_MUDANCA_TURNO(VerificaMudancaTurnoModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[6, 4]
            {
                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                {
                    (object) "P_POTR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_potr_cd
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

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_VERIFICA_MUDANCA_TURNO", arr_str_in, dbConn, ref p_ret);

            return p_ret;

        }

        public bool PR_CRIAR_NOVO_ACESSORIO_SRQ(CriarNovoAcessorioModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_CRIAR_NOVO_ACESSORIO_SRQ", model);
        }

        public bool PR_VALIDAR_LISTA_ACESSORIO_SRQ(ValidarListaAcessorioModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_VALIDAR_LISTA_ACESSORIO_SRQ", model);
        }

        public bool FN_INICIALIZAR_TRACKING_SEQ(string p_seq, OracleConnection dbConn, ref float result)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = $"select srqf1.pkg_beneficiamentos_srq.FN_INICIALIZAR_TRACKING_SEQ('{p_seq}') from dual";
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                result = Convert.ToSingle(((DbCommand)(object)cmd).ExecuteScalar());

                reader.Close();


                return true;

            }

        }

        public bool FN_RETORNA_LIPO_ID(OracleConnection dbConn, ref float result)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = $"select srqf1.pkg_beneficiamentos_srq.FN_RETORNA_LIPO_ID() from dual";
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                result = Convert.ToSingle(((DbCommand)(object)cmd).ExecuteScalar());

                reader.Close();


                return true;

            }

        }

        public bool PR_VALIDAR_BALANCA_IT_AUTM(ValidarbalancaITAutm model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_VALIDAR_BALANCA_IT_AUTM", model);
        }

        public bool PR_DEFINE_TIPO_CONSULTA(TipoConsultaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_DEFINE_TIPO_CONSULTA", model);
        }

        public bool PR_DEFINE_SITUACAO_LIBERACAO(SituacaoLiberacaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_DEFINE_SITUACAO_LIBERACAO", model);
        }

        public bool PR_MANTER_DEFEITOXREPARO_SRQ(ManterDefeitoXReparoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_MANTER_DEFEITOXREPARO_SRQ", model);
        }

        public bool PR_MANTER_DEFEITO_IDENT_SRQ(ManterDefeitoIdentModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_MANTER_DEFEITO_IDENT_SRQ", model);
        }

        public bool PR_MANTER_DEFXINSP_IDENT_SRQ(ManterDefInspModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_MANTER_DEFXINSP_IDENT_SRQ", model);
        }

        public bool PR_APROVAR_PEND_DEF_PULMAO(AprovarPendDefPulmaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_APROVAR_PEND_DEF_PULMAO", model);
        }

        public bool PR_ATUALIZAR_REPARO(AtualizarReparoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_ATUALIZAR_REPARO", model);
        }

        public bool PR_VERIFICA_INSPXFRESAXIR(VerificaInspXFresaXIrModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_VERIFICA_INSPXFRESAXIR", model);
        }

        public bool PR_MANTER_H_INDICACAO_SRQ(ManterHIndicacaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_MANTER_H_INDICACAO_SRQ", model);
        }

        public bool PR_DEFINE_COR_ETIQUETA(DefineCorEtiquetaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_DEFINE_COR_ETIQUETA", model);
        }

        public bool PR_ATUALIZAR_DADOS_SOLDAGEM(AtualizarDadosSoldagemModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_ATUALIZAR_DADOS_SOLDAGEM", model);
        }

        public bool PR_MANTER_BENE_TUBO_CONSUM_SRQ(ManterBeneTuboConsumSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_MANTER_BENE_TUBO_CONSUM_SRQ", model, false);
        }

        public bool PR_VALIDA_PWHT(ValidaPWHTModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_VALIDA_PWHT", model, false);
        }

        public bool PR_REGISTRAR_PASSAGEM_ACES_SRQ(RegistrarPassagemAcesModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_REGISTRAR_PASSAGEM_ACES_SRQ", model, false);
        }

        public bool PR_CONTROLAR_FREQ_BATELADA(ControlarFreqBateladaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_CONTROLAR_FREQ_BATELADA", model, false);
        }

        public bool PR_PENDENCIA_ENSAIO_LINHA(PendenciaEnsaioLinhaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_PENDENCIA_ENSAIO_LINHA", model, false);
        }

        public bool PR_CALC_RETORNO_ID_FRESA(CalcRetornoIdFresaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_CALC_RETORNO_ID_FRESA", model, false);
        }

        public bool PR_CLONA_POSTO_RETORNO(ClonaPostoRetornoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_CLONA_POSTO_RETORNO", model, false);
        }

        public bool PR_VERIFICA_PARAM_RETAU_SRQ(VerificaParamRetauModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_VERIFICA_PARAM_RETAU_SRQ", model, false);
        }

        public bool PR_INSERE_DEFEITO_D(InsereDefeitoDModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_INSERE_DEFEITO_D", model, false);
        }

        public bool PR_VERIFICA_PARAM_INSPO_SRQ(VerificaParamInspoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_VERIFICA_PARAM_INSPO_SRQ", model, false);
        }

        public bool FN_EXISTE_SITUACAO_PRODUCAO(ExisteSituacaoProducaoModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[3, 4]
            {
                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                {
                    (object) "P_SITUACAO",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_situacao
                },
                {
                    (object) "P_DECLARA",
                    (object) "VARCHAR2",
                    (object) 1,
                    (object) model.p_declara
                },

            };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_EXISTE_SITUACAO_PRODUCAO", arr_str_in, dbConn, ref p_ret);

            return p_ret;

        }

        public bool PR_INTERFACE_BALANCA_SRQ(InterfaceBalancaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_INTERFACE_BALANCA_SRQ", model, false);
        }

        public bool PR_EXCLUIR_TRACKING_FISICO(ExcluirTrackingFisicoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_EXCLUIR_TRACKING_FISICO", model, false);
        }

        public bool PR_GERAR_CLASSIFICACAO_INTF(GerarClassificacaoIntfModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_GERAR_CLASSIFICACAO_INTF", model, false);
        }

        public bool PR_GERAR_CLASSIFICACAO(GerarClassificacaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_EQUALITY_5LPP_SRQ.PR_GERAR_CLASSIFICACAO", model, false);
        }

        public bool PR_EXCLUIR_H_IND_LOG_SRQ(ExcluirHIndLogModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_EXCLUIR_H_IND_LOG_SRQ", model, false);
        }

        public bool PR_EXCLUIR_H_LOG_ACESSORIOS(ExcluirHLogAcessoriosModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_EXCLUIR_H_LOG_ACESSORIOS", model, false);
        }

        public bool PR_EXCLUIR_H_LOG_DEFEITOS(ExcluirHLogDefeitosModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_EXCLUIR_H_LOG_DEFEITOS", model, false);
        }

        public bool PR_EXCLUIR_H_INSTR_LOG_SRQ(ExcluirHInstrLogModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_EXCLUIR_H_INSTR_LOG_SRQ", model, false);
        }

        public bool PR_POSTO_APROVA_DEF_RJ(PostoAprovaDefRjModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_POSTO_APROVA_DEF_RJ", model, false);
        }

        public bool PR_CHECKAGEM_INSTRUMENTO(CheckInstrumentoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_CHECKAGEM_INSTRUMENTO", model, false);
        }

        public bool FN_DEFINE_DATA_ENTRADA_POSTO(DateTime pDataEntrada, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[1, 4]
            {
                {
                    (object) "P_DATA_ENTRADA_POSTO",
                    (object) "DATE",
                    (object) 8,
                    (object) pDataEntrada.ToString("dd/MM/yyyy")
                }
            };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_DEFINE_DATA_ENTRADA_POSTO", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_RETORNA_TUBO_CONFAB(RetornaTuboConfabModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_beneficiamentos_srq.PR_RETORNA_TUBO_CONFAB", model, false);
        }

        public bool PR_VALIDA_BLOQUEIO_CONFIG(ValidaBloqueioConfigModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_VALIDA_BLOQUEIO_CONFIG", model, false);
        }

        public bool PR_VERIFICA_EXIBE_TIPO(VerificaExibeTipoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_VERIFICA_EXIBE_TIPO", model, false);
        }

        public bool PR_RETESTE_OUTRA_ETAPA(RetesteOutraEtapaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_RETESTE_OUTRA_ETAPA", model, false);
        }

        public bool FN_RETORNA_OBS_REVISAO_PIE(string p_pie_cd, int p_pie_cd_rev, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[2, 4]
           {
                {
                    (object) "P_PIE_CD",
                    (object) "VARCHAR2",
                    (object) 20,
                    (object) p_pie_cd
                },
                 {
                    (object) "P_EMPR_CD",
                    (object) "NUMBER",
                    (object) 3,
                    (object) p_pie_cd_rev
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_DEFINE_DATA_ENTRADA_POSTO", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_RECUPERA_ULTIMA_SITUACAO(RecuperaUltimaSituacaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_RECUPERA_ULTIMA_SITUACAO", model, false);
        }

        public bool PR_DEFINE_SITUACAO_LIBERACAO(DefineSituacaoLiberacaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_DEFINE_SITUACAO_LIBERACAO", model, false);
        }

        public bool PR_EXCLUIR_SITUACAO_TUBO(ExcluirSituacaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.pkg_equality_benef_srq.PR_EXCLUIR_SITUACAO_TUBO", model, true);
        }

        public bool FN_RETORNAR_UDTSXFAB(string pEmpr, string pFabr, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[2, 4]
           {
                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) pEmpr
                },
                 {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) pFabr
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_RETORNAR_UDTSXFAB", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool FN_VERIFICAR_FABRICA_EX(string pEmpr, string pFabr, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[2, 4]
           {

                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) pEmpr
                },
                 {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) pFabr
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_VERIFICAR_FABRICA_EX", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool FN_TUBO_EM_PROCESSAMENTO(TuboEmProcessamentoModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[8, 4]
           {

                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                 {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                 {
                    (object) "P_CADA_CD_TP_FABRICA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_tp_fabrica
                },
                 {
                    (object) "P_TIPR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tipr_cd
                },
                 {
                    (object) "P_CADA_CD_SUPERFICIE",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_superficie
                },
                 {
                    (object) "P_TUBO_DT_AA",
                    (object) "NUMBER",
                    (object) 2,
                    (object) model.p_tubo_dt_aa
                },
                 {
                    (object) "P_TUBO_CD_FA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tubo_cd_fa
                },
                 {
                    (object) "P_TUBO_NR_SE",
                    (object) "NUMBER",
                    (object) 6,
                    (object) model.p_tubo_nr_se
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_TUBO_EM_PROCESSAMENTO", arr_str_in, dbConn, ref p_ret);

            return p_ret;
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

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.PKG_BENEFICIAMENTOS_SRQ.FN_DEFINE_TUBO_PASSAGEM", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_CONTROLAR_BLOQ_TUBO_BENEF(ControlarBloqTuboBenefModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_CONTROLAR_BLOQ_TUBO_BENEF", model, false);
        }

        public bool FN_VERIFICAR_POSTO_FUNC_SRQ(VerificaPostoFuncSRQModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[10, 4]
           {

                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                 {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                 {
                    (object) "P_CADA_CD_TP_FABRICA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_tp_fabrica
                },
                 {
                    (object) "P_TIPR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tipr_cd
                },
                 {
                    (object) "P_CADA_CD_SUPERFICIE",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_superficie
                },
                 {
                    (object) "P_APLI_NR_OBRA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_apli_ct_entre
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
                },
                 {
                    (object) "P_POTR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_potr_cd
                },
                 {
                    (object) "P_FUNCIONALIDADE",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_apli_ct_entre
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_VERIFICAR_POSTO_FUNC_SRQ", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool FN_EXISTE_POSTO_ROTA(ExistePostoRotaModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[9, 4]
           {

                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                 {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                 {
                    (object) "P_CADA_CD_TP_FABRICA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_tp_fabrica
                },
                 {
                    (object) "P_TIPR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tipr_cd
                },
                 {
                    (object) "P_CADA_CD_SUPERFICIE",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_superficie
                },
                 {
                    (object) "P_APLI_NR_OBRA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_apli_ct_entre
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
                },
                 {
                    (object) "P_POTR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_potr_cd
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_EXISTE_POSTO_ROTA", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_CONSULTAR_QUALIF_USU_SRQ(ConsultarQualifUsuModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_CONSULTAR_QUALIF_USU_SRQ", model, false);
        }

        public bool FN_VERIFICA_FUNC_DTREV(VerificaFuncDTrevModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[8, 4]
           {

                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                 {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                 {
                    (object) "P_CADA_CD_TP_FABRICA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_tp_fabrica
                },
                 {
                    (object) "P_TIPR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tipr_cd
                },
                 {
                    (object) "P_CADA_CD_SUPERFICIE",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_superficie
                },
                 {
                    (object) "P_APLI_NR_OBRA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_apli_ct_entre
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

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_VERIFICA_FUNC_DTREV", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool FN_VERIFICA_INDICA_MEDICAO(VerificaIndicaMedicaoModel model, OracleConnection dbConn)
        {
            object[,] arr_str_in = new object[7, 4]
           {

                {
                    (object) "P_EMPR_CD",
                    (object) "VARCHAR2",
                    (object) 4,
                    (object) model.p_empr_cd
                },
                 {
                    (object) "P_FABR_CD",
                    (object) "VARCHAR2",
                    (object) 10,
                    (object) model.p_fabr_cd
                },
                 {
                    (object) "P_CADA_CD_TP_FABRICA",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_tp_fabrica
                },
                 {
                    (object) "P_TIPR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_tipr_cd
                },
                 {
                    (object) "P_CADA_CD_SUPERFICIE",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_cada_cd_superficie
                },
                 {
                    (object) "P_POTR_CD",
                    (object) "VARCHAR2",
                    (object) 5,
                    (object) model.p_potr_cd
                },
                 {
                    (object) "P_INTU_CD",
                    (object) "NUMBER",
                    (object) 9,
                    (object) model.p_intu_cd
                }
           };

            var p_ret = false;

            baseRepository.RUN_FUNC_IN_ONLY("SRQF1.pkg_beneficiamentos_srq.FN_VERIFICA_FUNC_DTREV", arr_str_in, dbConn, ref p_ret);

            return p_ret;
        }

        public bool PR_MANTER_AJUSTE_LINHA(ManterAjusteLinhaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_AJUSTE_LINHA", model, false);
        }

        public bool PR_RETORNO_ACESSORIO_LINHA(RetornoAcessorioLinhaModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_RETORNO_ACESSORIO_LINHA", model, false);
        }

        public bool PR_VERIFICA_INSPECAO_POSTO(VerificaInspecaoPostoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_VERIFICA_INSPECAO_POSTO", model, false);
        }

        public bool PR_VERIFICA_INSP_FAB2FAB(VerificaInspFab2FabModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_VERIFICA_INSP_FAB2FAB", model, false);
        }

        public bool PR_BUSCAR_DOC_PIE_SRQ(BuscarDocPieSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_BUSCAR_DOC_PIE_SRQ", model, true);
        }

        public bool PR_LISTA_ACESSORIOS_DISP(ListarAcessoriosDispSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_LISTA_ACESSORIOS_DISP", model, true);
        }

        public bool PR_BUSCAR_DEFEITOS_PARAM_SRQ(BuscarDefeitosParamSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_BUSCAR_DEFEITOS_PARAM_SRQ", model, true);
        }

        public bool PR_EXIBIR_ROTA_APLICACAO(ExibirRotaAplicacaoSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_EXIBIR_ROTA_APLICACAO", model, true);
        }

        public bool PR_RETORNA_OBS_UDT(RetornaObsUDTSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_RETORNA_OBS_UDT", model, true);
        }

        public bool PR_MANTER_OBS_UDT_POSTO(RetornaObsUDTSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_OBS_UDT_POSTO", model, false);
        }

        public bool PR_MANTER_OBS_UDT_POSTO(ManterObsUdtPostoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_OBS_UDT_POSTO", model, false);
        }

        public bool PR_MANTER_OBS_POSTO_DESTINO(ManterObsUdtPostoDestinoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_MANTER_OBS_POSTO_DESTINO", model, false);
        }

        public bool PR_RETORNA_OBS_UDT_DESTINO(RetornaObsUDTDestinoSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_RETORNA_OBS_UDT_DESTINO", model, true);
        }

        public bool PR_BUSCAR_DEF_REALIZ_LIB_SRQ(BuscarDefRealizLibSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_BENEFICIAMENTOS_SRQ.PR_BUSCAR_DEF_REALIZ_LIB_SRQ", model, true);
        }


    }


}
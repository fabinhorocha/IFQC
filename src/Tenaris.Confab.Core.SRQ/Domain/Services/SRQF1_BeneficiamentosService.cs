using AutoMapper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Runtime.CompilerServices;
using System.Transactions;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Core.SRQ.Domain.Models.Exceptions;
using Tenaris.Confab.Core.SRQ.Domain.Models.InspecaoEnsaio;
using Tenaris.Confab.Core.SRQ.Domain.Models.TubosPulmao;
using Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys;

namespace Tenaris.Confab.Core.SRQ.Domain.Services
{
    public class SRQF1_BeneficiamentosService : ISRQF1_BeneficiamentosService
    {

        private readonly ISRQF1_BeneficiamentosRepository sRQF1_BeneficiamentosRepository;
        private readonly ISRQF1_ControlarTubosPulmaoRepository sRQF1_ControlarTubosPulmaoRepository;
        private readonly ISRQF1Repository sRQF1Repository;
        private readonly ISRQF1_ControlarInspEnsaioRepository sRQF1_ControlarInspEnsaioRepository;
        private readonly IConfiguration configuration;
        private readonly IAuthenticationService authenticationService;
        private readonly ISRQF1Service sRQF1Service;
        private readonly IMapper mapper;
        private readonly ILogService logger;


        public SRQF1_BeneficiamentosService(ISRQF1_BeneficiamentosRepository sRQF1_BeneficiamentosRepository, ISRQF1Repository sRQF1Repository, IConfiguration configuration, IAuthenticationService authenticationService, IMapper mapper, ILogService logger, ISRQF1Service sRQF1Service, ISRQF1_ControlarTubosPulmaoRepository sRQF1_ControlarTubosPulmaoRepository, ISRQF1_ControlarInspEnsaioRepository sRQF1_ControlarInspEnsaioRepository)
        {
            this.sRQF1_BeneficiamentosRepository = sRQF1_BeneficiamentosRepository;
            this.configuration = configuration;
            this.authenticationService = authenticationService;
            this.mapper = mapper;
            this.logger = logger;
            this.sRQF1Repository = sRQF1Repository;
            this.sRQF1Service = sRQF1Service;
            this.sRQF1_ControlarTubosPulmaoRepository = sRQF1_ControlarTubosPulmaoRepository;
            this.sRQF1_ControlarInspEnsaioRepository = sRQF1_ControlarInspEnsaioRepository;
        }

        public bool ConfirmPieceReaded(DadosPadraoTuboModel dataPieceModel, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askForConfirmationPulmaoD, ref bool askForConfirmationPulmaoG, ref BuscaAcessorioXFabricaSRQModel buscaAcessorioXFabricaSRQModel, ref List<CarregarGridInspecaoCursorModel> carregarGridInspecoesCursorModel, ref List<RetornaObsUDTDestinoSRQCursorModel> notesModel, ref List<BuscarRotaConsumiveisSRQCursorModel> buscarRotaConsumiveisSRQCursorModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                OracleTransaction transaction = null;

                try
                {
                    dbConn.Open();

                    transaction = dbConn.BeginTransaction();


                    float errorCode = 0;
                    string message = "";
                    var userLogged = authenticationService.Gravar_Usuario_Logado_Srq(dataPieceModel.p_usuario, dbConn, ref errorCode, ref message);
                    if (userLogged)
                    {

                        //Retorna aplicação do tubo
                        RecuperarAplicXTuboModel recuperarAplicXTuboModel = new RecuperarAplicXTuboModel
                        {
                            p_tubo_dt_aa = dataPieceModel.p_tubo_dt_aa,
                            p_tubo_cd_fa = dataPieceModel.p_tubo_cd_fa,
                            p_tubo_nr_se = dataPieceModel.p_tubo_nr_se
                        };

                        var ordername = dataPieceModel.p_apli_nr_obra + " " + dataPieceModel.p_apli_nr_linha + " " + dataPieceModel.p_apli_ct_entre;
                        var resultApp = GetApplication(ordername, recuperarAplicXTuboModel, dbConn, ref errorMessage);
                        if (!resultApp || String.IsNullOrEmpty(recuperarAplicXTuboModel.p_apli_nr_obra)) return false;


                        //Verifica a rota do tubo
                        if (!CheckRouteFactory(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref errorMessage)) return false;

                        //Se confirmado retorno, retorna com o tubo para a linha
                        //if (askForConfirmationReturn)
                        //{
                        //    if (!ReturnTube(recuperarAplicXTuboModel, pPlant, pProductType, pThread, pStation, dbConn, ref errorMessage))
                        //        return false;
                        //}

                        //Verifica se tubo esta no pulmao
                        if (!CheckPulmao(dataPieceModel, recuperarAplicXTuboModel, dbConn, ref askForConfirmationPulmaoD, ref askForConfirmationPulmaoG, ref errorMessage))
                            return false;

                        ////Verifica se passagem MTE
                        if (!CheckTrackingMTE(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref askForConfirmationMTE, ref errorMessage))
                            return false;

                        float result = 1;
                        if (!sRQF1_BeneficiamentosRepository.FN_DEFINE_VALIDACAO("SIM", dbConn, ref result))
                            throw new BusinessException("ConfirmPieceReaded -> FN_DEFINE_VALIDACAO", TIPO_ERRO.EXCLAMATION, "Erro na confirmação do tubo em procedimento do SRQ", new { valida = "SIM" });

                        BuscarDocPieSRQModel buscarDocPieSRQModel = GetPIE(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref errorMessage);
                        if (buscarDocPieSRQModel == null) return false;

                        // ApplyFrequencyControl
                        if (!ApplyFrequencyControl(buscarDocPieSRQModel, dataPieceModel, dbConn, ref errorMessage))
                            return false;

                        //Verifica e retorna inspeções                      
                        if (!GetInspections(buscarDocPieSRQModel, recuperarAplicXTuboModel, dataPieceModel, dbConn, ref carregarGridInspecoesCursorModel, ref errorMessage)) return false;

                        //Carregar acessórios do SRQ
                        if (!GetAccessoryByFactory(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref buscaAcessorioXFabricaSRQModel, ref errorMessage))
                            return false;

                        //Verifica e retorna notas                      
                        if (!GetNotes(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref notesModel, ref errorMessage)) return false;

                        //Verifica se existe consumiveis e retorna                     
                        if (!GetConsumables(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref buscarRotaConsumiveisSRQCursorModel, ref errorMessage)) return false;

                        //Consistir UDT
                        if (!ConsistUDT(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref askForConfirmationReturn, ref errorMessage))
                            return false;

                    }
                    else
                        throw new BusinessException("ConfirmPieceReaded -> Pr_Gravar_Usuario_Logado_Srq", TIPO_ERRO.EXCLAMATION, message, new { dataPieceModel.p_usuario });


                    transaction.Rollback();

                    return true;

                }
                catch (BusinessException be)
                {
                    transaction?.Rollback();

                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                    return false;
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();

                    logger.RegistrarExcecao("ConfirmPieceReaded", ex, dataPieceModel, ref errorMessage);

                    return false;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public bool ConfirmPieceEntry(DadosPadraoTuboModel dataPieceModel, List<ManterTuboXAcessSRQModel> pAccessories, List<RegistrarInspecaoModel> pInspections, List<RegistrarObsModel> pNotes, List<RegistrarConsumivelModel> pConsumables, GerarMTEModel pGerarMTE, RegistrarTuboPulmaoModel pRegisterPulmao, bool confirmNewInput, ref SituacaoLiberacaoModel situacaoLiberacao, ref bool askForConfirmation, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askConfirmTransfAplic, ref bool askConfirmTransfTuboXAplic, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                OracleTransaction transaction = null;

                try
                {
                    dbConn.Open();

                    using (transaction = dbConn.BeginTransaction())
                    {

                        var registrarPassagemModel = new RegistrarPassagemModel();
                        float errorCode = 0;
                        string message = "";
                        var userLogged = authenticationService.Gravar_Usuario_Logado_Srq(dataPieceModel.p_usuario, dbConn, ref errorCode, ref message);
                        if (userLogged)
                        {

                            //Definir data de entrada
                            var dateInput = DateTime.Now;
                            if (!sRQF1_BeneficiamentosRepository.FN_DEFINE_DATA_ENTRADA_POSTO(DateTime.Now, dbConn))
                                throw new BusinessException("ConfirmPieceEntry -> FN_DEFINE_DATA_ENTRADA_POSTO", TIPO_ERRO.EXCLAMATION, "Erro na definição da data de entrada no posto do SRQ", new { date = DateTime.Now, station = dataPieceModel.p_potr_cd });

                            //Retorna aplicação do tubo
                            RecuperarAplicXTuboModel recuperarAplicXTuboModel = new RecuperarAplicXTuboModel
                            {
                                //p_tubo_dt_aa = Convert.ToInt32(piecenumber.Split(' ')[0]),
                                //p_tubo_cd_fa = piecenumber.Split(' ')[1],
                                //p_tubo_nr_se = Convert.ToInt32(piecenumber.Split(' ')[2])
                                p_tubo_dt_aa = dataPieceModel.p_tubo_dt_aa,
                                p_tubo_cd_fa = dataPieceModel.p_tubo_cd_fa,
                                p_tubo_nr_se = dataPieceModel.p_tubo_nr_se
                            };
                            var ordername = dataPieceModel.p_apli_nr_obra + " " + dataPieceModel.p_apli_nr_linha + " " + dataPieceModel.p_apli_ct_entre;
                            var resultApp = GetApplication(ordername, recuperarAplicXTuboModel, dbConn, ref errorMessage);
                            if (!resultApp || String.IsNullOrEmpty(recuperarAplicXTuboModel.p_apli_nr_obra)) return false;


                            BuscarDocPieSRQModel buscarDocPieSRQModel = GetPIE(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref errorMessage);
                            if (buscarDocPieSRQModel == null) return false;

                            //Verifica a rota do tubo
                            if (!CheckRouteFactory(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref errorMessage)) return false;

                            //Se confirmado retorno, retorna com o tubo para a linha
                            if (askForConfirmationReturn)
                            {
                                if (!ReturnTube(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref errorMessage))
                                    return false;
                            }

                            float result = 1;
                            if (!sRQF1_BeneficiamentosRepository.FN_DEFINE_VALIDACAO("SIM", dbConn, ref result))
                                throw new BusinessException("ConfirmPieceEntry -> FN_DEFINE_VALIDACAO", TIPO_ERRO.EXCLAMATION, "Erro na confirmação do tubo em procedimento do SRQ", new { valida = "SIM" });

                            //Verifica se nova entrada
                            if (!CheckNewInput(recuperarAplicXTuboModel, dataPieceModel, confirmNewInput, dbConn, ref askForConfirmation, ref errorMessage))
                                return false;

                            ////Verifica se passagem MTE
                            if (!CheckTrackingMTE(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref askForConfirmationMTE, ref errorMessage))
                                return false;

                            //Consistir UDT
                            if (!ConsistUDT(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref askForConfirmationReturn, ref errorMessage))
                                return false;

                            // ApplyFrequencyControl
                            if (!ApplyFrequencyControl(buscarDocPieSRQModel, dataPieceModel, dbConn, ref errorMessage))
                                return false;

                            //Registrar Inspeções
                            if (!RegisterInspections(recuperarAplicXTuboModel, dataPieceModel, pInspections, dbConn, ref errorMessage))
                                return false;

                            //Registrar Observações
                            if (!RegisterNotes(dataPieceModel, recuperarAplicXTuboModel, pNotes, dbConn, ref errorMessage))
                                return false;

                            //Registra Passagem no SRQ                            
                            if (!RegisterTracking(buscarDocPieSRQModel, recuperarAplicXTuboModel, pAccessories, pGerarMTE, pRegisterPulmao, dataPieceModel, dateInput, dbConn, ref askConfirmTransfAplic, ref askConfirmTransfTuboXAplic, ref registrarPassagemModel, ref situacaoLiberacao, ref errorMessage))
                                return false;

                            //Registrar Observações
                            if (!RegisterConsumables(dataPieceModel, recuperarAplicXTuboModel, pConsumables, dbConn, ref errorMessage))
                                return false;

                        }
                        else
                            throw new BusinessException("RegistrarPassagem_Srq -> Pr_Gravar_Usuario_Logado_Srq", TIPO_ERRO.EXCLAMATION, message, new { dataPieceModel.p_usuario });


                        transaction.Commit();

                        return true;
                    }

                }
                catch (BusinessException be)
                {
                    transaction?.Rollback();

                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                    return false;
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();

                    logger.RegistrarExcecao("Consistir_Tubo_Bene_Srq", ex, dataPieceModel, ref errorMessage);

                    return false;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public RecuperarAplicXTuboModel GetApplication(string piecenumber, ref Error errorMessage)
        {

            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {

                try
                {
                    dbConn.Open();

                    //Retorna aplicação do tubo
                    var recuperarAplicXTuboModel = new RecuperarAplicXTuboModel
                    {
                        p_tubo_dt_aa = Convert.ToInt32(piecenumber.Split(' ')[0]),
                        p_tubo_cd_fa = piecenumber.Split(' ')[1],
                        p_tubo_nr_se = Convert.ToInt32(piecenumber.Split(' ')[2])
                    };
                    var resultApp = GetApplication(recuperarAplicXTuboModel, dbConn, ref errorMessage);
                    if (!resultApp || String.IsNullOrEmpty(recuperarAplicXTuboModel.p_apli_nr_obra)) return null;

                    return recuperarAplicXTuboModel;

                }
                catch (BusinessException be)
                {

                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetApplication", ex, new { piecenumber }, ref errorMessage);

                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public bool GetAccessories(DadosPadraoTuboModel dataPieceModel, ref BuscaAcessorioXFabricaSRQModel buscaAcessorioXFabricaSRQModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                OracleTransaction transaction = null;

                try
                {
                    dbConn.Open();

                    transaction = dbConn.BeginTransaction();

                    float errorCode = 0;
                    string message = "";
                    var userLogged = authenticationService.Gravar_Usuario_Logado_Srq(dataPieceModel.p_usuario, dbConn, ref errorCode, ref message);
                    if (userLogged)
                    {
                        //Retorna aplicação do tubo
                        RecuperarAplicXTuboModel recuperarAplicXTuboModel = new RecuperarAplicXTuboModel
                        {
                            p_tubo_dt_aa = dataPieceModel.p_tubo_dt_aa,
                            p_tubo_cd_fa = dataPieceModel.p_tubo_cd_fa,
                            p_tubo_nr_se = dataPieceModel.p_tubo_nr_se
                        };
                        var resultApp = GetApplication(recuperarAplicXTuboModel, dbConn, ref errorMessage);
                        if (!resultApp || String.IsNullOrEmpty(recuperarAplicXTuboModel.p_apli_nr_obra)) return false;

                        //Carregar acessórios do SRQ
                        if (!GetAccessoryByFactory(recuperarAplicXTuboModel, dataPieceModel, dbConn, ref buscaAcessorioXFabricaSRQModel, ref errorMessage))
                            return false;

                    }
                    else
                        throw new BusinessException("GetAcessories -> Pr_Gravar_Usuario_Logado_Srq", TIPO_ERRO.EXCLAMATION, message, new { userCode = dataPieceModel.p_usuario });


                    transaction.Commit();

                    return true;
                }
                catch (BusinessException be)
                {
                    transaction?.Rollback();

                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                    return false;
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();

                    logger.RegistrarExcecao("GetAcessories", ex, dataPieceModel, ref errorMessage);

                    return false;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public RetornaTuboConfabModel? GetPieceConfab(string thirdPiece, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    RetornaTuboConfabModel retornaTuboConfabModel = new RetornaTuboConfabModel() { p_tubo_nr_tb_terc = thirdPiece };
                    if (!sRQF1_BeneficiamentosRepository.PR_RETORNA_TUBO_CONFAB(retornaTuboConfabModel, dbConn))
                        throw new BusinessException("GetPieceConfab -> PR_RETORNA_TUBO_CONFAB", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar o número de peça confab", retornaTuboConfabModel);

                    return retornaTuboConfabModel;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetPieceConfab", ex, new { thirdPiece }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarDefeitosParamSRQCursorModel> GetDefects(DadosPadraoTuboModel dataPieceModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                BuscarDefeitosParamSRQModel buscarDefeitosParamSRQModel = new BuscarDefeitosParamSRQModel()
                {
                    P_EMPR_CD = dataPieceModel.p_empr_cd,
                    P_FABR_CD = dataPieceModel.p_fabr_cd,
                    P_CADA_CD_SUPERFICIE = dataPieceModel.p_cada_cd_superficie,
                    P_CADA_CD_TP_FABRICA = dataPieceModel.p_cada_cd_tp_fabrica,
                    P_TIPR_CD = dataPieceModel.p_tipr_cd,
                    P_PADE_ID = 0,
                    P_TIPD_CD = P_TIPO_ENUM.PTDET,
                    P_VALIDOS = "V",
                    P_POTR_CD = dataPieceModel.p_potr_cd,
                    P_INTU_NR = 0

                };

                try
                {
                    dbConn.Open();


                    if (!sRQF1_BeneficiamentosRepository.PR_BUSCAR_DEFEITOS_PARAM_SRQ(buscarDefeitosParamSRQModel, dbConn))
                        throw new BusinessException("GetDefects -> pr_buscar_defeitos_param_srq", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os defeitos.", buscarDefeitosParamSRQModel);

                    return buscarDefeitosParamSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetDefects", ex, buscarDefeitosParamSRQModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<ExibirRotaAplicacaoSRQCursorModel> GetRoute(DadosPadraoTuboModel dataPieceModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    ExibirRotaAplicacaoSRQModel exibirRotaAplicacaoSRQModel = new ExibirRotaAplicacaoSRQModel
                    {
                        P_EMPR_CD = dataPieceModel.p_empr_cd,
                        P_FABR_CD = dataPieceModel.p_fabr_cd,
                        P_CADA_CD_TP_FABRICA = dataPieceModel.p_cada_cd_tp_fabrica,
                        P_TIPR_CD = dataPieceModel.p_tipr_cd,
                        P_CADA_CD_SUPERFICIE = dataPieceModel.p_cada_cd_superficie,
                        P_APLI_NR_OBRA = dataPieceModel.p_apli_nr_obra,
                        P_APLI_NR_LINHA = dataPieceModel.p_apli_nr_linha,
                        P_APLI_CT_ENTRE = dataPieceModel.p_apli_ct_entre,
                        P_LOPR_CD = ""
                    };

                    if (!sRQF1_BeneficiamentosRepository.PR_EXIBIR_ROTA_APLICACAO(exibirRotaAplicacaoSRQModel, dbConn))
                        throw new BusinessException("GetRoute -> PR_EXIBIR_ROTA_APLICACAO", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar a rota.", exibirRotaAplicacaoSRQModel);


                    logger.RegistrarInfo("GetRoute -> PR_EXIBIR_ROTA_APLICACAO", "", exibirRotaAplicacaoSRQModel);

                    return exibirRotaAplicacaoSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetRoute", ex, dataPieceModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarDefRealizLibSRQCursorModel> GetDefectsDone(DadosPadraoTuboModel dataModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                OracleTransaction transaction = null;

                try
                {
                    dbConn.Open();

                    using (transaction = dbConn.BeginTransaction())
                    {

                        BuscarDefRealizLibSRQModel model = new BuscarDefRealizLibSRQModel
                        {
                            p_empr_cd = dataModel.p_empr_cd,
                            p_posto = dataModel.p_potr_cd,
                            p_fabr_cd = dataModel.p_fabr_cd,
                            p_cada_cd_tp_fabrica = dataModel.p_cada_cd_tp_fabrica,
                            p_tipr_cd = dataModel.p_tipr_cd,
                            p_cada_cd_superficie = dataModel.p_cada_cd_superficie,
                            p_cdfa = "'" + dataModel.p_tubo_cd_fa + "'",
                            p_dtaa = dataModel.p_tubo_dt_aa,
                            p_nrse = dataModel.p_tubo_nr_se,
                            p_opcao_ret = 0
                        };

                        if (!sRQF1_BeneficiamentosRepository.PR_BUSCAR_DEF_REALIZ_LIB_SRQ(model, dbConn))
                            throw new BusinessException("GetDefectsDone -> PR_BUSCAR_DEF_REALIZ_LIB_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", model);


                        logger.RegistrarInfo("GetDefectsDone -> PR_BUSCAR_DEF_REALIZ_LIB_SRQ", "", model);

                        return model.CursorResult;
                    }
                }
                catch (BusinessException be)
                {
                    transaction?.Rollback();
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    logger.RegistrarExcecao("GetDefectsDone", ex, dataModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        private bool RegisterInspections(RecuperarAplicXTuboModel recuperarAplicXTuboModel, DadosPadraoTuboModel dataPieceModel, List<RegistrarInspecaoModel> pInspections, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {

                foreach (var inspection in pInspections)
                {
                    inspection.p_empr_cd = dataPieceModel.p_empr_cd;
                    inspection.p_fabr_cd = dataPieceModel.p_fabr_cd;
                    inspection.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                    inspection.p_tipr_cd = dataPieceModel.p_tipr_cd;
                    inspection.p_potr_cd = dataPieceModel.p_potr_cd;
                    inspection.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;


                    var tuple = new Tuple<RecuperarAplicXTuboModel, RegistrarInspecaoModel>(recuperarAplicXTuboModel, inspection);
                    MaterHInspExecModel materHInspExecModel = mapper.Map<MaterHInspExecModel>(tuple);

                    if (!sRQF1_BeneficiamentosRepository.PR_MANTER_H_INSP_EXEC_SRQ(materHInspExecModel, dbConn))
                    {
                        var message = $"Ocorreu um erro ao manter a inspeção {inspection.inpr_descr} no SRQ.";
                        throw new BusinessException("RegisterInspections -> PR_MANTER_H_INSP_EXEC_SRQ", TIPO_ERRO.EXCLAMATION, message, materHInspExecModel);
                    }

                    inspection.p_hiex_seq = materHInspExecModel.p_hiex_seq;

                    logger.RegistrarInfo("RegisterInspections -> PR_MANTER_H_INSP_EXEC_SRQ", "", materHInspExecModel);

                    //Registrar Instrumentos
                    if (!RegisterTools(dataPieceModel, inspection, dbConn, ref errorMessage)) return false;

                    //Registrar Defeitos
                    if (!RegisterDefects(recuperarAplicXTuboModel, inspection, dbConn, ref errorMessage)) return false;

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
                logger.RegistrarExcecao("RegisterInspections", ex, recuperarAplicXTuboModel, ref errorMessage);

                return false;
            }
        }

        private bool RegisterDefects(RecuperarAplicXTuboModel recuperarAplicXTuboModel, RegistrarInspecaoModel inspection, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                foreach (var defect in inspection.p_defeitos)
                {
                    var acao = defect.p_acao == null ? P_TIPO_ACAO_ENUM.REPARO : defect.p_acao;
                    var manterDefeitoXReparoModel = new ManterDefeitoXReparoModel()
                    {
                        p_acao = acao,
                        p_posto = defect.p_posto,
                        p_sinete = defect.p_sinete,
                        p_operador = defect.p_operador,
                        p_rpef_seq = defect.p_rpef_seq,
                        p_seq_defeito = defect.p_seq_defeito
                    };

                    if (!this.sRQF1_BeneficiamentosRepository.PR_MANTER_DEFEITOXREPARO_SRQ(manterDefeitoXReparoModel, dbConn))
                        throw new BusinessException("RegisterDefects -> PR_MANTER_DEFEITOXREPARO_SRQ", TIPO_ERRO.EXCLAMATION, "Ocorreu erro ao manter o defeito x reparo no SRQ.", manterDefeitoXReparoModel);

                    if (defect.p_acao == P_TIPO_ACAO_ENUM.REPARO)
                    {
                        var manterDefInspModel = mapper.Map<ManterDefInspModel>(defect);
                        manterDefInspModel.p_rpef_seq = manterDefeitoXReparoModel.p_rpef_seq_novo;
                        manterDefInspModel.p_potr_cd_detec = defect.p_posto;
                        manterDefInspModel.p_empr_cd = inspection.p_empr_cd;
                        manterDefInspModel.p_fabr_cd = inspection.p_fabr_cd;
                        manterDefInspModel.p_cada_cd_tp_fabrica = inspection.p_cada_cd_tp_fabrica;
                        manterDefInspModel.p_tipr_cd = inspection.p_tipr_cd;
                        manterDefInspModel.p_cada_cd_superficie = inspection.p_cada_cd_superficie;
                        manterDefInspModel.p_tubo_cd_fa = recuperarAplicXTuboModel.p_tubo_cd_fa;
                        manterDefInspModel.p_tubo_dt_aa = recuperarAplicXTuboModel.p_tubo_dt_aa;
                        manterDefInspModel.p_tubo_nr_se = recuperarAplicXTuboModel.p_tubo_nr_se;

                        if (!sRQF1_BeneficiamentosRepository.PR_MANTER_DEFXINSP_IDENT_SRQ(manterDefInspModel, dbConn))
                            throw new BusinessException("RegisterDefects -> PR_MANTER_DEPR_MANTER_DEFXINSP_IDENT_SRQFEITO_IDENT_SRQ", TIPO_ERRO.EXCLAMATION, "Ocorreu erro ao manter o defeito no SRQ.", manterDefInspModel);

                        logger.RegistrarInfo("RegisterDefects -> PR_MANTER_DEFEITO_IDENT_SRQ", "", manterDefInspModel);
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
                logger.RegistrarExcecao("RegisterDefects", ex, inspection, ref errorMessage);

                return false;
            }

        }

        private bool RegisterTools(DadosPadraoTuboModel dataPieceModel, RegistrarInspecaoModel inspection, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {

                foreach (var tool in inspection.p_instrumentos)
                {

                    var recuperarDadosInstrumentoModel = new RecuperarDadosInstrumentoModel()
                    {
                        p_cd_instrum = tool,
                        p_empr_cd = dataPieceModel.p_empr_cd
                    };

                    if (!sRQF1Service.GetTool(recuperarDadosInstrumentoModel, dbConn, ref errorMessage)) return false;


                    var manterHInspInstruModel = new ManterHInspInstruModel()
                    {
                        p_hiex_seq = inspection.p_hiex_seq,
                        p_inst_cd_instrument = tool
                    };


                    if (!sRQF1_BeneficiamentosRepository.PR_MANTER_H_INSP_INSTRU_SRQ(manterHInspInstruModel, dbConn))
                    {
                        var message = $"Ocorreu um erro ao registrar o instrumento {recuperarDadosInstrumentoModel.p_cd_instrum} no SRQ.";
                        throw new BusinessException("RegisterTools -> PR_MANTER_H_INSP_INSTRU_SRQ", TIPO_ERRO.EXCLAMATION, message, manterHInspInstruModel);
                    }

                    logger.RegistrarInfo("RegisterTools -> PR_MANTER_H_INSP_INSTRU_SRQ", "", manterHInspInstruModel);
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
                logger.RegistrarExcecao("RegisterTools", ex, inspection, ref errorMessage);

                return false;
            }
        }

        private bool ConsistUDT(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref bool askForConfirmationReturn, ref Error errorMessage)
        {

            try
            {

                var consitirUdtBeneficiamentoSRQModel = mapper.Map<ConsitirUdtBeneficiamentoSRQModel>(application);
                consitirUdtBeneficiamentoSRQModel.p_empr_cd = dataPieceModel.p_empr_cd;
                consitirUdtBeneficiamentoSRQModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                consitirUdtBeneficiamentoSRQModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                consitirUdtBeneficiamentoSRQModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                consitirUdtBeneficiamentoSRQModel.p_potr_cd = dataPieceModel.p_potr_cd;
                consitirUdtBeneficiamentoSRQModel.p_resposta_operador = 0;
                consitirUdtBeneficiamentoSRQModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                consitirUdtBeneficiamentoSRQModel.p_tipo_acao = "VALIDAR";

                var piecenumber = application.p_tubo_dt_aa + " " + application.p_tubo_cd_fa + " " + application.p_tubo_nr_se.ToString();
                if (!sRQF1_BeneficiamentosRepository.PR_CONSISTIR_UDT_BENEF_SRQ(consitirUdtBeneficiamentoSRQModel, dbConn))
                {
                    var message = $"Ocorreu um erro ao consistir beneficiamento para a peça {piecenumber} no SRQ.";
                    throw new BusinessException("ConsistUDT -> PR_CONSISTIR_UDT_BENEF_SRQ", TIPO_ERRO.EXCLAMATION, message, consitirUdtBeneficiamentoSRQModel);
                }
                else if (consitirUdtBeneficiamentoSRQModel.p_ret_cod == -1)
                    throw new BusinessException("ConsistUDT -> PR_CONSISTIR_UDT_BENEF_SRQ", TIPO_ERRO.EXCLAMATION, consitirUdtBeneficiamentoSRQModel.p_ret_msg, consitirUdtBeneficiamentoSRQModel);
                else if (consitirUdtBeneficiamentoSRQModel.p_ret_cod == 2)
                {
                    askForConfirmationReturn = true;
                    throw new BusinessException("ConsistUDT -> PR_CONSISTIR_UDT_BENEF_SRQ", TIPO_ERRO.EXCLAMATION, consitirUdtBeneficiamentoSRQModel.p_ret_msg, consitirUdtBeneficiamentoSRQModel);
                }


                logger.RegistrarInfo("ConsistUDT -> PR_CONSISTIR_UDT_BENEF_SRQ", "", consitirUdtBeneficiamentoSRQModel);

                return true;

            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("Consistir_Tubo_Bene_Srq", ex, application, ref errorMessage);

                return false;
            }


        }

        private bool ApplyFrequencyControl(BuscarDocPieSRQModel buscarDocPieSRQModel, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref Error errorMessage)
        {

            var model = new ControlarFreqEnsaioModel
            {
                p_apli_ct_entre = dataPieceModel.p_apli_ct_entre,
                p_apli_nr_linha = dataPieceModel.p_apli_nr_linha,
                p_apli_nr_obra = dataPieceModel.p_apli_nr_obra,
                p_empr_cd = dataPieceModel.p_empr_cd,
                p_fabr_cd = dataPieceModel.p_fabr_cd,
                p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica,
                p_tipr_cd = dataPieceModel.p_tipr_cd,
                p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie,
                p_potr_cd = dataPieceModel.p_potr_cd,
                p_pie_cd = buscarDocPieSRQModel.CursorResult[0].PIE_CD,
                p_pie_cd_rev = buscarDocPieSRQModel.CursorResult[0].PIE_CD_REV,
                p_tubo_dt_aa = dataPieceModel.p_tubo_dt_aa,
                p_tubo_cd_fa = dataPieceModel.p_tubo_cd_fa,
                p_tubo_nr_se = dataPieceModel.p_tubo_nr_se,
                p_sqfe_dia = DateTime.Now.ToString("dd/MM/yyyy"),
            };

            try
            {
                if (!sRQF1_ControlarInspEnsaioRepository.PR_CONTROLAR_FREQ_ENSAIO_SRQ(model, dbConn))
                    throw new BusinessException("ApplyControlFrequency -> PR_CONTROLAR_FREQ_ENSAIO_SRQ", TIPO_ERRO.EXCLAMATION, $"Não foi possível aplicar controle de frequencia.", model);

                logger.RegistrarInfo("ApplyControlFrequency -> PR_CONTROLAR_FREQ_ENSAIO_SRQ", "", model);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("ApplyControlFrequency", ex, model, ref errorMessage);

                return false;
            }
        }

        private bool GetApplication(RecuperarAplicXTuboModel application, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                if (!sRQF1_BeneficiamentosRepository.PR_RECUPERAR_APLICXTUBO(application, dbConn))
                    throw new BusinessException("GetApplication -> PR_RECUPERAR_APLICXTUBO", TIPO_ERRO.EXCLAMATION, $"Não foi possível recuperar a aplicação para o tubo.", application);


                logger.RegistrarInfo("GetApplication -> PR_RECUPERAR_APLICXTUBO", "", application);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("GetApplication", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool GetApplication(string applicationName, RecuperarAplicXTuboModel application, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                if (!sRQF1_BeneficiamentosRepository.PR_RECUPERAR_APLICXTUBO(application, dbConn))
                    throw new BusinessException("GetApplication -> PR_RECUPERAR_APLICXTUBO", TIPO_ERRO.EXCLAMATION, $"Não foi possível recuperar a aplicação para o tubo.", application);

                var aplicReturnSRQ = application.p_apli_nr_obra + " " + application.p_apli_nr_linha + " " + application.p_apli_ct_entre;
                if (applicationName != aplicReturnSRQ)
                    throw new BusinessException("ConfirmPieceEntry -> PR_RECUPERAR_APLICXTUBO", TIPO_ERRO.EXCLAMATION, $"Tubo não pertence a aplicação informada.", application);

                logger.RegistrarInfo("GetApplication -> PR_RECUPERAR_APLICXTUBO", "", application);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("GetApplication", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool CheckRouteFactory(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                var verificarRotaFabricaSRQModel = mapper.Map<VerificarRotaFabricaSRQModel>(application);
                verificarRotaFabricaSRQModel.p_empr_cd = dataPieceModel.p_empr_cd;
                verificarRotaFabricaSRQModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                verificarRotaFabricaSRQModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                verificarRotaFabricaSRQModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                verificarRotaFabricaSRQModel.p_potr_cd = dataPieceModel.p_potr_cd;
                verificarRotaFabricaSRQModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;


                if (!sRQF1_BeneficiamentosRepository.PR_VERIFICAR_ROTA_FABRICA_SRQ(verificarRotaFabricaSRQModel, dbConn))
                {
                    var message = "Ocorreu um erro ao tentar verificar a rota de fábrica no SRQ.";
                    throw new BusinessException("CheckRouteFactory -> PR_VERIFICAR_ROTA_FABRICA_SRQ", TIPO_ERRO.EXCLAMATION, message, application);
                }
                else if (verificarRotaFabricaSRQModel.p_ret_cod == 0)
                    throw new BusinessException("CheckRouteFactory -> PR_VERIFICAR_ROTA_FABRICA_SRQ", TIPO_ERRO.EXCLAMATION, verificarRotaFabricaSRQModel.p_ret_msg, verificarRotaFabricaSRQModel);

                logger.RegistrarInfo("CheckRouteFactory -> PR_VERIFICAR_ROTA_FABRICA_SRQ", "", verificarRotaFabricaSRQModel);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("CheckRouteFactory", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool GetInspections(BuscarDocPieSRQModel buscarDocPieSRQModel, RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref List<CarregarGridInspecaoCursorModel> inspecoesModel, ref Error errorMessage)
        {
            try
            {
                CarregarGridInspecaoModel carregarGridInspecaoModel = mapper.Map<CarregarGridInspecaoModel>(application);
                carregarGridInspecaoModel.p_empr_cd = dataPieceModel.p_empr_cd;
                carregarGridInspecaoModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                carregarGridInspecaoModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                carregarGridInspecaoModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                carregarGridInspecaoModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                carregarGridInspecaoModel.p_potr_cd = dataPieceModel.p_potr_cd;
                carregarGridInspecaoModel.p_pie_cd = buscarDocPieSRQModel.CursorResult[0].PIE_CD;
                carregarGridInspecaoModel.p_pie_cd_rev = buscarDocPieSRQModel.CursorResult[0].PIE_CD_REV;

                if (!sRQF1Repository.PR_CARREGAR_GRID_INSPECAO(carregarGridInspecaoModel, dbConn))
                {
                    var message = "Ocorreu um erro ao tentar carregar as inspeções no SRQ.";
                    throw new BusinessException("GetInspections -> PR_CARREGAR_GRID_INSPECAO", TIPO_ERRO.EXCLAMATION, message, carregarGridInspecaoModel);
                }


                inspecoesModel = carregarGridInspecaoModel.CursorResult;


                logger.RegistrarInfo("GetInspections -> PR_CARREGAR_GRID_INSPECAO", "", carregarGridInspecaoModel);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("GetInspections", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool GetNotes(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref List<RetornaObsUDTDestinoSRQCursorModel> notesModel, ref Error errorMessage)
        {
            try
            {

                var retornaObsUDTDestinoSRQModel = mapper.Map<RetornaObsUDTDestinoSRQModel>(application);
                retornaObsUDTDestinoSRQModel.P_EMPR_CD = dataPieceModel.p_empr_cd;
                retornaObsUDTDestinoSRQModel.P_FABR_CD = dataPieceModel.p_fabr_cd;
                retornaObsUDTDestinoSRQModel.P_CADA_CD_TP_FABRICA = dataPieceModel.p_cada_cd_tp_fabrica;
                retornaObsUDTDestinoSRQModel.P_TIPR_CD = dataPieceModel.p_tipr_cd;
                retornaObsUDTDestinoSRQModel.P_CADA_CD_SUPERFICIE = dataPieceModel.p_cada_cd_superficie;
                retornaObsUDTDestinoSRQModel.P_POTR_CD = dataPieceModel.p_potr_cd;

                if (!sRQF1_BeneficiamentosRepository.PR_RETORNA_OBS_UDT_DESTINO(retornaObsUDTDestinoSRQModel, dbConn))
                {
                    var message = "Ocorreu um erro ao tentar carregar as observações de destino no SRQ.";
                    throw new BusinessException("GetNotes -> PR_RETORNA_OBS_UDT_DESTINO", TIPO_ERRO.EXCLAMATION, message, retornaObsUDTDestinoSRQModel);
                }


                notesModel = retornaObsUDTDestinoSRQModel.CursorResult;


                logger.RegistrarInfo("GetNotes -> PR_RETORNA_OBS_UDT_DESTINO", "", retornaObsUDTDestinoSRQModel);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("GetNotes", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool GetConsumables(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref List<BuscarRotaConsumiveisSRQCursorModel> buscarRotaConsumiveisSRQCursorModel, ref Error errorMessage)
        {
            try
            {

                var benefHabilitarConsumModel = new BenefHabilitarConsumModel();
                benefHabilitarConsumModel.p_empr_cd = dataPieceModel.p_empr_cd;
                benefHabilitarConsumModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                benefHabilitarConsumModel.p_tdca_cd_tp_fabrica = 97;
                benefHabilitarConsumModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                benefHabilitarConsumModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                benefHabilitarConsumModel.p_tdca_cd_superficie = 96;
                benefHabilitarConsumModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                benefHabilitarConsumModel.p_potr_cd = dataPieceModel.p_potr_cd;
                benefHabilitarConsumModel.p_apli_nr_obra = application.p_apli_nr_obra;
                benefHabilitarConsumModel.p_apli_nr_linha = application.p_apli_nr_linha;
                benefHabilitarConsumModel.p_apli_ct_entre = application.p_apli_ct_entre;

                var exists = sRQF1Repository.FN_BENEF_HABILITAR_CONSUM_SRQ(benefHabilitarConsumModel, dbConn);

                if (exists)
                {

                    var buscarRotaConsumiveisSRQModel = new BuscarRotaConsumiveisSRQModel();
                    buscarRotaConsumiveisSRQModel.p_empr_cd = dataPieceModel.p_empr_cd;
                    buscarRotaConsumiveisSRQModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                    buscarRotaConsumiveisSRQModel.p_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                    buscarRotaConsumiveisSRQModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                    buscarRotaConsumiveisSRQModel.p_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                    buscarRotaConsumiveisSRQModel.p_potr_cd = dataPieceModel.p_potr_cd;
                    buscarRotaConsumiveisSRQModel.p_apli_nr_obra = application.p_apli_nr_obra;
                    buscarRotaConsumiveisSRQModel.p_apli_nr_linha = application.p_apli_nr_linha;
                    buscarRotaConsumiveisSRQModel.p_apli_ct_entre = application.p_apli_ct_entre;
                    buscarRotaConsumiveisSRQModel.p_condicao = 1;
                    buscarRotaConsumiveisSRQModel.p_opcao_ret = 0;

                    if (!sRQF1Repository.PR_BUSCAR_ROTAXCONSUMIVEIS_SRQ(buscarRotaConsumiveisSRQModel, dbConn))
                    {
                        var message = "Ocorreu um erro ao tentar carregar os consumíveis no SRQ.";
                        throw new BusinessException("GetConsumables -> PR_BUSCAR_ROTAXCONSUMIVEIS_SRQ", TIPO_ERRO.EXCLAMATION, message, buscarRotaConsumiveisSRQModel);
                    }


                    buscarRotaConsumiveisSRQCursorModel = buscarRotaConsumiveisSRQModel.CursorResult;


                    logger.RegistrarInfo("GetConsumables -> PR_BUSCAR_ROTAXCONSUMIVEIS_SRQ", "", buscarRotaConsumiveisSRQCursorModel);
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
                logger.RegistrarExcecao("GetConsumables", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool ReturnTube(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                var retornaTuboLinhaBenefModel = mapper.Map<RetornaTuboLinhaBenefModel>(application);
                retornaTuboLinhaBenefModel.p_empr_cd = dataPieceModel.p_empr_cd;
                retornaTuboLinhaBenefModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                retornaTuboLinhaBenefModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                retornaTuboLinhaBenefModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                retornaTuboLinhaBenefModel.p_potr_cd = dataPieceModel.p_potr_cd;
                retornaTuboLinhaBenefModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                retornaTuboLinhaBenefModel.p_acao = "RETORNAR";

                if (!sRQF1_BeneficiamentosRepository.PR_RETORNO_TUBO_LINHA_BENEF(retornaTuboLinhaBenefModel, dbConn))
                    throw new BusinessException("ReturnTube -> PR_RETORNO_TUBO_LINHA_BENEF", TIPO_ERRO.EXCLAMATION, "Erro ao executar PR_RETORNO_TUBO_LINHA_BENEF", retornaTuboLinhaBenefModel);

                if (retornaTuboLinhaBenefModel.p_ret_cod == -1)
                    throw new BusinessException("ReturnTube -> PR_RETORNO_TUBO_LINHA_BENEF", TIPO_ERRO.EXCLAMATION, retornaTuboLinhaBenefModel.p_ret_msg, retornaTuboLinhaBenefModel);


                logger.RegistrarInfo("ReturnTube -> PR_RETORNO_TUBO_LINHA_BENEF", "", retornaTuboLinhaBenefModel);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("ReturnTube", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool CheckNewInput(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, bool confirmaNovaEntrada, OracleConnection dbConn, ref bool askForConfirmation, ref Error errorMessage)
        {
            try
            {
                var verificaNovaEntradaModel = mapper.Map<VerificaNovaEntradaModel>(application);
                verificaNovaEntradaModel.p_empr_cd = dataPieceModel.p_empr_cd;
                verificaNovaEntradaModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                verificaNovaEntradaModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                verificaNovaEntradaModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                verificaNovaEntradaModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                verificaNovaEntradaModel.p_potr_cd = dataPieceModel.p_potr_cd;

                if (!sRQF1_BeneficiamentosRepository.PR_VERIFICA_NOVA_ENTRADA(verificaNovaEntradaModel, dbConn))
                    throw new BusinessException("CheckNewInput -> PR_VERIFICA_NOVA_ENTRADA", TIPO_ERRO.EXCLAMATION, "Ocorreu um erro interno ao verificar nova entrada na fábrica.", verificaNovaEntradaModel);


                else if (verificaNovaEntradaModel.p_ret_cod == 1 && !confirmaNovaEntrada)
                {
                    askForConfirmation = true;
                    throw new BusinessException("CheckNewInput -> PR_VERIFICA_NOVA_ENTRADA", TIPO_ERRO.EXCLAMATION, verificaNovaEntradaModel.p_ret_msg, verificaNovaEntradaModel);
                }


                logger.RegistrarInfo("CheckNewInput -> PR_VERIFICA_NOVA_ENTRADA", "", verificaNovaEntradaModel);

                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("CheckNewInput", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool CheckTrackingMTE(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref bool askForConfirmationMTE, ref Error errorMessage)
        {
            try
            {
                var verificaPassagemComMTEModel = mapper.Map<VerificaPassagemComMTEModel>(application);
                verificaPassagemComMTEModel.p_empr_cd = dataPieceModel.p_empr_cd;
                verificaPassagemComMTEModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                verificaPassagemComMTEModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                verificaPassagemComMTEModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                verificaPassagemComMTEModel.p_potr_cd = dataPieceModel.p_potr_cd;
                verificaPassagemComMTEModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;

                if (!sRQF1_BeneficiamentosRepository.PR_VERIFICA_PASSAGEM_COM_MTE(verificaPassagemComMTEModel, dbConn))
                    throw new BusinessException("CheckTrackingMTE -> PR_VERIFICA_PASSAGEM_COM_MTE", TIPO_ERRO.EXCLAMATION, "Ocorreu um erro interno ao verificar passagem com MTE no SRQ.", verificaPassagemComMTEModel);

                if (verificaPassagemComMTEModel.p_ret_cod == -1 && !askForConfirmationMTE)
                    throw new BusinessException("CheckTrackingMTE -> PR_VERIFICA_PASSAGEM_COM_MTE", TIPO_ERRO.EXCLAMATION, verificaPassagemComMTEModel.p_ret_msg, verificaPassagemComMTEModel);


                logger.RegistrarInfo("CheckTrackingMTE -> PR_VERIFICA_PASSAGEM_COM_MTE", "", verificaPassagemComMTEModel);


                return true;
            }

            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("CheckTrackingMTE", ex, application, ref errorMessage);

                return false;
            }

        }

        private bool RegisterTracking(BuscarDocPieSRQModel buscarDocPieSRQModel, RecuperarAplicXTuboModel application, List<ManterTuboXAcessSRQModel> accessories, GerarMTEModel gerarMTEModel, RegistrarTuboPulmaoModel registrarTuboPulmaoModel, DadosPadraoTuboModel dataPieceModel, DateTime pDateInput, OracleConnection dbConn, ref bool askConfirmTransfAplic, ref bool askConfirmTransfTuboXAplic, ref RegistrarPassagemModel registrarPassagemModel, ref SituacaoLiberacaoModel situacaoLiberacao, ref Error errorMessage)
        {
            try
            {
                situacaoLiberacao = new SituacaoLiberacaoModel()
                {
                    p_empr_cd = dataPieceModel.p_empr_cd,
                    p_fabr_cd = dataPieceModel.p_fabr_cd,
                    p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica,
                    p_tipr_cd = dataPieceModel.p_tipr_cd,
                    p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie,
                    p_potr_cd = dataPieceModel.p_potr_cd,
                    p_tipo = P_TIPO_ENUM.I,
                    p_tubo_cd_fa = application.p_tubo_cd_fa,
                    p_tubo_dt_aa = application.p_tubo_dt_aa,
                    p_tubo_nr_se = application.p_tubo_nr_se,
                    p_pie_cd = buscarDocPieSRQModel.CursorResult[0].PIE_CD
                };

                if (!sRQF1_BeneficiamentosRepository.PR_DEFINE_SITUACAO_LIBERACAO(situacaoLiberacao, dbConn))
                {
                    var message = "Ocorreu um erro ao definir buscar a situação de liberação.";
                    throw new BusinessException("RegisterTracking -> PR_DEFINE_SITUACAO_LIBERACAO", TIPO_ERRO.EXCLAMATION, message, situacaoLiberacao);
                }

                var buscarUdtSRQModel = mapper.Map<BuscarUdtSRQModel>(application);
                buscarUdtSRQModel.p_opcao_ret = 0;

                if (!sRQF1Repository.PR_BUSCAR_UDT_SRQ(buscarUdtSRQModel, dbConn))
                    throw new BusinessException("RegisterTracking -> PR_BUSCAR_UDT_SRQ", TIPO_ERRO.EXCLAMATION, "Erro ao tentar buscar UDT do SRQ .", buscarUdtSRQModel);

                logger.RegistrarInfo("RegisterTracking -> PR_BUSCAR_UDT_SRQ", "", buscarUdtSRQModel);

                registrarPassagemModel = mapper.Map<RegistrarPassagemModel>(application);
                registrarPassagemModel.p_empr_cd = dataPieceModel.p_empr_cd;
                registrarPassagemModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                registrarPassagemModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                registrarPassagemModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                registrarPassagemModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                registrarPassagemModel.p_potr_cd = dataPieceModel.p_potr_cd;
                registrarPassagemModel.p_tubo_qt_kg = buscarUdtSRQModel.CursorResult?.FirstOrDefault()?.TUBO_QT_KG;
                registrarPassagemModel.p_tubo_qt_mm_co = buscarUdtSRQModel.CursorResult?.FirstOrDefault()?.TUBO_QT_MM_CO;
                registrarPassagemModel.p_status_udt = situacaoLiberacao.p_situacao;
                registrarPassagemModel.p_tipo_acao = P_TIPO_ACAO_ENUM.EN;
                registrarPassagemModel.p_olar_patio = dataPieceModel.p_olar_patio;
                registrarPassagemModel.p_olar_quadra = dataPieceModel.p_olar_quadra;
                registrarPassagemModel.p_olar_lote = dataPieceModel.p_olar_lote;

                if (!sRQF1_BeneficiamentosRepository.REGISTRAR_PASSAGEM_SRQ(registrarPassagemModel, accessories, dbConn, ref errorMessage))
                {
                    if (!string.IsNullOrEmpty(registrarPassagemModel.p_retorno))
                    {
                        var message = registrarPassagemModel.p_retorno;
                        throw new BusinessException("RegisterTracking -> REGISTRAR_PASSAGEM_SRQ", TIPO_ERRO.EXCLAMATION, registrarPassagemModel.p_retorno, registrarPassagemModel);
                    }
                    else
                    {
                        var message = "Ocorreu um erro interno ao tentar registrar a passagem do UDT."; ;
                        throw new BusinessException("RegisterTracking -> REGISTRAR_PASSAGEM_SRQ", TIPO_ERRO.EXCLAMATION, message, registrarPassagemModel);
                    }

                }
                else if (!string.IsNullOrEmpty(registrarPassagemModel.p_retorno))
                    throw new BusinessException("RegisterTracking -> REGISTRAR_PASSAGEM_SRQ", TIPO_ERRO.EXCLAMATION, registrarPassagemModel.p_retorno, registrarPassagemModel);

                logger.RegistrarInfo("RegisterTracking -> REGISTRAR_PASSAGEM_SRQ", "", registrarPassagemModel);




                switch (situacaoLiberacao.p_situacao)
                {
                    case P_STATUS_UDT_ENUM.SAMTE:

                        if (!RegisterMTE(application, gerarMTEModel, situacaoLiberacao, dbConn, ref askConfirmTransfAplic, ref askConfirmTransfTuboXAplic, ref errorMessage)) return false;

                        break;
                    case P_STATUS_UDT_ENUM.SIPUL:

                        if (!RegisterPulmao(dataPieceModel, P_STATUS_UDT_ENUM.SIPUL, application, registrarTuboPulmaoModel, dbConn, ref errorMessage)) return false;

                        break;
                    case P_STATUS_UDT_ENUM.RETAU:

                        var tupleParamRetauModel = new Tuple<RecuperarAplicXTuboModel, SituacaoLiberacaoModel>(application, situacaoLiberacao);
                        if (!RegisterRETAU(tupleParamRetauModel, pDateInput, dbConn, ref errorMessage)) return false;

                        break;
                    case P_STATUS_UDT_ENUM.RJ:

                        if (situacaoLiberacao.p_transfere == "S" && dataPieceModel.p_potr_cd == POTR_CD_ENUM.SAIFB)
                            if (!RegisterMTE(application, gerarMTEModel, situacaoLiberacao, dbConn, ref askConfirmTransfAplic, ref askConfirmTransfTuboXAplic, ref errorMessage)) return false;

                        break;
                    case P_STATUS_UDT_ENUM.CURA:
                        if (!RegisterPulmao(dataPieceModel, P_STATUS_UDT_ENUM.CURA, application, registrarTuboPulmaoModel, dbConn, ref errorMessage)) return false;
                        break;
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
                logger.RegistrarExcecao("RegisterTracking", ex, application, ref errorMessage);

                return false;
            }
        }

        private bool GetAccessoryByFactory(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref BuscaAcessorioXFabricaSRQModel buscaAcessorioXFabricaSRQModel, ref Error errorMessage)
        {
            try
            {

                if (POTR_CD_ENUM.TORQ == dataPieceModel.p_potr_cd.ToUpper())
                {

                    buscaAcessorioXFabricaSRQModel = mapper.Map<BuscaAcessorioXFabricaSRQModel>(application);
                    buscaAcessorioXFabricaSRQModel.p_empr_cd = dataPieceModel.p_empr_cd;
                    buscaAcessorioXFabricaSRQModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                    buscaAcessorioXFabricaSRQModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                    buscaAcessorioXFabricaSRQModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                    buscaAcessorioXFabricaSRQModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                    buscaAcessorioXFabricaSRQModel.p_entre = application.p_apli_ct_entre;
                    buscaAcessorioXFabricaSRQModel.p_obra = application.p_apli_nr_obra;
                    buscaAcessorioXFabricaSRQModel.p_linha = application.p_apli_nr_linha;
                    buscaAcessorioXFabricaSRQModel.p_opcao_ret = 0;

                    //Info para validar a luva
                    if (!sRQF1Repository.PR_BUSCA_ACESSORIOXFABRICA_SRQ(buscaAcessorioXFabricaSRQModel, dbConn))
                        throw new BusinessException("GetAccessoryByFactory -> PR_BUSCA_ACESSORIOXFABRICA_SRQ", TIPO_ERRO.EXCLAMATION, "Erro ao tentar buscar Acessório do SRQ após a validação do tubo.", buscaAcessorioXFabricaSRQModel);

                    logger.RegistrarInfo("GetAccessoryByFactory -> PR_BUSCA_ACESSORIOXFABRICA_SRQ", "", buscaAcessorioXFabricaSRQModel);


                    if (buscaAcessorioXFabricaSRQModel.CursorResult.Count > 0)
                    {
                        var listarAcessoriosDispSRQModel = new ListarAcessoriosDispSRQModel();
                        if (!GetAccessoriesByStation(application, dataPieceModel, dbConn, ref listarAcessoriosDispSRQModel, ref errorMessage))
                            return false;

                        buscaAcessorioXFabricaSRQModel.p_listar_acessorios_disp = listarAcessoriosDispSRQModel;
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
                logger.RegistrarExcecao("GetAccessoryByFactory", ex, application, ref errorMessage);

                return false;
            }
        }

        private bool GetAccessoriesByStation(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref ListarAcessoriosDispSRQModel listarAcessoriosDispSRQModel, ref Error errorMessage)
        {
            try
            {

                listarAcessoriosDispSRQModel = new ListarAcessoriosDispSRQModel();
                listarAcessoriosDispSRQModel.p_empr_cd = dataPieceModel.p_empr_cd;
                listarAcessoriosDispSRQModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                listarAcessoriosDispSRQModel.p_cada_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                listarAcessoriosDispSRQModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                listarAcessoriosDispSRQModel.p_cada_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                listarAcessoriosDispSRQModel.p_potr_cd = dataPieceModel.p_potr_cd;
                listarAcessoriosDispSRQModel.p_codigo_inclusao = dataPieceModel.p_usuario;
                listarAcessoriosDispSRQModel.p_tipo_acao = "ACOPLAR";
                listarAcessoriosDispSRQModel.p_contorno = "N";
                listarAcessoriosDispSRQModel.p_cada_cd_subtipo = "N/A";
                listarAcessoriosDispSRQModel.p_ignorar_posto = "N";
                listarAcessoriosDispSRQModel.p_opcao_ret = 0;
                listarAcessoriosDispSRQModel.p_apli_nr_obra = application.p_apli_nr_obra;
                listarAcessoriosDispSRQModel.p_apli_nr_linha = application.p_apli_nr_linha;
                listarAcessoriosDispSRQModel.p_apli_ct_entre = application.p_apli_ct_entre;


                //Recuperar Acessorio
                if (!sRQF1_BeneficiamentosRepository.PR_LISTA_ACESSORIOS_DISP(listarAcessoriosDispSRQModel, dbConn))
                    throw new BusinessException("GetAccessoriesByStation -> PR_LISTA_ACESSORIOS_DISP", TIPO_ERRO.EXCLAMATION, "Erro ao tentar buscar Acessórios do SRQ.", listarAcessoriosDispSRQModel);


                logger.RegistrarInfo("GetAccessoriesByStation -> PR_LISTA_ACESSORIOS_DISP", "", listarAcessoriosDispSRQModel);

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("GetAccessoriesByStation", ex, application, ref errorMessage);

                return false;
            }
        }

        private BuscarDocPieSRQModel GetPIE(RecuperarAplicXTuboModel application, DadosPadraoTuboModel dataPieceModel, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                var buscarDocPieSRQModel = mapper.Map<BuscarDocPieSRQModel>(application);
                buscarDocPieSRQModel.p_empr_cd = dataPieceModel.p_empr_cd;
                buscarDocPieSRQModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                buscarDocPieSRQModel.p_tipr_cd = dataPieceModel.p_tipr_cd;
                buscarDocPieSRQModel.p_lopr_cd = "";


                if (!sRQF1_BeneficiamentosRepository.PR_BUSCAR_DOC_PIE_SRQ(buscarDocPieSRQModel, dbConn) ||
                    buscarDocPieSRQModel.CursorResult == null || buscarDocPieSRQModel.CursorResult.Count == 0)
                {
                    var message = "Ocorreu um erro ao tentar buscar o PIE no SRQ.";
                    throw new BusinessException("GetPIE -> PR_BUSCAR_DOC_PIE_SRQ", TIPO_ERRO.EXCLAMATION, message, buscarDocPieSRQModel);
                }


                if (buscarDocPieSRQModel.CursorResult == null || buscarDocPieSRQModel.CursorResult.Count == 0)
                {
                    var message = "Não existe PIE para essa aplicação.";
                    throw new BusinessException("GetPIE -> PR_BUSCAR_DOC_PIE_SRQ", TIPO_ERRO.EXCLAMATION, message, buscarDocPieSRQModel);
                }


                logger.RegistrarInfo("GetPIE -> PR_BUSCAR_DOC_PIE_SRQ", "", buscarDocPieSRQModel);

                return buscarDocPieSRQModel;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return null;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("GetPIE", ex, application, ref errorMessage);

                return null;
            }

        }

        private bool RegisterMTE(RecuperarAplicXTuboModel application, GerarMTEModel gerarMTEModel, SituacaoLiberacaoModel situacaoLiberacao, OracleConnection dbConn, ref bool askConfirmTransfAplic, ref bool askConfirmTransfTuboXAplic, ref Error errorMessage)
        {
            try
            {
                if (gerarMTEModel != null && gerarMTEModel.p_mtew_cd != null)
                {
                    var tuple = new Tuple<GerarMTEModel, RecuperarAplicXTuboModel, SituacaoLiberacaoModel>(gerarMTEModel, application, situacaoLiberacao);
                    gerarMTEModel = mapper.Map<GerarMTEModel>(tuple);

                    var transfere = situacaoLiberacao.p_transfere == "S" ? true : false;
                    if (!RegisterMTE(gerarMTEModel, transfere, dbConn, ref askConfirmTransfAplic, ref askConfirmTransfTuboXAplic, ref errorMessage)) return false;
                }
                else
                {
                    var message = "Necessário gerar MTE";
                    throw new BusinessException("GerarMTE -> PR_DEFINE_SITUACAO_LIBERACAO", TIPO_ERRO.INFORMATION, message, situacaoLiberacao);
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
                logger.RegistrarExcecao("GerarMTE", ex, gerarMTEModel, ref errorMessage);

                return false;
            }
        }

        private bool RegisterMTE(GerarMTEModel model, bool tranfere, OracleConnection dbConn, ref bool askConfirmTransfAplic, ref bool askConfirmTransfTuboXAplic, ref Error errorMessage)
        {
            try
            {
                if (tranfere)
                {
                    var verificaTransAplic = mapper.Map<VerificarTransfAplicSRQModel>(model);
                    verificaTransAplic.p_retorno = 0;
                    verificaTransAplic.p_divergencia = "";

                    if (!sRQF1Repository.PR_VERIFICAR_TRANSF_APLIC(verificaTransAplic, dbConn))
                    {
                        var message = "Ocorreu um erro ao verificar a transferência de aplicação.";
                        throw new BusinessException("RegisterMTE -> PR_VERIFICAR_TRANSF_APLIC", TIPO_ERRO.EXCLAMATION, message, verificaTransAplic);
                    }

                    if (verificaTransAplic.p_retorno > 1 && !askConfirmTransfAplic)
                    {
                        askConfirmTransfAplic = true;
                        var message = verificaTransAplic.p_divergencia + ". Deseja continuar ?";
                        throw new BusinessException("RegisterMTE -> PR_VERIFICAR_TRANSF_APLIC", TIPO_ERRO.QUESTION, message, verificaTransAplic);
                    }


                    var verificaTransTuboXAplic = mapper.Map<VerificarTransfTuboXAplicSRQModel>(model);
                    verificaTransTuboXAplic.p_retorno = 0;
                    verificaTransTuboXAplic.p_divergencia = "";
                    verificaTransTuboXAplic.p_tubo_qt_kg = 0;
                    verificaTransTuboXAplic.p_tubo_qt_mm_co = 0;

                    if (!sRQF1Repository.PR_VERIFICAR_TRANSF_TUBOXAPLIC(verificaTransTuboXAplic, dbConn))
                    {
                        var message = "Ocorreu um erro ao verificar a transferência de tubo X aplicação.";
                        throw new BusinessException("RegisterMTE -> PR_VERIFICAR_TRANSF_TUBOXAPLIC", TIPO_ERRO.EXCLAMATION, message, verificaTransTuboXAplic);
                    }

                    if (verificaTransTuboXAplic.p_retorno > 1 && !askConfirmTransfTuboXAplic)
                    {
                        askConfirmTransfTuboXAplic = true;
                        var message = verificaTransTuboXAplic.p_divergencia + ". Deseja continuar ?";
                        throw new BusinessException("RegisterMTE -> PR_VERIFICAR_TRANSF_APLIC", TIPO_ERRO.QUESTION, message, verificaTransTuboXAplic);
                    }
                }

                if (!sRQF1_BeneficiamentosRepository.PR_GERAR_MTE(model, dbConn))
                {
                    var message = "Ocorreu um erro ao gerar MTE.";
                    throw new BusinessException("RegisterMTE -> PR_GERAR_MTE", TIPO_ERRO.EXCLAMATION, message, model);
                }

                logger.RegistrarInfo("RegisterMTE -> PR_GERAR_MTE", "", model);


                var aprovarDefeitosModel = mapper.Map<AprovarDefeitosModel>(model);
                aprovarDefeitosModel.p_ret_cod = 0;

                if (!sRQF1_BeneficiamentosRepository.PR_APROVA_DEFEITOS_D_S(aprovarDefeitosModel, dbConn))
                {
                    var message = "Ocorreu um erro ao aprovar defeito.";
                    throw new BusinessException("RegisterMTE -> PR_APROVA_DEFEITOS_D_S", TIPO_ERRO.EXCLAMATION, message, aprovarDefeitosModel);
                }

                logger.RegistrarInfo("RegisterMTE -> PR_APROVA_DEFEITOS_D_S", "", aprovarDefeitosModel);

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("RegisterMTE", ex, model, ref errorMessage);

                return false;
            }
        }

        private bool RegisterPulmao(DadosPadraoTuboModel dataPieceModel, string pSituation, RecuperarAplicXTuboModel application, RegistrarTuboPulmaoModel model, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {

                var existePulmaoModel = mapper.Map<ExistePulmaoModel>(application);
                existePulmaoModel.p_empr_cd = dataPieceModel.p_empr_cd;
                existePulmaoModel.p_fabr_cd = dataPieceModel.p_fabr_cd;

                if (!sRQF1_BeneficiamentosRepository.PR_EXISTE_PULMAO(existePulmaoModel, dbConn))
                {
                    var message = "Ocorreu um erro ao verificar se o tubo já esta no pulmao.";
                    throw new BusinessException("RegisterPulmao -> PR_EXISTE_PULMAO", TIPO_ERRO.EXCLAMATION, message, existePulmaoModel);
                }

                if (existePulmaoModel.p_ret_cod == 0)
                {
                    if (model == null || model.p_pulm_cd == null)
                    {
                        var message = "Necessário registrar tubo no Pulmão";
                        throw new BusinessException("RegisterPulmao -> PR_REGISTRAR_TUBO_PULMAO", TIPO_ERRO.INFORMATION, message, existePulmaoModel);
                    }

                    model.p_empr_cd = dataPieceModel.p_empr_cd;
                    model.p_fabr_cd = dataPieceModel.p_fabr_cd;
                    model.p_tubo_cd_fa = application.p_tubo_cd_fa;
                    model.p_tubo_dt_aa = application.p_tubo_dt_aa;
                    model.p_tubo_nr_se = application.p_tubo_nr_se;
                    model.p_cada_pendencia = pSituation == P_STATUS_UDT_ENUM.CURA ? P_TIPO_PULMAO_ENUM.S : P_TIPO_PULMAO_ENUM.D;

                    if (!sRQF1_BeneficiamentosRepository.PR_REGISTRAR_TUBO_PULMAO(model, dbConn))
                    {
                        var message = "Ocorreu um erro ao registrar o tubo no pulmao.";
                        throw new BusinessException("RegisterPulmao -> PR_REGISTRAR_TUBO_PULMAO", TIPO_ERRO.EXCLAMATION, message, model);
                    }
                }

                logger.RegistrarInfo("RegisterPulmao -> PR_REGISTRAR_TUBO_PULMAO", "", model);

                var gerarDadosEtiqSRQModel = mapper.Map<GerarDadosEtiquetaSRQModel>(application);
                gerarDadosEtiqSRQModel.p_etiq = 100;
                gerarDadosEtiqSRQModel.p_tire_tp_rev = dataPieceModel.p_cada_cd_tp_fabrica;
                gerarDadosEtiqSRQModel.p_tire_cd = dataPieceModel.p_tipr_cd;

                if (!sRQF1Repository.PR_GERAR_DADOS_ETIQUETA_SRQ(gerarDadosEtiqSRQModel, dbConn))
                {
                    var message = "Ocorreu um erro ao gerar dados de etiqueta.";
                    throw new BusinessException("RegisterPulmao -> PR_GERAR_DADOS_ETIQUETA_SRQ", TIPO_ERRO.EXCLAMATION, message, gerarDadosEtiqSRQModel);
                }

                logger.RegistrarInfo("RegisterPulmao -> PR_GERAR_DADOS_ETIQUETA_SRQ", "", gerarDadosEtiqSRQModel);

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("RegisterPulmao", ex, model, ref errorMessage);

                return false;
            }
        }

        private bool RegisterRETAU(Tuple<RecuperarAplicXTuboModel, SituacaoLiberacaoModel> tuple, DateTime dateInput, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                var model = mapper.Map<VerificaParamRetauModel>(tuple);
                model.p_data_compara = dateInput.ToString("dd/MM/yyyy");

                if (!sRQF1_BeneficiamentosRepository.PR_VERIFICA_PARAM_RETAU_SRQ(model, dbConn))
                    throw new BusinessException("RegisterRETAU -> PR_VERIFICA_PARAM_RETAU_SRQ", TIPO_ERRO.EXCLAMATION, "Erro na verificação de retorno da UDT.", model);

                if (model.p_ret_cod <= 0 || model.p_ret_cod == null)
                {
                    var message = String.IsNullOrEmpty(model.p_ret_msg) ? "Erro na verificação de retorno da UDT." : model.p_ret_msg;
                    throw new BusinessException("RegisterRETAU -> PR_VERIFICA_PARAM_RETAU_SRQ", TIPO_ERRO.EXCLAMATION, message, model);
                }

                logger.RegistrarInfo("RegisterRETAU -> PR_VERIFICA_PARAM_RETAU_SRQ", "", model);

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                logger.RegistrarExcecao("RegisterRETAU", ex, tuple, ref errorMessage);

                return false;
            }
        }

        private bool CheckPulmao(DadosPadraoTuboModel dataPieceModel, RecuperarAplicXTuboModel application, OracleConnection dbConn, ref bool askConfirmPulmaoD, ref bool askConfirmPulmaoG, ref Error errorMessage)
        {
            try
            {

                var existePulmaoModel = mapper.Map<ExistePulmaoModel>(application);
                existePulmaoModel.p_empr_cd = dataPieceModel.p_empr_cd;
                existePulmaoModel.p_fabr_cd = dataPieceModel.p_fabr_cd;
                existePulmaoModel.p_tipo = P_TIPO_PULMAO_ENUM.D;

                if (!sRQF1_BeneficiamentosRepository.PR_EXISTE_PULMAO(existePulmaoModel, dbConn))
                {
                    var message = "Ocorreu um erro ao verificar se o tubo já esta no pulmao.";
                    throw new BusinessException("RegisterPulmao -> PR_EXISTE_PULMAO", TIPO_ERRO.EXCLAMATION, message, existePulmaoModel);
                }

                if (existePulmaoModel.p_ret_cod > 0 && !askConfirmPulmaoD)
                {
                    askConfirmPulmaoD = true;
                    var message = existePulmaoModel.p_ret_msg + ". Deseja continuar ?";
                    throw new BusinessException("RegisterMTE -> PR_EXISTE_PULMAO", TIPO_ERRO.QUESTION, message, existePulmaoModel);
                }
                else
                {
                    existePulmaoModel.p_tipo = P_TIPO_PULMAO_ENUM.G;

                    if (!sRQF1_BeneficiamentosRepository.PR_EXISTE_PULMAO(existePulmaoModel, dbConn))
                    {
                        var message = "Ocorreu um erro ao verificar se o tubo já esta no pulmao.";
                        throw new BusinessException("RegisterPulmao -> PR_EXISTE_PULMAO", TIPO_ERRO.EXCLAMATION, message, existePulmaoModel);
                    }


                    if (existePulmaoModel.p_ret_cod > 0 && !askConfirmPulmaoG)
                    {
                        askConfirmPulmaoG = true;
                        var message = existePulmaoModel.p_ret_msg + ". Deseja continuar ?";
                        throw new BusinessException("RegisterMTE -> PR_EXISTE_PULMAO", TIPO_ERRO.QUESTION, message, existePulmaoModel);
                    }

                    if (existePulmaoModel.p_ret_cod > 0)
                    {
                        var aprovarTuboPulmaoModel = new AprovarTuboPulmaoModel
                        {
                            p_empr_cd = existePulmaoModel.p_empr_cd,
                            p_fabr_cd = existePulmaoModel.p_fabr_cd,
                            p_tubo_cd_fa = existePulmaoModel.p_tubo_cd_fa,
                            p_tubo_dt_aa = (int)existePulmaoModel.p_tubo_dt_aa,
                            p_tubo_nr_se = (int)existePulmaoModel.p_tubo_nr_se
                        };

                        if (!sRQF1_ControlarTubosPulmaoRepository.PR_APROVAR_TUBO_PULMAO(aprovarTuboPulmaoModel, dbConn))
                        {
                            var message = "Ocorreu um erro ao aprovar o tubo no pulmao.";
                            throw new BusinessException("RegisterPulmao -> PR_APROVAR_TUBO_PULMAO", TIPO_ERRO.EXCLAMATION, message, aprovarTuboPulmaoModel);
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
                logger.RegistrarExcecao("RegisterPulmao", ex, application, ref errorMessage);

                return false;
            }
        }

        private bool RegisterNotes(DadosPadraoTuboModel dataPieceModel, RecuperarAplicXTuboModel application, List<RegistrarObsModel> pNotes, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                foreach (var note in pNotes)
                {
                    var manterObsUdtPostoModel = mapper.Map<ManterObsUdtPostoModel>(application);
                    manterObsUdtPostoModel.P_EMPR_CD = dataPieceModel.p_empr_cd;
                    manterObsUdtPostoModel.P_FABR_CD = dataPieceModel.p_fabr_cd;
                    manterObsUdtPostoModel.P_CADA_CD_TP_FABRICA = dataPieceModel.p_cada_cd_tp_fabrica;
                    manterObsUdtPostoModel.P_TIPR_CD = dataPieceModel.p_tipr_cd;
                    manterObsUdtPostoModel.P_CADA_CD_SUPERFICIE = dataPieceModel.p_cada_cd_superficie;
                    manterObsUdtPostoModel.P_OBSU_OBSERVACAO = note.P_OBSU_OBSERVACAO;
                    manterObsUdtPostoModel.P_POTR_CD = note.P_POTR_CD;
                    manterObsUdtPostoModel.P_OPCAO = "I";

                    if (!sRQF1_BeneficiamentosRepository.PR_MANTER_OBS_UDT_POSTO(manterObsUdtPostoModel, dbConn))
                    {
                        var message = "Ocorreu um erro ao registrar a observação.";
                        throw new BusinessException("RegisterNotes -> PR_MANTER_OBS_UDT_POSTO", TIPO_ERRO.EXCLAMATION, message, manterObsUdtPostoModel);
                    }

                    ManterObsUdtPostoDestinoModel manterObsUdtPostoDestinoModel = new()
                    {
                        P_OBSU_SEQ = manterObsUdtPostoModel.P_OBSU_SEQ,
                        P_POTR_CD_DESTINO = note.P_POTR_CD_DESTINO,
                        P_OPCAO = "I"
                    };

                    if (!sRQF1_BeneficiamentosRepository.PR_MANTER_OBS_POSTO_DESTINO(manterObsUdtPostoDestinoModel, dbConn))
                    {
                        var message = "Ocorreu um erro ao registrar a observação para o posto destino.";
                        throw new BusinessException("RegisterNotes -> PR_MANTER_OBS_POSTO_DESTINO", TIPO_ERRO.EXCLAMATION, message, manterObsUdtPostoDestinoModel);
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
                logger.RegistrarExcecao("RegisterNotes", ex, pNotes, ref errorMessage);

                return false;
            }
        }

        private bool RegisterConsumables(DadosPadraoTuboModel dataPieceModel, RecuperarAplicXTuboModel application, List<RegistrarConsumivelModel> pConsumables, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                foreach (var consumable in pConsumables)
                {
                    var manterBeneTuboConsum = mapper.Map<ManterBeneTuboConsumSRQModel>(application);
                    manterBeneTuboConsum.p_empr_cd = dataPieceModel.p_empr_cd;
                    manterBeneTuboConsum.p_fabr_cd = dataPieceModel.p_fabr_cd;
                    manterBeneTuboConsum.p_cd_tp_fabrica = dataPieceModel.p_cada_cd_tp_fabrica;
                    manterBeneTuboConsum.p_tipr_cd = dataPieceModel.p_tipr_cd;
                    manterBeneTuboConsum.p_cd_superficie = dataPieceModel.p_cada_cd_superficie;
                    manterBeneTuboConsum.p_lpco_obs = "";
                    manterBeneTuboConsum.p_potr_cd = dataPieceModel.p_potr_cd;
                    manterBeneTuboConsum.p_acao = "I";
                    manterBeneTuboConsum.p_cada_cd_tp_consumivel = consumable.p_cada_cd_tp_consumivel;
                    manterBeneTuboConsum.p_cada_cd_fornec_consumivel = consumable.p_cada_cd_fornec_consumivel;
                    manterBeneTuboConsum.p_cod_material = consumable.p_cod_material;
                    manterBeneTuboConsum.p_lpco_lote_material = consumable.p_lpco_lote_material;
                    manterBeneTuboConsum.p_lpco_qtde = consumable.p_lpco_qtde;
                    manterBeneTuboConsum.p_tume_cd = consumable.p_tume_cd;






                    if (!sRQF1_BeneficiamentosRepository.PR_MANTER_BENE_TUBO_CONSUM_SRQ(manterBeneTuboConsum, dbConn))
                    {
                        var message = "Ocorreu um erro ao registrar o consumível.";
                        throw new BusinessException("RegisterConsumables -> PR_MANTER_BENE_TUBO_CONSUM_SRQ", TIPO_ERRO.EXCLAMATION, message, manterBeneTuboConsum);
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
                logger.RegistrarExcecao("RegisterConsumables", ex, pConsumables, ref errorMessage);

                return false;
            }
        }

    }
}

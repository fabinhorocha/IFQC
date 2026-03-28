using AutoMapper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Drawing;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Core.SRQ.Domain.Models.Exceptions;
using Tenaris.Confab.Core.SRQ.Domain.Services.Utils;

namespace Tenaris.Confab.Core.SRQ.Domain.Services
{
    public class SRQF1Service : ISRQF1Service
    {
        private readonly ISRQF1Repository sRQF1Repository;
        private readonly IConfiguration configuration;
        private readonly IMapper mapper;
        private readonly ILogService logger;


        public SRQF1Service(ISRQF1Repository sRQF1Repository, IConfiguration configuration, IMapper mapper, ILogService logger)
        {
            this.configuration = configuration;
            this.mapper = mapper;
            this.logger = logger;
            this.sRQF1Repository = sRQF1Repository;
        }

        public RecuperarTuboConfabModel? GetPieceURC(string urcPiece, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    RecuperarTuboConfabModel recuperarTuboConfabModel = new RecuperarTuboConfabModel() { P_URC_VALIDAR = urcPiece };
                    if (!sRQF1Repository.PR_VALIDAR_URC_SRQ(recuperarTuboConfabModel, dbConn))
                        throw new BusinessException("GetPieceURC -> PR_VALIDAR_URC_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar o número de peça confab", recuperarTuboConfabModel);

                    logger.RegistrarInfo("GetPieceURC -> PR_VALIDAR_URC_SRQ", "", recuperarTuboConfabModel);

                    return recuperarTuboConfabModel;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetPieceURC", ex, new { urcPiece }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public RecuperarDadosInstrumentoModel? GetTool(string code, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    RecuperarDadosInstrumentoModel recuperarDadosInstrumentoModel = new RecuperarDadosInstrumentoModel() { p_cd_instrum = code, p_empr_cd = P_EMPR_CD_ENUM.COIN };

                    if (!GetTool(recuperarDadosInstrumentoModel, dbConn, ref errorMessage)) return null;

                    return recuperarDadosInstrumentoModel;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetTool", ex, new { code }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public bool GetTool(RecuperarDadosInstrumentoModel recuperarDadosInstrumentoModel, OracleConnection dbConn, ref Error errorMessage)
        {
            try
            {
                if (!sRQF1Repository.PR_RECUPERAR_DADOS_INSTRUMENTO(recuperarDadosInstrumentoModel, dbConn))
                    throw new BusinessException("GetTool -> PR_RECUPERAR_DADOS_INSTRUMENTO", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar o instrumento", recuperarDadosInstrumentoModel);

                DateTime? dateCalib = recuperarDadosInstrumentoModel.p_dt_prox_calib == null ? null : Convert.ToDateTime(recuperarDadosInstrumentoModel.p_dt_prox_calib);
                DateTime dateActual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);

                if (dateCalib == null || dateCalib < dateActual)
                {
                    var message = $"Instrumento  {recuperarDadosInstrumentoModel.p_cd_instrum} - {recuperarDadosInstrumentoModel.p_descr_instrum} com data de aferição vencida.";
                    throw new BusinessException("GetTool -> PR_RECUPERAR_DADOS_INSTRUMENTO", TIPO_ERRO.EXCLAMATION, message, recuperarDadosInstrumentoModel);
                }

                logger.RegistrarInfo("GetTool -> PR_RECUPERAR_DADOS_INSTRUMENTO", "", recuperarDadosInstrumentoModel);

                return true;
            }
            catch (BusinessException be)
            {
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                return false;
            }
            catch (Exception ex)
            {

                logger.RegistrarExcecao("GetTool", ex, recuperarDadosInstrumentoModel, ref errorMessage);
                return false;
            }
        }

        public AplicacaoDadosModel? GetApplicationData(string pApplication, string pPlant, string pPlantType, string pProductType, string pSuperficie, string pPieceName, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    string[] orderParts = Util.GetOrderParts(pApplication);
                    string[] pieceParts = Util.GetPieceParts(pPieceName);

                    var buscarAplicacaoNovaModel = new BuscarAplicacaoNovaModel { P_NR_OBRA = orderParts[0], P_NR_LINHA = orderParts[1], P_CT_ENTRE = orderParts[2], P_OPCAO_RET = 0 };

                    if (!this.sRQF1Repository.PR_BUSCAR_APLICACAO_NOVA(buscarAplicacaoNovaModel, dbConn))
                        throw new BusinessException("GetApplicationData -> PR_BUSCAR_APLICACAO_NOVA", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados da aplicação", buscarAplicacaoNovaModel);

                    logger.RegistrarInfo("GetApplicationData -> PR_BUSCAR_APLICACAO_NOVA", "", buscarAplicacaoNovaModel);

                    var recuperarDadosBeneSRQModel = new RecuperarDadosBeneSRQModel
                    {
                        p_apli_nr_obra = buscarAplicacaoNovaModel.P_NR_OBRA,
                        p_apli_nr_linha = buscarAplicacaoNovaModel.P_NR_LINHA,
                        p_apli_ct_entre = buscarAplicacaoNovaModel.P_CT_ENTRE,
                        p_tubo_dt_aa = Convert.ToInt32(pieceParts[0]),
                        p_tubo_cd_fa = pieceParts[1],
                        p_tubo_nr_se = Convert.ToInt32(pieceParts[2]),
                        p_empr_cd = P_EMPR_CD_ENUM.COIN,
                        p_fabr_cd = pPlant,
                        p_cada_cd_tp_fabrica = pPlantType,
                        p_tipr_cd = pProductType,
                        p_cada_cd_superficie = pSuperficie
                    };

                    if (!this.sRQF1Repository.PR_RECUPERAR_DADOS_BENE_SRQ(recuperarDadosBeneSRQModel, dbConn))
                        throw new BusinessException("GetApplicationData -> PR_RECUPERAR_DADOS_BENE_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados do beneficiamento", recuperarDadosBeneSRQModel);

                    logger.RegistrarInfo("GetApplicationData -> PR_RECUPERAR_DADOS_BENE_SRQ", "", recuperarDadosBeneSRQModel);

                    var recuperarAplicTuboSrqModel = this.mapper.Map<RecuperarAplicTuboSrqModel>(recuperarDadosBeneSRQModel);
                    if (!this.sRQF1Repository.PR_RECUPERAR_APLIC_TUBO_SRQ(recuperarAplicTuboSrqModel, dbConn))
                        throw new BusinessException("GetApplicationData -> PR_RECUPERAR_DADOS_BENE_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados da aplicação x tubo", recuperarAplicTuboSrqModel);

                    logger.RegistrarInfo("GetApplicationData -> PR_RECUPERAR_APLIC_TUBO_SRQ", "", recuperarAplicTuboSrqModel);


                    var buscarTotaisBeneSrqModel = this.mapper.Map<BuscarTotaisBeneSrqModel>(recuperarDadosBeneSRQModel);
                    if (!this.sRQF1Repository.PR_BUSCAR_TOTAIS_BENE_SRQ(buscarTotaisBeneSrqModel, dbConn))
                        throw new BusinessException("GetApplicationData -> PR_BUSCAR_TOTAIS_BENE_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os totais de beneficiamento", recuperarAplicTuboSrqModel);

                    logger.RegistrarInfo("GetApplicationData -> PR_BUSCAR_TOTAIS_BENE_SRQ", "", buscarTotaisBeneSrqModel);

                    var aplicacaoDadosModel = new AplicacaoDadosModel
                    {
                        p_obra = recuperarDadosBeneSRQModel.p_apli_nr_obra,
                        p_linha = recuperarDadosBeneSRQModel.p_apli_nr_linha,
                        p_entre = recuperarDadosBeneSRQModel.p_apli_ct_entre,
                        p_comprimento_nom = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].APLI_QT_CO_NOM_TB : null,
                        p_diametro = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].APLI_QT_POL_DIAM : null,
                        p_unid_diametro = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].TUME_CD1_DIAM : "",
                        p_espessura = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].APLI_QT_POL_ESPES : null,
                        p_unid_espessura = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].TUME_CD2_ESPES : "",
                        p_norma = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].NCTU_CD : "",
                        p_grau = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].GCTU_CD : "",
                        p_cliente = buscarAplicacaoNovaModel.CursorResult.Count > 0 ? buscarAplicacaoNovaModel.CursorResult[0].CLI_RAZAO_SOCIAL : "",
                        p_patio = recuperarDadosBeneSRQModel.p_patio,
                        p_quadra = recuperarDadosBeneSRQModel.p_quadra,
                        p_lote = recuperarDadosBeneSRQModel.p_lote,
                        p_corrida = recuperarDadosBeneSRQModel.p_corr_cd,
                        p_total_peso = buscarTotaisBeneSrqModel.CursorResult.Count > 0 ? buscarTotaisBeneSrqModel.CursorResult[0].PESO : null,
                        p_total_comprimento = buscarTotaisBeneSrqModel.CursorResult.Count > 0 ? buscarTotaisBeneSrqModel.CursorResult[0].COMP : null,
                        p_total_pecas = buscarTotaisBeneSrqModel.CursorResult.Count > 0 ? buscarTotaisBeneSrqModel.CursorResult[0].PCS : null,
                        p_peso_teorico = buscarTotaisBeneSrqModel.CursorResult.Count > 0 ? buscarTotaisBeneSrqModel.CursorResult[0].PESO_TEOR : null,
                        p_tol_max_comprimento = buscarTotaisBeneSrqModel.CursorResult.Count > 0 ? buscarTotaisBeneSrqModel.CursorResult[0].APLI_TA_TOL_MAX_CO : null

                    };

                    return aplicacaoDadosModel;

                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetApplicationData", ex, new { pApplication, pPlant, pPlantType, pProductType, pSuperficie, pPieceName }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarTuboConsultaSRQCursorModel> GetPipes(string pOrderNumber, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    string[] orderParts = Util.GetOrderParts(pOrderNumber);

                    BuscarTuboConsultaSRQModel buscarTuboConsultaSRQModel = new BuscarTuboConsultaSRQModel
                    {
                        P_OBRA = orderParts[0],
                        P_LINHA = orderParts[1],
                        P_ENTRE = orderParts[2],
                        P_OPCAO_RET = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_TUBO_CONSULTA_SRQ(buscarTuboConsultaSRQModel, dbConn))
                        throw new BusinessException("GePipes -> PR_BUSCAR_TUBO_CONSULTA_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os tubos", buscarTuboConsultaSRQModel);


                    logger.RegistrarInfo("GePipes -> PR_BUSCAR_TUBO_CONSULTA_SRQ", "", buscarTuboConsultaSRQModel);

                    return buscarTuboConsultaSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GePipes", ex, new { pOrderNumber }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<CadastroSRQModel> GetCadastro(int id, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    return sRQF1Repository.TB_BUSCAR_CADASTRO(id, dbConn);
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetCadastro -> TB_BUSCAR_CADASTRO", ex, new { id }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public RecuperarDadosBeneSRQModel GetDataBene(string pApplication, string pPlant, string pProductType, string pThread, string pSuperficie, string pPieceName, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    string[] orderParts = Util.GetOrderParts(pApplication);
                    string[] pieceParts = Util.GetPieceParts(pPieceName);

                    var buscarAplicacaoNovaModel = new BuscarAplicacaoNovaModel { P_NR_OBRA = orderParts[0], P_NR_LINHA = orderParts[1], P_CT_ENTRE = orderParts[2], P_OPCAO_RET = 0 };

                    if (!this.sRQF1Repository.PR_BUSCAR_APLICACAO_NOVA(buscarAplicacaoNovaModel, dbConn))
                        throw new BusinessException("GetDataBene -> PR_BUSCAR_APLICACAO_NOVA", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados da aplicação", buscarAplicacaoNovaModel);

                    logger.RegistrarInfo("GetDataBene -> PR_BUSCAR_APLICACAO_NOVA", "", buscarAplicacaoNovaModel);

                    var recuperarDadosBeneSRQModel = new RecuperarDadosBeneSRQModel
                    {
                        p_apli_nr_obra = buscarAplicacaoNovaModel.P_NR_OBRA,
                        p_apli_nr_linha = buscarAplicacaoNovaModel.P_NR_LINHA,
                        p_apli_ct_entre = buscarAplicacaoNovaModel.P_CT_ENTRE,
                        p_tubo_dt_aa = Convert.ToInt32(pieceParts[0]),
                        p_tubo_cd_fa = pieceParts[1],
                        p_tubo_nr_se = Convert.ToInt32(pieceParts[2]),
                        p_empr_cd = P_EMPR_CD_ENUM.COIN,
                        p_fabr_cd = pPlant,
                        p_cada_cd_tp_fabrica = pProductType,
                        p_tipr_cd = pThread,
                        p_cada_cd_superficie = pSuperficie
                    };

                    if (!this.sRQF1Repository.PR_RECUPERAR_DADOS_BENE_SRQ(recuperarDadosBeneSRQModel, dbConn))
                        throw new BusinessException("GetDataBene -> PR_RECUPERAR_DADOS_BENE_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados do beneficiamento", recuperarDadosBeneSRQModel);

                    logger.RegistrarInfo("GetDataBene -> PR_RECUPERAR_DADOS_BENE_SRQ", "", recuperarDadosBeneSRQModel);



                    return recuperarDadosBeneSRQModel;

                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetDataBene", ex, new { pApplication, pPlant, pProductType, pThread, pSuperficie, pPieceName }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }


        public List<BuscarWorkflowMTESRQCursorModel> GetWorkflowMTE(int idUser, string typeMTE, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarWorkflowMTESRQModel buscarWorkflowMTESRQModel = new BuscarWorkflowMTESRQModel
                    {
                        p_tdca_cd = 73,
                        p_cada_cd = typeMTE,
                        p_opcao_ret = 0,
                        p_codigo = idUser,
                        p_mtnw_seq = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_WORKFLOW_MTE(buscarWorkflowMTESRQModel, dbConn))
                        throw new BusinessException("GetWorkflowMTE -> PR_BUSCAR_WORKFLOW_MTE", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os workflows", buscarWorkflowMTESRQModel);


                    logger.RegistrarInfo("GetWorkflowMTE -> PR_BUSCAR_WORKFLOW_MTE", "", buscarWorkflowMTESRQModel);

                    return buscarWorkflowMTESRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetWorkflowMTE", ex, new { idUser, typeMTE }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarPulmaoF1SRQCursorModel> GetPulmao(string idPlant, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarPulmaoF1SRQModel buscarPulmaoF1SRQModel = new BuscarPulmaoF1SRQModel
                    {
                        p_empr_cd = P_EMPR_CD_ENUM.COIN,
                        p_fabr_cd = idPlant,
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_PULMAO_F1(buscarPulmaoF1SRQModel, dbConn))
                        throw new BusinessException("GetPulmao -> PR_BUSCAR_PULMAO_F1", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os pulmões", buscarPulmaoF1SRQModel);


                    logger.RegistrarInfo("GetPulmao -> PR_BUSCAR_PULMAO_F1", "", buscarPulmaoF1SRQModel);

                    return buscarPulmaoF1SRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetPulmao", ex, new { idPlant }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarPatioSRQCursorModel> GetPatio(ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarPatioSRQModel buscarPatioSRQModel = new BuscarPatioSRQModel
                    {
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_INFO_PATIO(buscarPatioSRQModel, dbConn))
                        throw new BusinessException("GetPatio -> PR_BUSCAR_INFO_PATIO", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os patios", buscarPatioSRQModel);


                    logger.RegistrarInfo("GetPatio -> PR_BUSCAR_INFO_PATIO", "", buscarPatioSRQModel);

                    return buscarPatioSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetPatio", ex, null, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarQuadraSRQCursorModel> GetQuadra(string courtyard, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarQuadraSRQModel buscarQuadraSRQModel = new BuscarQuadraSRQModel
                    {
                        p_patio = courtyard,
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_INFO_QUADRA(buscarQuadraSRQModel, dbConn))
                        throw new BusinessException("GetQuadra -> PR_BUSCAR_INFO_QUADRA", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar as quadras", buscarQuadraSRQModel);


                    logger.RegistrarInfo("GetQuadra -> PR_BUSCAR_INFO_QUADRA", "", buscarQuadraSRQModel);

                    return buscarQuadraSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetQuadra", ex, new { courtyard }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }
    
        public List<BuscarLoteSRQCursorModel> GetLote(string courtyard, int court, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarLoteSRQModel buscarLoteSRQModel = new BuscarLoteSRQModel
                    {
                        p_patio = courtyard,
                        p_quadra = court,
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_INFO_LOTE(buscarLoteSRQModel, dbConn))
                        throw new BusinessException("GetLote -> PR_BUSCAR_INFO_LOTE", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os lotes", buscarLoteSRQModel);


                    logger.RegistrarInfo("GetLote -> PR_BUSCAR_INFO_LOTE", "", buscarLoteSRQModel);

                    return buscarLoteSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetLote", ex, new { courtyard, court }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarAcessoStrFabCursorModel> GetBusiness(int pUser, string pStation, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarAcessoStrFabSRQModel buscarAcessoStrFabSRQModel = new BuscarAcessoStrFabSRQModel
                    {
                        p_codigo = pUser,
                        p_tran_cd = P_TRA_CD.BENEFICIAMENTO,
                        p_tipo = "E",
                        p_validos = "V",
                        p_potr_cd = pStation,
                        p_branco = "",
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_ACESSO_ESTR_FAB(buscarAcessoStrFabSRQModel, dbConn))
                        throw new BusinessException("GetBusiness -> PR_BUSCAR_ACESSO_ESTR_FAB", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarAcessoStrFabSRQModel);


                    logger.RegistrarInfo("GetBusiness -> PR_BUSCAR_ACESSO_ESTR_FAB", "", buscarAcessoStrFabSRQModel);

                    return buscarAcessoStrFabSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetBusiness", ex, new { pUser, pStation }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarAcessoStrFabCursorModel> GetPlant(int pUser, string pBusiness, string pStation, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarAcessoStrFabSRQModel buscarAcessoStrFabSRQModel = new BuscarAcessoStrFabSRQModel
                    {
                        p_codigo = pUser,
                        p_tran_cd = P_TRA_CD.BENEFICIAMENTO,
                        p_tipo = "F",
                        p_validos = "V",
                        p_empr_cd = pBusiness,
                        p_potr_cd = pStation,
                        p_branco = "",
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_ACESSO_ESTR_FAB(buscarAcessoStrFabSRQModel, dbConn))
                        throw new BusinessException("GetPlant -> PR_BUSCAR_ACESSO_ESTR_FAB", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarAcessoStrFabSRQModel);


                    logger.RegistrarInfo("GetPlant -> PR_BUSCAR_ACESSO_ESTR_FAB", "", buscarAcessoStrFabSRQModel);

                    return buscarAcessoStrFabSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetPlant", ex, new { pUser, pBusiness, pStation }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public string GetPlantType(string pBusiness, string pPlant, string pProductType, string pSurface, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarAcessoStrFabSRQModel buscarAcessoStrFabSRQModel = new BuscarAcessoStrFabSRQModel
                    {
                        p_empr_cd = pBusiness,
                        p_fabr_cd = pPlant,
                        p_tipr_cd= pProductType,
                        p_cada_cd_superficie = pSurface,
                    };

                    var result = sRQF1Repository.FN_RECUPERAR_CADA_CD_TP_FAB(buscarAcessoStrFabSRQModel, dbConn);

                    return result;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetPlantType", ex, new { pBusiness, pPlant, pProductType, pSurface }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }
        public List<BuscarAcessoStrFabCursorModel> GetProductType(int pUser, string pBusiness, string pPlant, string pStation, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarAcessoStrFabSRQModel buscarAcessoStrFabSRQModel = new BuscarAcessoStrFabSRQModel
                    {
                        p_codigo = pUser,
                        p_tran_cd = P_TRA_CD.BENEFICIAMENTO,
                        p_tipo = "T",
                        p_validos = "V",
                        p_empr_cd = pBusiness,
                        p_potr_cd = pStation,
                        p_fabr_cd = pPlant,
                        //p_cada_cd_tp_fabrica = pPlantType,
                        p_branco = "",
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_ACESSO_ESTR_FAB(buscarAcessoStrFabSRQModel, dbConn))
                        throw new BusinessException("GetProductType -> PR_BUSCAR_ACESSO_ESTR_FAB", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarAcessoStrFabSRQModel);


                    logger.RegistrarInfo("GetProductType -> PR_BUSCAR_ACESSO_ESTR_FAB", "", buscarAcessoStrFabSRQModel);

                    return buscarAcessoStrFabSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetProductType", ex, new { pUser, pBusiness, pPlant, pStation }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarAcessoStrFabCursorModel> GetSurface(int pUser, string pBusiness, string pPlant, string pProductType, string pStation, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarAcessoStrFabSRQModel buscarAcessoStrFabSRQModel = new BuscarAcessoStrFabSRQModel
                    {
                        p_codigo = pUser,
                        p_tran_cd = P_TRA_CD.BENEFICIAMENTO,
                        p_tipo = "S",
                        p_validos = "V",
                        p_empr_cd = pBusiness,
                        p_potr_cd = pStation,
                        p_fabr_cd = pPlant,
                       // p_cada_cd_tp_fabrica = pPlantType,
                        p_tipr_cd= pProductType,
                        p_branco = "",
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_ACESSO_ESTR_FAB(buscarAcessoStrFabSRQModel, dbConn))
                        throw new BusinessException("GetSurface -> PR_BUSCAR_ACESSO_ESTR_FAB", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarAcessoStrFabSRQModel);


                    logger.RegistrarInfo("GetSurface -> PR_BUSCAR_ACESSO_ESTR_FAB", "", buscarAcessoStrFabSRQModel);

                    return buscarAcessoStrFabSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetSurface", ex, new { pUser, pBusiness, pPlant, pProductType, pStation }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarAcessoStrFabCursorModel> GetStation(int pUser, string pBusiness, string pPlant, string pPlantType, string pProductType, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarAcessoStrFabSRQModel buscarAcessoStrFabSRQModel = new BuscarAcessoStrFabSRQModel
                    {
                        p_codigo = pUser,
                        p_tran_cd = P_TRA_CD.BENEFICIAMENTO,
                        p_tipo = "P",
                        p_validos = "V",
                        p_empr_cd = pBusiness,
                        p_potr_cd = "",
                        p_fabr_cd = pPlant,
                        p_cada_cd_tp_fabrica = pPlantType,
                        p_tipr_cd = pProductType,
                        p_branco = "",
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_ACESSO_ESTR_FAB(buscarAcessoStrFabSRQModel, dbConn))
                        throw new BusinessException("GetStation -> PR_BUSCAR_ACESSO_ESTR_FAB", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarAcessoStrFabSRQModel);


                    logger.RegistrarInfo("GetStation -> PR_BUSCAR_ACESSO_ESTR_FAB", "", buscarAcessoStrFabSRQModel);

                    return buscarAcessoStrFabSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetStation", ex, new { pUser, pBusiness, pPlant, pPlantType, pProductType }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarFornecTpConsSRQCursorModel> GetSuppliersByConsumable(string pTypeConsumable, DadosPadraoTuboModel dataModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarFornecTpConsSRQModel buscarFornecTpConsSRQModel = new BuscarFornecTpConsSRQModel
                    {
                        p_empr_cd = dataModel.p_empr_cd,
                        p_potr_cd = dataModel.p_potr_cd,
                        p_fabr_cd = dataModel.p_fabr_cd,               
                        p_cd_tp_fabrica = dataModel.p_cada_cd_tp_fabrica,
                        p_tipr_cd = dataModel.p_tipr_cd,
                        p_cd_superficie = dataModel.p_cada_cd_superficie,
                        p_apli_ct_entre = dataModel.p_apli_ct_entre,
                        p_apli_nr_linha = dataModel.p_apli_nr_linha,
                        p_apli_nr_obra = dataModel.p_apli_nr_obra,           
                        p_cada_cd = pTypeConsumable,
                        p_acao = "S",
                        p_condicao = 1,                        
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_FORNECXTP_CONS_SRQ(buscarFornecTpConsSRQModel, dbConn))
                        throw new BusinessException("GetSuppliersByConsumable -> PR_BUSCAR_FORNECXTP_CONS_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarFornecTpConsSRQModel);


                    logger.RegistrarInfo("GetSuppliersByConsumable -> PR_BUSCAR_FORNECXTP_CONS_SRQ", "", buscarFornecTpConsSRQModel);

                    return buscarFornecTpConsSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetSuppliersByConsumable", ex, dataModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarConsuParamSRQCursorModel> GetCodesMaterialBySupplier(string pTypeConsumable, string pSupplier, DadosPadraoTuboModel dataModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarConsuParamSRQModel buscarConsuParamSRQModel = new BuscarConsuParamSRQModel
                    {
                        p_empr_cd = dataModel.p_empr_cd,
                        p_potr_cd = dataModel.p_potr_cd,
                        p_fabr_cd = dataModel.p_fabr_cd,
                        p_cd_tp_fabrica = dataModel.p_cada_cd_tp_fabrica,
                        p_tipr_cd = dataModel.p_tipr_cd,
                        p_cd_superficie = dataModel.p_cada_cd_superficie,
                        p_apli_ct_entre = dataModel.p_apli_ct_entre,
                        p_apli_nr_linha = dataModel.p_apli_nr_linha,
                        p_apli_nr_obra = dataModel.p_apli_nr_obra,
                        p_cada_cd_tp_consumivel = pTypeConsumable,
                        p_cada_cd_fornec_consumivel = pSupplier,
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_CONSU_PARAM_SRQ(buscarConsuParamSRQModel, dbConn))
                        throw new BusinessException("GetCodesMaterialBySupplier -> PR_BUSCAR_CONSU_PARAM_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarConsuParamSRQModel);


                    logger.RegistrarInfo("GetCodesMaterialBySupplier -> PR_BUSCAR_CONSU_PARAM_SRQ", "", buscarConsuParamSRQModel);

                    return buscarConsuParamSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetSuppliersByConsumable", ex, dataModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public List<BuscarConsuParamSRQCursorModel> GetBatchesMaterialBySupplier(string pTypeConsumable, string pSupplier, string pCodeMaterial, DadosPadraoTuboModel dataModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarConsuParamSRQModel buscarConsuParamSRQModel = new BuscarConsuParamSRQModel
                    {
                        p_empr_cd = dataModel.p_empr_cd,
                        p_potr_cd = dataModel.p_potr_cd,
                        p_fabr_cd = dataModel.p_fabr_cd,
                        p_cd_tp_fabrica = dataModel.p_cada_cd_tp_fabrica,
                        p_tipr_cd = dataModel.p_tipr_cd,
                        p_cd_superficie = dataModel.p_cada_cd_superficie,
                        p_apli_ct_entre = dataModel.p_apli_ct_entre,
                        p_apli_nr_linha = dataModel.p_apli_nr_linha,
                        p_apli_nr_obra = dataModel.p_apli_nr_obra,
                        p_cada_cd_tp_consumivel = pTypeConsumable,
                        p_cada_cd_fornec_consumivel = pSupplier,
                        p_cod_material = pCodeMaterial,
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_CONSU_PARAM_SRQ(buscarConsuParamSRQModel, dbConn))
                        throw new BusinessException("GetBatchesMaterialBySupplier -> PR_BUSCAR_CONSU_PARAM_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarConsuParamSRQModel);


                    logger.RegistrarInfo("GetBatchesMaterialBySupplier -> PR_BUSCAR_CONSU_PARAM_SRQ", "", buscarConsuParamSRQModel);

                    return buscarConsuParamSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetBatchesMaterialBySupplier", ex, dataModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

        public RotaConsumivelSRQModel GetRouteConsumable(string pTypeConsumable, DadosPadraoTuboModel dataModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarConsuParamSRQModel buscarConsuParamSRQModel = new BuscarConsuParamSRQModel
                    {
                        p_empr_cd = dataModel.p_empr_cd,
                        p_potr_cd = dataModel.p_potr_cd,
                        p_fabr_cd = dataModel.p_fabr_cd,
                        p_cd_tp_fabrica = dataModel.p_cada_cd_tp_fabrica,
                        p_tipr_cd = dataModel.p_tipr_cd,
                        p_cd_superficie = dataModel.p_cada_cd_superficie,
                        p_apli_ct_entre = dataModel.p_apli_ct_entre,
                        p_apli_nr_linha = dataModel.p_apli_nr_linha,
                        p_apli_nr_obra = dataModel.p_apli_nr_obra,
                        p_cada_cd_tp_consumivel = pTypeConsumable,
                        p_opcao_ret = 0
                    };

                    var rc = sRQF1Repository.TB_BUSCAR_ROTAXCONSUMIVEIS_SRQ(buscarConsuParamSRQModel, dbConn);

                    return rc;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetRouteConsumable", ex, dataModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }


        public List<BuscarTrackingSRQCursorModel> GetTracking(DadosPadraoTuboModel dataModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    BuscarTrackingSRQModel buscarTrackingSRQModel = new BuscarTrackingSRQModel
                    {
                        p_tubo_dt_aa = dataModel.p_tubo_dt_aa,
                        p_tubo_cd_fa = dataModel.p_tubo_cd_fa,
                        p_tubo_nr_se = dataModel.p_tubo_nr_se,
                        p_entrega = dataModel.p_apli_ct_entre,
                        p_linha = dataModel.p_apli_nr_linha,
                        p_obra = dataModel.p_apli_nr_obra,  
                        p_tipo = 2,
                        p_opcao_ret = 0
                    };

                    if (!sRQF1Repository.PR_BUSCAR_REL_HIST_UDT_SRQ(buscarTrackingSRQModel, dbConn))
                        throw new BusinessException("GetTracking -> PR_BUSCAR_REL_HIST_UDT_SRQ", TIPO_ERRO.EXCLAMATION, "Não foi possível retornar os dados", buscarTrackingSRQModel);


                    logger.RegistrarInfo("GetTracking -> PR_BUSCAR_REL_HIST_UDT_SRQ", "", buscarTrackingSRQModel);

                    return buscarTrackingSRQModel.CursorResult;
                }
                catch (BusinessException be)
                {
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);
                    return null;
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetBatchesMaterialBySupplier", ex, dataModel, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }


        public PosicaoPostoModel GetPositionStation(DadosPadraoTuboModel dataModel, ref Error errorMessage)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    return sRQF1Repository.TB_BUSCAR_POSICAO_POSTO_SRQ(dataModel, dbConn);
                }
                catch (Exception ex)
                {

                    logger.RegistrarExcecao("GetPositionStation -> TB_BUSCAR_POSICAO_POSTO_SRQ", ex, new { dataModel }, ref errorMessage);
                    return null;
                }
                finally
                {
                    dbConn.Close();
                    dbConn.Dispose();
                }
            }
        }

    }
}

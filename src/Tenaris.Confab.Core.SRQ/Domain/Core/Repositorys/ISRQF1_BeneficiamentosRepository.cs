using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface ISRQF1_BeneficiamentosRepository
    {
        bool PR_CONSISTIR_UDT_BENEF_SRQ(ConsitirUdtBeneficiamentoSRQModel model, OracleConnection dbConn);

        bool PR_RECUPERAR_APLICXTUBO(RecuperarAplicXTuboModel model, OracleConnection dbConn);

        bool PR_VERIFICAR_ROTA_FABRICA_SRQ(VerificarRotaFabricaSRQModel model, OracleConnection dbConn);

        bool PR_RETORNO_TUBO_LINHA_BENEF(RetornaTuboLinhaBenefModel model, OracleConnection dbConn);

        bool FN_DEFINE_VALIDACAO(string p_valida, OracleConnection dbConn, ref float result);

        bool PR_VERIFICA_PASSAGEM_COM_MTE(VerificaPassagemComMTEModel model, OracleConnection dbConn);

        bool PR_VERIFICA_NOVA_ENTRADA(VerificaNovaEntradaModel model, OracleConnection dbConn);

        bool REGISTRAR_PASSAGEM_SRQ(RegistrarPassagemModel model, List<ManterTuboXAcessSRQModel> listManterTubo, OracleConnection dbConn, ref Error errorMessage);

        bool PR_RECUPERAR_ACESSORIOS(RecuperarAcessorioSRQModel model, OracleConnection dbConn);

        bool PR_MANTER_H_INSP_ANEXO(ManterHInspAnexoModel model, OracleConnection dbConn);

        bool PR_REGISTRAR_PASSAGEM_UDT(RegistrarPassagemUDTModel model, OracleConnection dbConn);

        bool PR_MANTER_H_INSP_EXEC_SRQ(MaterHInspExecModel model, OracleConnection dbConn);

        bool PR_APROVA_DEFEITOS_D_S(AprovarDefeitosModel model, OracleConnection dbConn);

        bool PR_EXISTE_PULMAO(ExistePulmaoModel model, OracleConnection dbConn);

        bool PR_GERAR_MTE(GerarMTEModel model, OracleConnection dbConn);

        bool PR_REGISTRAR_TUBO_PULMAO(RegistrarTuboPulmaoModel model, OracleConnection dbConn);

        bool PR_MANTER_H_INSP_INSTRU_SRQ(ManterHInspInstruModel model, OracleConnection dbConn);

        bool PR_RESOLVE_POSTO_EXTRA(ResolvePostoExtraModel model, OracleConnection dbConn);

        bool FN_VERIFICA_MUDANCA_TURNO(VerificaMudancaTurnoModel model, OracleConnection dbConn);

        bool PR_CRIAR_NOVO_ACESSORIO_SRQ(CriarNovoAcessorioModel model, OracleConnection dbConn);

        bool PR_VALIDAR_LISTA_ACESSORIO_SRQ(ValidarListaAcessorioModel model, OracleConnection dbConn);

        bool FN_INICIALIZAR_TRACKING_SEQ(string p_seq, OracleConnection dbConn, ref float result);

        bool PR_VALIDAR_BALANCA_IT_AUTM(ValidarbalancaITAutm model, OracleConnection dbConn);

        bool PR_DEFINE_TIPO_CONSULTA(TipoConsultaModel model, OracleConnection dbConn);

        bool PR_DEFINE_SITUACAO_LIBERACAO(SituacaoLiberacaoModel model, OracleConnection dbConn);

        bool PR_MANTER_DEFEITOXREPARO_SRQ(ManterDefeitoXReparoModel model, OracleConnection dbConn);

        bool PR_MANTER_DEFEITO_IDENT_SRQ(ManterDefeitoIdentModel model, OracleConnection dbConn);

        bool PR_APROVAR_PEND_DEF_PULMAO(AprovarPendDefPulmaoModel model, OracleConnection dbConn);

        bool PR_ATUALIZAR_REPARO(AtualizarReparoModel model, OracleConnection dbConn);

        bool PR_VERIFICA_INSPXFRESAXIR(VerificaInspXFresaXIrModel model, OracleConnection dbConn);

        bool PR_MANTER_H_INDICACAO_SRQ(ManterHIndicacaoModel model, OracleConnection dbConn);

        bool PR_DEFINE_COR_ETIQUETA(DefineCorEtiquetaModel model, OracleConnection dbConn);

        bool FN_RETORNA_LIPO_ID(OracleConnection dbConn, ref float result);

        bool PR_ATUALIZAR_DADOS_SOLDAGEM(AtualizarDadosSoldagemModel model, OracleConnection dbConn);

        bool PR_MANTER_BENE_TUBO_CONSUM_SRQ(ManterBeneTuboConsumSRQModel model, OracleConnection dbConn);

        bool PR_VALIDA_PWHT(ValidaPWHTModel model, OracleConnection dbConn);

        bool PR_REGISTRAR_PASSAGEM_ACES_SRQ(RegistrarPassagemAcesModel model, OracleConnection dbConn);

        bool PR_CONTROLAR_FREQ_BATELADA(ControlarFreqBateladaModel model, OracleConnection dbConn);

        bool PR_PENDENCIA_ENSAIO_LINHA(PendenciaEnsaioLinhaModel model, OracleConnection dbConn);

        bool PR_CALC_RETORNO_ID_FRESA(CalcRetornoIdFresaModel model, OracleConnection dbConn);

        bool PR_CLONA_POSTO_RETORNO(ClonaPostoRetornoModel model, OracleConnection dbConn);

        bool PR_VERIFICA_PARAM_RETAU_SRQ(VerificaParamRetauModel model, OracleConnection dbConn);

        bool PR_INSERE_DEFEITO_D(InsereDefeitoDModel model, OracleConnection dbConn);

        bool PR_VERIFICA_PARAM_INSPO_SRQ(VerificaParamInspoModel model, OracleConnection dbConn);

        bool FN_EXISTE_SITUACAO_PRODUCAO(ExisteSituacaoProducaoModel model, OracleConnection dbConn);

        bool PR_INTERFACE_BALANCA_SRQ(InterfaceBalancaModel model, OracleConnection dbConn);

        bool PR_EXCLUIR_TRACKING_FISICO(ExcluirTrackingFisicoModel model, OracleConnection dbConn);

        bool PR_GERAR_CLASSIFICACAO_INTF(GerarClassificacaoIntfModel model, OracleConnection dbConn);

        bool PR_GERAR_CLASSIFICACAO(GerarClassificacaoModel model, OracleConnection dbConn);

        bool PR_EXCLUIR_H_IND_LOG_SRQ(ExcluirHIndLogModel model, OracleConnection dbConn);

        bool PR_EXCLUIR_H_INSTR_LOG_SRQ(ExcluirHInstrLogModel model, OracleConnection dbConn);

        bool PR_EXCLUIR_H_LOG_ACESSORIOS(ExcluirHLogAcessoriosModel model, OracleConnection dbConn);

        bool PR_EXCLUIR_H_LOG_DEFEITOS(ExcluirHLogDefeitosModel model, OracleConnection dbConn);

        bool PR_POSTO_APROVA_DEF_RJ(PostoAprovaDefRjModel model, OracleConnection dbConn);

        bool PR_CHECKAGEM_INSTRUMENTO(CheckInstrumentoModel model, OracleConnection dbConn);

        bool FN_DEFINE_DATA_ENTRADA_POSTO(DateTime pDataEntrada, OracleConnection dbConn);

        bool PR_RETORNA_TUBO_CONFAB(RetornaTuboConfabModel model, OracleConnection dbConn);

        bool PR_VALIDA_BLOQUEIO_CONFIG(ValidaBloqueioConfigModel model, OracleConnection dbConn);

        bool PR_VERIFICA_EXIBE_TIPO(VerificaExibeTipoModel model, OracleConnection dbConn);

        bool PR_RETESTE_OUTRA_ETAPA(RetesteOutraEtapaModel model, OracleConnection dbConn);

        bool FN_RETORNA_OBS_REVISAO_PIE(string p_pie_cd, int p_pie_cd_rev, OracleConnection dbConn);

        bool PR_RECUPERA_ULTIMA_SITUACAO(RecuperaUltimaSituacaoModel model, OracleConnection dbConn);

        bool PR_DEFINE_SITUACAO_LIBERACAO(DefineSituacaoLiberacaoModel model, OracleConnection dbConn);

        bool PR_EXCLUIR_SITUACAO_TUBO(ExcluirSituacaoModel model, OracleConnection dbConn);

        bool FN_RETORNAR_UDTSXFAB(string pEmpr, string pFabr, OracleConnection dbConn);

        bool FN_TUBO_EM_PROCESSAMENTO(TuboEmProcessamentoModel model, OracleConnection dbConn);

        bool FN_DEFINE_TUBO_PASSAGEM(int pTuboDTAA, string pTuboCDFA, int pTuboNRSE, OracleConnection dbConn);

        bool PR_CONTROLAR_BLOQ_TUBO_BENEF(ControlarBloqTuboBenefModel model, OracleConnection dbConn);

        bool FN_VERIFICAR_POSTO_FUNC_SRQ(VerificaPostoFuncSRQModel model, OracleConnection dbConn);

        bool FN_EXISTE_POSTO_ROTA(ExistePostoRotaModel model, OracleConnection dbConn);

        bool PR_CONSULTAR_QUALIF_USU_SRQ(ConsultarQualifUsuModel model, OracleConnection dbConn);

        bool FN_VERIFICA_FUNC_DTREV(VerificaFuncDTrevModel model, OracleConnection dbConn);

        bool PR_MANTER_AJUSTE_LINHA(ManterAjusteLinhaModel model, OracleConnection dbConn);

        bool PR_RETORNO_ACESSORIO_LINHA(RetornoAcessorioLinhaModel model, OracleConnection dbConn);

        bool PR_VERIFICA_INSPECAO_POSTO(VerificaInspecaoPostoModel model, OracleConnection dbConn);

        bool PR_VERIFICA_INSP_FAB2FAB(VerificaInspFab2FabModel model, OracleConnection dbConn);

        bool PR_BUSCAR_DOC_PIE_SRQ(BuscarDocPieSRQModel model, OracleConnection dbConn);

        bool PR_LISTA_ACESSORIOS_DISP(ListarAcessoriosDispSRQModel model, OracleConnection dbConn);

        bool PR_VALIDAR_ACESSORIO_SRQ(ValidarAcessorioSRQModel model, OracleConnection dbConn);

        bool PR_BUSCAR_DEFEITOS_PARAM_SRQ(BuscarDefeitosParamSRQModel model, OracleConnection dbConn);

        bool PR_MANTER_DEFXINSP_IDENT_SRQ(ManterDefInspModel model, OracleConnection dbConn);

        bool PR_EXIBIR_ROTA_APLICACAO(ExibirRotaAplicacaoSRQModel model, OracleConnection dbConn);

        bool PR_RETORNA_OBS_UDT(RetornaObsUDTSRQModel model, OracleConnection dbConn);

        bool PR_MANTER_OBS_UDT_POSTO(ManterObsUdtPostoModel model, OracleConnection dbConn);

        bool PR_MANTER_OBS_POSTO_DESTINO(ManterObsUdtPostoDestinoModel model, OracleConnection dbConn);

        bool PR_RETORNA_OBS_UDT_DESTINO(RetornaObsUDTDestinoSRQModel model, OracleConnection dbConn);

        bool PR_BUSCAR_DEF_REALIZ_LIB_SRQ(BuscarDefRealizLibSRQModel model, OracleConnection dbConn);
    }

}

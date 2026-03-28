using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.TubosPulmao;
using Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface ISRQF1Repository
    {
        bool PR_BUSCAR_UDT_SRQ(BuscarUdtSRQModel model, OracleConnection dbConn);

        bool PR_BUSCA_ACESSORIOXFABRICA_SRQ(BuscaAcessorioXFabricaSRQModel model, OracleConnection dbConn);

        bool PR_MANTER_INSPXINST_BENEF(ManterInspXInstBenefModel model, OracleConnection dbConn, bool withCursor);

        bool PR_LIB_POTR_CARREGAR_CONSU_SRQ(LibPotrCarregarConsuModel model, OracleConnection dbConn);

        bool PR_BUSCAR_FX_CLASSIF_SRQ(BuscarFXClassifModel model, OracleConnection dbConn);

        bool PR_CONSULTAR_QUALI_VENCIDA_SRQ(ConsultarQualiVencidaModel model, OracleConnection dbConn);

        bool PR_MANTER_SITUACAOXTUBO_SRQ(ManterSituacaoxTuboSRQModel model, OracleConnection dbConn);

        bool PR_EXCLUIR_SITUACAOXTUBO_SRQ(ExcluirSituacaoxTuboSRQModel model, OracleConnection dbConn);

        bool PR_GERAR_DADOS_ETIQUETA_SRQ(GerarDadosEtiquetaSRQModel model, OracleConnection dbConn);

        bool PR_RECUPERAR_DAD_ETI_APLIC_SRQ(RecuperarDadEtiAplicSRQModel model, OracleConnection dbConn);

        bool PR_GERAR_DADOS_ETIQ_SRQ(GerarDadosEtiqSRQModel model, OracleConnection dbConn);

        bool PR_CARREGAR_GRID_INSPECAO(CarregarGridInspecaoModel model, OracleConnection dbConn);

        bool PR_RECUPERAR_DADOS_INSTRUMENTO(RecuperarDadosInstrumentoModel model, OracleConnection dbConn);

        bool PR_VALIDAR_URC_SRQ(RecuperarTuboConfabModel model, OracleConnection dbConn);

        bool PR_BUSCAR_COMPR_TUBO_SRQ(BuscarComprTuboModel model, OracleConnection dbConn);

        bool FN_BENEF_HABILITAR_CONSUM_SRQ(BenefHabilitarConsumModel model, OracleConnection dbConn);

        string FN_RECUPERAR_CADA_CD_TP_FAB(BuscarAcessoStrFabSRQModel model, OracleConnection dbConn);

        bool PR_VERIFICAR_PIE_PUBLICADO_SRQ(VerificarPiePublicadoModel model, OracleConnection dbConn);

        bool PR_VERIFICAR_SEGUE_SEQ_ROTA(VerificarSegueSeqRotaModel model, OracleConnection dbConn);

        bool PR_ATUALIZAR_QUAL_PESSOAL(AtualizarQualPessoalModel model, OracleConnection dbConn);

        bool PR_RECUPERAR_VLR_INSP_PROG_SRQ(RecuperarVlrInspProgModel model, OracleConnection dbConn);

        bool PR_RECUPERAR_DADOS_BENE_SRQ(RecuperarDadosBeneSRQModel model, OracleConnection dbConn);

        bool PR_CONSULTAR_POSTO_LIBERADO(ConsultarPostoLiberadoModel model, OracleConnection dbConn);

        bool PR_VERIFICAR_TUBO_EXISTE_SRQ(VerificarTuboExisteModel model, OracleConnection dbConn);

        bool PR_INSERIR_CONTORNO_BLOQ_PASS(InserirContornoBloqModel model, OracleConnection dbConn);

        bool PR_BUSCAR_APLICACAO_NOVA(BuscarAplicacaoNovaModel model, OracleConnection dbConn);

        bool PR_RECUPERAR_APLIC_TUBO_SRQ(RecuperarAplicTuboSrqModel model, OracleConnection dbConn);

        bool PR_BUSCAR_TOTAIS_BENE_SRQ(BuscarTotaisBeneSrqModel model, OracleConnection dbConn);

        bool PR_BUSCAR_TUBO_CONSULTA_SRQ(BuscarTuboConsultaSRQModel model, OracleConnection dbConn);

        List<CadastroSRQModel> TB_BUSCAR_CADASTRO(int tdca_cd, OracleConnection dbConn);

        bool PR_BUSCAR_WORKFLOW_MTE(BuscarWorkflowMTESRQModel model, OracleConnection dbConn);

        bool PR_VERIFICAR_TRANSF_APLIC(VerificarTransfAplicSRQModel model, OracleConnection dbConn);

        bool PR_VERIFICAR_TRANSF_TUBOXAPLIC(VerificarTransfTuboXAplicSRQModel model, OracleConnection dbConn);

        public bool PR_BUSCAR_PULMAO_F1(BuscarPulmaoF1SRQModel model, OracleConnection dbConn);

        public bool PR_BUSCAR_INFO_PATIO(BuscarPatioSRQModel model, OracleConnection dbConn);

        public bool PR_BUSCAR_INFO_QUADRA(BuscarQuadraSRQModel model, OracleConnection dbConn);

        public bool PR_BUSCAR_INFO_LOTE(BuscarLoteSRQModel model, OracleConnection dbConn);

        public bool PR_BUSCAR_ACESSO_ESTR_FAB(BuscarAcessoStrFabSRQModel model, OracleConnection dbConn);

        bool FN_BENEF_HABILITAR_CONSUM_SRQ(HabilitarConsumSRQModel habilitarConsumSRQModel, OracleConnection dbConn);

        bool PR_BUSCAR_FORNECXTP_CONS_SRQ(BuscarFornecTpConsSRQModel model, OracleConnection dbConn);

        bool PR_BUSCAR_CONSU_PARAM_SRQ(BuscarConsuParamSRQModel model, OracleConnection dbConn);

        RotaConsumivelSRQModel TB_BUSCAR_ROTAXCONSUMIVEIS_SRQ(BuscarConsuParamSRQModel model, OracleConnection dbConn);

        bool PR_BUSCAR_ROTAXCONSUMIVEIS_SRQ(BuscarRotaConsumiveisSRQModel model, OracleConnection dbConn);

        bool PR_BUSCAR_REL_HIST_UDT_SRQ(BaseModel model, OracleConnection dbConn);

        PosicaoPostoModel TB_BUSCAR_POSICAO_POSTO_SRQ(DadosPadraoTuboModel model, OracleConnection dbConn);

    }
}

using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.InspecaoEnsaio;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface ISRQF1_ControlarInspEnsaioRepository
    {
        bool PR_REMOVER_SELECAO_INSPECAO(RemoverSelecaoInspecaoModel model, OracleConnection dbConn);

        bool PR_CONTROLAR_FREQ_ENSAIO_SRQ(ControlarFreqEnsaioModel model, OracleConnection dbConn);

        bool PR_REMOVER_CONTROLE_FREQUENCIA(RemoverControleFreqModel model, OracleConnection dbConn);

        bool FN_DEFINE_TUBO_PASSAGEM(int pTuboDTAA, string pTuboCDFA, int pTuboNRSE, OracleConnection dbConn);

        bool PR_VERIFICAR_POSTO_EXTRA(VerificarPostoExtraModel model, OracleConnection dbConn);
    }
}

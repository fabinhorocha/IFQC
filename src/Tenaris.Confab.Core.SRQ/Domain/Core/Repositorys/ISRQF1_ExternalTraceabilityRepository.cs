using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.ExternalTraceability;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface ISRQF1_ExternalTraceabilityRepository
    {
        bool PR_VERIFICA_DADOS_CHECAGEM(VerificarDadosChecagemModel model, OracleConnection dbConn);

        bool PR_VERIFICA_CHECK_ETIQUETA(VerificaCheckEtiquetaModel model, OracleConnection dbConn);

        bool FN_RETORNA_PIE_EX(RetornaPIEExModel model, OracleConnection dbConn);

        bool FN_DEFINE_ARREDONDAMENTO(int pCasas , OracleConnection dbConn);

        bool PR_GERAR_PIPE_TRACER_SRQ(RegistrarPipeTracerModel model, OracleConnection dbConn);

        bool FN_VERIFICAR_EBS(VerificarEBSModel model, OracleConnection dbConn);

        bool FN_VERIFICAR_BISEL(VerificarBiselModel model, OracleConnection dbConn);
    }
}

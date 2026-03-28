using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Servicos;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface ISRQF1_ServicosRepository
    {
        bool PR_CALCULA_DIFERENCA_COMPR(CalculaDiferencaComprModel model, OracleConnection dbConn);

        bool PR_ASSOCIAR_TUBO_PFO(AssociarTuboPFOModel model, OracleConnection dbConn);

        bool PR_GRAVA_MEDICOES(GravaMedicoesModel model, OracleConnection dbConn);

        bool PR_MANTER_COMPR_TUBO_SRQ(ManterComprTuboModel model, OracleConnection dbConn);

        bool PR_GERA_ETIQUETA_TUBO_OS(GeraEtiquetaTuboOsModel model, OracleConnection dbConn);
    }
}

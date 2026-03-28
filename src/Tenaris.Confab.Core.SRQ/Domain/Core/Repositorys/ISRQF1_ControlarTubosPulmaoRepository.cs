using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.TubosPulmao;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface ISRQF1_ControlarTubosPulmaoRepository
    {
        bool PR_VERIFICAR_TUBO_PULMAO(VerificarTuboPulmaoModel model, OracleConnection dbConn);

        bool PR_APROVAR_TUBO_PULMAO(AprovarTuboPulmaoModel model, OracleConnection dbConn);

        bool PR_VERIFICAR_APROVACAO(VerificarAprovacaoModel model, OracleConnection dbConn);


    }
}

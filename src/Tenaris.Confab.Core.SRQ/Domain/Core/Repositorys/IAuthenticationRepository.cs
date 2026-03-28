using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface IAuthenticationRepository
    {
        bool Pr_Gravar_Usuario_Logado_Srq(string UserCode, OracleConnection dbConn, ref float ErrorCode, ref string ErrorMessage);
        bool Pr_Verificar_Login(VerificarLoginSRQModel model, OracleConnection dbConn);
        bool Pr_Atualizar_Status_Usuario(AtualizarStatusUsuarioSRQModel model, OracleConnection dbConn);
        bool Pr_Atualizar_Senha(AtualizarSenhaSRQModel model);

        string Retorna_Senha(OracleConnection dbConn, int userCode);

    }
}

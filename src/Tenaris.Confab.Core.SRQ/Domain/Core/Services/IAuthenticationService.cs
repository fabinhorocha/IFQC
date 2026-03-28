using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Services
{
    public interface IAuthenticationService
    {
        VerificarLoginSRQModel Valida_Login(VerificarLoginSRQModel model);
        bool Valida_Login_Contorno(VerificarLoginSRQModel model, OracleConnection dbConn);
        bool Gravar_Usuario_Logado_Srq(string userCode, OracleConnection dbConn, ref float errorCode, ref string errorMessage);
    }
}

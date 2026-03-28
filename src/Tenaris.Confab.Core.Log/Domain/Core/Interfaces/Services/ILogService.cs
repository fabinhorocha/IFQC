using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;

namespace Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services
{
    public interface ILogService
    {
        void RegistrarErro(string pContexto, string pTipoErro, string pDescricao, object pRequisicao, ref Error pErrorMessage);

        void RegistrarExcecao(string pContexto, Exception pExcecao, object pRequisicao, ref Error pErrorMessage);

        void RegistrarInfo(string pContext, string pDescription, object pRequest);
    }
}

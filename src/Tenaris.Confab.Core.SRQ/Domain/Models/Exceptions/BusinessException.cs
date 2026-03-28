using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Exceptions
{
    public class BusinessException : Exception
    {
        public string pContexto { get; set; }
        public string pTipoErro { get; set; }
        public string pDescricao { get; set; }        
        public object pRequisicao { get; set; }


        public BusinessException(string pContexto, string pTipoErro, string pDescricao, object pRequisicao)
        {
            this.pContexto = pContexto;
            this.pTipoErro = pTipoErro;
            this.pDescricao = pDescricao;            
            this.pRequisicao = pRequisicao;
        }
    }
}

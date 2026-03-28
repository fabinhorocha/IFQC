using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class AtualizarSenhaSRQModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public int p_usuario { get; set; }

        [DataMember]
        [Input]
        public string p_senha_ant { get; set; }


        [DataMember]
        [Input]
        public string p_senha_atu { get; set; }

        [DataMember]
        [Input]
        public string p_senha_cnf { get; set; }

        [DataMember]
        [Input]
        public string p_processo { get; set; }

        #endregion


        #region Argumentos de Saída       

        [DataMember]
        [Output]
        public string p_msg_erro { get; set; }

        [DataMember]
        [Output]
        public int? p_cod_erro { get; set; }

        #endregion
    }
}

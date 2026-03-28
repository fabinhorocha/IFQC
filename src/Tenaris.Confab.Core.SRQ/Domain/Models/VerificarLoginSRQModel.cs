using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class VerificarLoginSRQModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public int p_usuario { get; set; }

        [DataMember]
        [Input]
        public string p_senha { get; set; }


        [DataMember]
        public int p_usuario_anterior { get; set; }

        [DataMember]
        public int p_num_tentativas { get; set; }

        #endregion


        #region Argumentos de Saída

        [DataMember]
        [Output]
        public DateTime? p_dt_validade { get; set; }

        [DataMember]
        [Output]
        public string p_nome { get; set; }

        [DataMember]
        [Output]
        public DateTime? p_sysdate { get; set; }

        [DataMember]
        [Output]
        public string p_msg_erro { get; set; }

        [DataMember]
        [Output]
        public float? p_cod_erro { get; set; }
        #endregion
    }
}

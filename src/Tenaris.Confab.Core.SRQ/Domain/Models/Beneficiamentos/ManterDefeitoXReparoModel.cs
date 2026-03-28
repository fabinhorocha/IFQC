using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterDefeitoXReparoModel : BaseModel
    {
        #region Argumentos de entrada
        [DataMember]
        [Input]
        public string p_acao { get; set; }

        [DataMember]
        [Input]
        public float? p_rpef_seq { get; set; }

        [DataMember]
        [Input]
        public int? p_seq_defeito { get; set; }

        [DataMember]
        [Input]
        public string p_sinete { get; set; }

        [DataMember]
        [Input]
        public string p_operador { get; set; }

        [DataMember]
        [Input]
        public string p_posto { get; set; }

        #endregion

        #region Argumentos de saída
        [DataMember]
        [Output]
        public float? p_rpef_seq_novo { get; set; }

        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }


        #endregion
    }
}
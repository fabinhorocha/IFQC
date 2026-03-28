using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class CheckInstrumentoModel : BaseModel
    {
        #region Argumentos de entrada

        [DataMember]
        [Input]
        public string p_instr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        #endregion

        #region Argumentos de saída
        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }


        #endregion
    }
}
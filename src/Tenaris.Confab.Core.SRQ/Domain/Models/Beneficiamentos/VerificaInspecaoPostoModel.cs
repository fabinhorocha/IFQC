
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class VerificaInspecaoPostoModel : BaseModel
    {
        #region Argumentos de Entrada

        [DataMember]
        [Input]
        public string p_pie_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_pie_cd_rev { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_intu_cd { get; set; }


        #endregion

        #region Argumentos de Saída

        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Input]
        public string p_ret_msg { get; set; }

        #endregion


    }
}
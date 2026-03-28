
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class VerificarPiePublicadoModel : BaseModel
    {

        #region Argumentos de entrada

        [DataMember]
        [Input]
        public int? p_pie_seq { get; set; }

        [DataMember]
        [Input]
        public string p_pie_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_pie_cd_rev { get; set; }

        #endregion

        #region Argumentos de 

        [DataMember]
        [Output]
        public int? p_pie_seq_out { get; set; }

        [DataMember]
        [Output]
        public string p_pie_cd_out { get; set; }

        [DataMember]
        [Output]
        public int? p_pie_cd_rev_out { get; set; }

        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }

        #endregion


    }
}
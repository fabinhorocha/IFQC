
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class RecuperarVlrInspProgModel : BaseModel
    {

        #region Argumentos de entrada

        [DataMember]
        [Input]
        public int? p_nr_insp { get; set; }


        [DataMember]
        [Input]
        public string p_pie_cd { get; set; }


        [DataMember]
        [Input]
        public int? p_pie_cd_rev { get; set; }


        #endregion

        #region Argumentos de saída

        [DataMember]
        [Output]
        public float? p_vlr_nominal { get; set; }

        [DataMember]
        [Output]
        public float? p_vlr_minimo { get; set; }

        [DataMember]
        [Output]
        public float? p_vlr_maximo{ get; set; }

        [DataMember]
        [Output]
        public float? p_vlr_medio { get; set; }


        #endregion


    }
}
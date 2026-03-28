using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Servicos
{
    [DataContract]
    public class AssociarTuboPFOModel : BaseModel
    {
        #region Argumentos de Entrada


        [DataMember]
        [Input]
        public float? p_pps_seq { get; set; }

        [DataMember]
        [Input]
        public float? p_orsq_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_nr_se { get; set; }


        #endregion

        #region Argumentos de saída

        [DataMember]
        [Output]
        public float? p_sequencial { get; set; }

        [DataMember]
        [Output]
        public string p_letra { get; set; }

        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }


        #endregion
    }
}
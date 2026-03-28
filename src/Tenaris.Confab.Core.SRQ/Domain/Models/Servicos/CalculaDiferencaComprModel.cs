using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Servicos
{
    [DataContract]
    public class CalculaDiferencaComprModel : BaseModel
    {

        #region Argumentos de Entrada


        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_fabr_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public float? p_orse_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_servico { get; set; }

        [DataMember]
        [Input]
        public int? p_comp_atual { get; set; }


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
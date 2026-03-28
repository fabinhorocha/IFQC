using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarFXClassifModel : BaseModel
    {
        #region Argumentos de Entrada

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
        public string p_potr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_fabrica_tubo { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }


        #endregion

        #region Argumentos de Saída

        [DataMember]
        [Output]
        public float ? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }

        [DataMember]
        [Output]
        public float? p_qtde_fxs_class { get; set; }

        [DataMember]
        [Output]
        public string p_faixas_class { get; set; }

        [DataMember]
        [Output]
        public string p_prioritaria { get; set; }

        #endregion


    }
}
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.InspecaoEnsaio
{
    [DataContract]
    public class ControlarFreqEnsaioModel : BaseModel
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
        public string p_cada_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string p_tipr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_pie_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_pie_cd_rev { get; set; }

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
        public string p_materia_prima_cd { get; set; }

        [DataMember]
        [Input]
        public string p_mp_usin_cd { get; set; }

        [DataMember]
        [Input]
        public string p_lopr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_corr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_usin_cd { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }

        [DataMember]
        [Input]
        public string p_reclas_ensaio { get; set; }

        [DataMember]
        [Input]
        public string p_reclas_selecionado { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_freq { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_consumivel { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_fornec_consumivel { get; set; }

        [DataMember]
        [Input]
        public string p_cod_material_consumivel { get; set; }

        [DataMember]
        [Input]
        public string p_lote_material_consumivel { get; set; }

        [DataMember]
        [Input]
        public string p_sqfe_dia { get; set; }

        [DataMember]
        [Input]
        public string p_reclass { get; set; }


        #endregion

        #region Argumentos de 

        [DataMember]
        [Output]
        public float ? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }

        #endregion


    }
}
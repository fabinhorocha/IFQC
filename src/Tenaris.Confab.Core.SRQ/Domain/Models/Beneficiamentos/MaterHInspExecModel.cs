using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class MaterHInspExecModel : BaseModel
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
        public string p_apli_nr_obra { get; set; }


        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }


        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }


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
        public string p_pie_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_pie_cd_rev { get; set; }

        [DataMember]
        [Input]
        public float? p_inpr_seq { get; set; }

        [DataMember]
        [Input]
        public float? p_infr_seq { get; set; }

        [DataMember]
        [Input]
        public float? p_ietu_qt_verificada { get; set; }

        [DataMember]
        [Input]
        public string p_ietu_in_result { get; set; }

        [DataMember]
        [Input]
        public string p_ignorar_valor { get; set; }

        [DataMember]
        [Input]
        public string p_hiex_anexo { get; set; }


        #endregion

        #region Argumentos de Saída


        [DataMember]
        [Output]
        public double p_hiex_seq { get; set; }

        [DataMember]
        [Output]
        public string p_hiex_anexo_out { get; set; }

        #endregion

    }
        
}
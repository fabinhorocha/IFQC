using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterDefInspModel : BaseModel
    {
        #region Argumentos de entrada
        [DataMember]
        [Input]
        public int? p_dits_nr { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd_detec { get; set; }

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
        public string p_otde_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_dits_pos_def { get; set; }

        [DataMember]
        [Input]
        public int? p_dits_ext_def { get; set; }

        [DataMember]
        [Input]
        public string p_dits_descr_def { get; set; }

        [DataMember]
        [Input]
        public int? p_dits_prof_def { get; set; }

        [DataMember]
        [Input]
        public float? p_rpef_seq { get; set; }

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
        public string p_cada_cd_motivo { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_solda { get; set; }


        [DataMember]
        [Input]
        public int? p_intu_nr { get; set; }


        #endregion

    }
}
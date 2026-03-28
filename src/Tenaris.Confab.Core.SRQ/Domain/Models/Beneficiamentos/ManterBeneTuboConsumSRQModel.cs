using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterBeneTuboConsumSRQModel : BaseModel
    {
        [DataMember]
        [Input]
        public string p_acao { get; set; }

        [DataMember]
        [Input]
        public int? p_lpco_id { get; set; }

        [DataMember]
        [Input]
        public string p_lpco_posicao { get; set; }


        [DataMember]
        [Input]
        public string p_lpco_lote_material { get; set; }

        [DataMember]
        [Input]
        public string p_quso_te_sinete { get; set; }

        [DataMember]
        [Input]
        public string p_quso_te_sinete_ponteamento { get; set; }

        [DataMember]
        [Input]
        public string p_eps_cd { get; set; }

        [DataMember]
        [Input]
        public string p_eps_rev { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_fornec_consumivel { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_consumivel { get; set; }

        [DataMember]
        [Input]
        public string p_cod_material { get; set; }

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
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }

        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_fabr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string p_tipr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public string p_lpco_obs { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_tume_cd { get; set; }

        [DataMember]
        [Input]
        public float? p_lpco_qtde { get; set; }


        [DataMember]
        [Output]
        public int? p_lpco_id_gerado { get; set; }
    }
}
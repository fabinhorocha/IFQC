using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class AtualizarDadosSoldagemModel : BaseModel
    {
        #region Argumentos de Entrada

        [DataMember]
        [Input]
        public float? p_lpac_id { get; set; }

        [DataMember]
        [Input]
        public string p_quso_te_sinete { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_epr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_epr_rev { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_pre_aquecimento { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_temp_entre_passes { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_pqe_velocidade { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_pqe_i { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_pqe_v { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_ench_n_passes { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_ench_i { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_ench_v { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_ench_velocidade { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_acab_n_passes { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_acab_i { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_acab_v { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_acab_velocidade { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_pqi_i { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_pqi_v { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_pqi_velocidade { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_temp_pos_aquec { get; set; }

        [DataMember]
        [Input]
        public float? p_lpac_diametro_arame { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_observacao { get; set; }

        [DataMember]
        [Input]
        public float? p_lpac_sel_heat_input { get; set; }

        [DataMember]
        [Input]
        public float? p_lpac_pqe_heat_input { get; set; }

        [DataMember]
        [Input]
        public float? p_lpac_ench_heat_input { get; set; }

        [DataMember]
        [Input]
        public float? p_lpac_acab_heat_input { get; set; }
        [DataMember]
        [Input]

        public float? p_lpac_pqi_heat_input { get; set; }
        #endregion

        #region Argumentos de Saída
        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }

        #endregion
    }
}
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class AtualizarReparoModel : BaseModel
    {
        [DataMember]
        [Input]
        public float? p_rpef_seq { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_solda { get; set; }

        [DataMember]
        [Input]
        public string p_quso_te_sinete { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_pre_aquecimento { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_temp_entre_passes { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_max_largura_passe { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_1p_velocidade { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_1p_i { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_1p_v { get; set; }

        [DataMember]
        [Input]
        public float? p_rpef_1p_heat_input { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_ench_velocidade { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_ench_i { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_ench_v { get; set; }

        [DataMember]
        [Input]
        public float? p_rpef_ench_heat_input { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_acab_velocidade { get; set; }

        [DataMember]
        [Input]
        public int? p_rpef_acab_i { get; set; }


        [DataMember]
        [Input]
        public int? p_rpef_acab_v { get; set; }

        [DataMember]
        [Input]
        public float? p_rpef_acab_heat_input { get; set; }

        [DataMember]
        [Input]
        public float? p_rpef_diametro_eletrodo { get; set; }

        [DataMember]
        [Input]
        public string p_rpef_tipo_corrente { get; set; }

        [DataMember]
        [Input]
        public string p_rpef_polaridade { get; set; }

        [DataMember]
        [Input]
        public string p_rpef_posicao_soldagem { get; set; }

        [DataMember]
        [Input]
        public string p_rpef_stress_relief { get; set; }

        [DataMember]
        [Input]
        public string p_rpef_observacao { get; set; }

        [DataMember]
        [Input]
        public string p_rpef_epr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_rpef_epr_rev { get; set; }
    }
}
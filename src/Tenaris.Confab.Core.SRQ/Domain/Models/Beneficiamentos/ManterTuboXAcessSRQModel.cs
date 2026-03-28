using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterTuboXAcessSRQModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public string p_acao { get; set; }

        [DataMember]
        [Input]
        public long? p_lipo_id { get; set; }

        [DataMember]
        [Input]
        public float? p_lpac_id { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_ponta { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_acessorio { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_sub_tp_acessorio { get; set; }

        [DataMember]
        [Input]
        public string p_quso_te_sinete { get; set; }

        [DataMember]
        [Input]
        public string p_eps_cd { get; set; }

        [DataMember]
        [Input]
        public string p_eps_rev { get; set; }

        [DataMember]
        [Input]
        public int? p_udt_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_udt_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_udt_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_quso_te_sinete_ponteamento { get; set; }

        [DataMember]
        [Input]
        public string p_olar_patio { get; set; }

        [DataMember]
        [Input]
        public int? p_olar_quadra { get; set; }

        [DataMember]
        [Input]
        public int? p_olar_lote { get; set; }

        [DataMember]
        [Input]
        public float? p_diametro { get; set; }

        [DataMember]
        [Input]
        public float? p_espessura { get; set; }

        [DataMember]
        [Input]
        public string p_extremidade { get; set; }

        [DataMember]
        [Input]
        public string p_grau { get; set; }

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
        public int? p_lpac_sel_i_a { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_sel_v_v { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_sel_vel_soldagem { get; set; }

        [DataMember]
        [Input]
        public int? p_lpac_sel_vazao_gas { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_sel_cada_cd_mistura_gas { get; set; }

        [DataMember]
        [Input]
        public float? p_lpac_sel_diametro_arame { get; set; }

        [DataMember]
        [Input]
        public string p_lpac_sel_observacao { get; set; }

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

        [DataMember]
        [Input]
        public int? p_ordem_acoplamento { get; set; }

        [DataMember]
        [Input]
        public int? p_acfa_lado { get; set; }



        #endregion

        #region Argumentos de saída
        [DataMember]
        [Output]
        public float? p_lpac_id_gerado { get; set; }

        [DataMember]
        [Output]
        public string p_retorno { get; set; }


        #endregion

    }
}

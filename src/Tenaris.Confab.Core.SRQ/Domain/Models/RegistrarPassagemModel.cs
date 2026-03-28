using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class RegistrarPassagemModel : BaseModel
    {


        [DataMember]
        public string p_empr_cd { get; set; }

        [DataMember]
        public string p_fabr_cd { get; set; }

        [DataMember]
        public string p_cada_cd_tp_fabrica { get; set; }

        [DataMember]
        public string p_tipr_cd { get; set; }

        [DataMember]
        public string p_cada_cd_superficie { get; set; }

        [DataMember]
        public string p_potr_cd { get; set; }

        [DataMember]
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        public string p_apli_ct_entre { get; set; }

        [DataMember]
        public int p_tubo_dt_aa { get; set; }

        [DataMember]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        public int p_tubo_nr_se { get; set; }

        [DataMember]
        public int? p_tubo_qt_kg { get; set; }

        [DataMember]
        public int? p_tubo_qt_mm_co { get; set; }

        [DataMember]
        public string p_status_udt { get; set; }

        [DataMember]
        public string p_tipo_acao { get; set; }

        [DataMember]
        public float? p_resposta_operador { get; set; }

        [DataMember]
        public float? p_matricula_contorno { get; set; }

        [DataMember]
        public string p_senha_contorno { get; set; }

        [DataMember]
        public string p_motivo_contorno { get; set; }

        [DataMember]
        public float? p_matricula_contorno_dimens { get; set; }

        [DataMember]
        public string p_senha_contorno_dimens { get; set; }

        [DataMember]
        public string p_motivo_contorno_dimens { get; set; }

        [DataMember]
        public int? p_udt_dt_aa_principal { get; set; }

        [DataMember]
        public string p_udt_cd_fa_principal { get; set; }

        [DataMember]
        public int? p_udt_nr_se_principal { get; set; }

        [DataMember]
        public DateTime? p_data_aplicacao_benef { get; set; }

        [DataMember]
        public string p_olar_patio { get; set; }

        [DataMember]
        public int? p_olar_quadra { get; set; }

        [DataMember]
        public int? p_olar_lote { get; set; }

        [DataMember]
        public string p_subitem { get; set; }

        [DataMember]
        public string p_observacao { get; set; }

        [DataMember]
        public float? p_codigo_maquina { get; set; }

        [DataMember]
        [Input]
        public string p_acao { get; set; }

        [DataMember]
        public float p_lipo_id { get; set; }

        [DataMember]
        public float? p_lpac_id { get; set; }

        [DataMember]
        public string p_lpac_ponta { get; set; }

        [DataMember]
        public string p_cada_cd_tp_acessorio { get; set; }

        [DataMember]
        public string p_cada_cd_sub_tp_acessorio { get; set; }

        [DataMember]
        public string p_quso_te_sinete { get; set; }

        [DataMember]
        public string p_eps_cd { get; set; }

        [DataMember]
        public string p_eps_rev { get; set; }


        [DataMember]
        public string p_quso_te_sinete_ponteamento { get; set; }


        [DataMember]
        public float? p_diametro { get; set; }

        [DataMember]
        public float? p_espessura { get; set; }

        [DataMember]
        public string p_extremidade { get; set; }

        [DataMember]
        public string p_grau { get; set; }


        [DataMember]
        public float? p_lpac_id_gerado { get; set; }

        [DataMember]
        public string p_retorno { get; set; }



    }
}

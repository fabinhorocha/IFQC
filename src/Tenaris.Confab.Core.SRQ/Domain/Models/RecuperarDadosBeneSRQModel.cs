
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class RecuperarDadosBeneSRQModel : BaseModel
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
        public string p_cada_cd_tp_fabrica { get; set; }


        [DataMember]
        [Input]
        public string p_tipr_cd { get; set; }


        [DataMember]
        [Input]
        public string p_cada_cd_superficie { get; set; }

        #endregion

        #region Argumentos de Saída

        [DataMember]
        [Output]
        public string p_patio { get; set; }

        [DataMember]
        [Output]
        public int? p_quadra { get; set; }


        [DataMember]
        [Output]
        public int? p_lote { get; set; }

        [DataMember]
        [Output]
        public int? p_peso { get; set; }

        [DataMember]
        [Output]
        public int? p_compr { get; set; }

        [DataMember]
        [Output]
        public double? p_avli_nr { get; set; }

        [DataMember]
        [Output]
        public int? p_avli_nr_rev { get; set; }

        [DataMember]
        [Output]
        public string p_situacao { get; set; }

        [DataMember]
        [Output]
        public double? p_status { get; set; }

        [DataMember]
        [Output]
        public DateTime? p_dt_saida { get; set; }

        [DataMember]
        [Output]
        public string p_corr_cd { get; set; }

        [DataMember]
        [Output]
        public string p_usin_cd { get; set; }

        [DataMember]
        [Output]
        public string p_desc_tp_anterior { get; set; }

        [DataMember]
        [Output]
        public string p_nr_terc { get; set; }

        [DataMember]
        [Output]
        public double? p_dtaa_4 { get; set; }

        [DataMember]
        [Output]
        public double? p_diam_aplic { get; set; }

        [DataMember]
        [Output]
        public double? p_espe_aplic { get; set; }

        [DataMember]
        [Output]
        public string p_unid_diam_aplic { get; set; }

        [DataMember]
        [Output]
        public string p_unid_espe_aplic { get; set; }

        [DataMember]
        [Output]
        public string p_norma_aplic { get; set; }

        [DataMember]
        [Output]
        public string p_grau_aplic { get; set; }

        [DataMember]
        [Output]
        public string p_desc_fabrica { get; set; }

        [DataMember]
        [Output]
        public string p_desc_produto { get; set; }

        [DataMember]
        [Output]
        public string p_subitem { get; set; }

        [DataMember]
        [Output]
        public DateTime? p_dt_retorno { get; set; }

        [DataMember]
        [Output]
        public DateTime? p_bene_dt_aplicacao { get; set; }

        [DataMember]
        [Output]
        public string? p_cliente { get; set; }

        [DataMember]
        [Output]
        public double? p_diam_tubo { get; set; }

        [DataMember]
        [Output]
        public double? p_espe_tubo { get; set; }

        [DataMember]
        [Output]
        public string p_unid_diam_tubo { get; set; }

        [DataMember]
        [Output]
        public string p_unid_espe_tubo { get; set; }

        [DataMember]
        [Output]
        public string p_tp_extremi_p1 { get; set; }

        [DataMember]
        [Output]
        public string p_tp_extremi_p2 { get; set; }

        [DataMember]
        [Output]
        public string p_tp_extremi_udt { get; set; }

        [DataMember]
        [Output]
        public double? p_lipo_id { get; set; }


        #endregion
    }
}
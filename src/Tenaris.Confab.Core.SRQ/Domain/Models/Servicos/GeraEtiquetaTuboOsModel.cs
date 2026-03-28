using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Servicos
{
    [DataContract]
    public class GeraEtiquetaTuboOsModel : BaseModel
    {

        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public float? p_orse_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_orse_rev { get; set; }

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
        public string p_urc { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_nr_tb_terc { get; set; }

        [DataMember]
        [Input]
        public int? p_peso { get; set; }

        [DataMember]
        [Input]
        public int? p_comp { get; set; }

        [DataMember]
        [Input]
        public string p_corr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_usin_cd { get; set; }

        [DataMember]
        [Input]
        public float? p_tubo_qt_diam { get; set; }

        [DataMember]
        [Input]
        public string p_tume_cd1_diam { get; set; }

        [DataMember]
        [Input]
        public float? p_tubo_qt_mm_espes { get; set; }

        [DataMember]
        [Input]
        public string p_tume_cd2_espes { get; set; }

        [DataMember]
        [Input]
        public string p_nctu_cd { get; set; }

        [DataMember]
        [Input]
        public string p_gctu_cd { get; set; }

        [DataMember]
        [Input]
        public float? p_etiq { get; set; }


        #endregion

        #region Argumentos de Saída

        [DataMember]
        [Output]
        public string p_dados { get; set; }

        [DataMember]
        [Output]
        public string p_caminho { get; set; }

        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }

        #endregion

    }
}
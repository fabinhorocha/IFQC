using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class GerarDadosEtiquetaSRQModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public string p_obra { get; set; }

        [DataMember]
        [Input]
        public string p_linha { get; set; }

        [DataMember]
        [Input]
        public string p_entre { get; set; }

        [DataMember]
        [Input]
        public string p_subitem { get; set; }

        [DataMember]
        [Input]
        public string p_tire_cd { get; set; }

        [DataMember]
        [Input]
        public string p_tire_tp_rev { get; set; }

        [DataMember]
        [Input]
        public int p_dtaa { get; set; }

        [DataMember]
        [Input]
        public string p_cdfa { get; set; }

        [DataMember]
        [Input]
        public int p_nrse { get; set; }

        [DataMember]
        [Input]
        public int? p_peso { get; set; }

        [DataMember]
        [Input]
        public int? p_comp { get; set; }

        [DataMember]
        [Input]
        public string p_tume_pe { get; set; }

        [DataMember]
        [Input]
        public string p_tume_co { get; set; }

        [DataMember]
        [Input]
        public DateTime? p_dt_rev { get; set; }

        [DataMember]
        [Input]
        public float p_etiq { get; set; }


        #endregion


        #region Argumentos de Saída

        [DataMember]
        [Output]
        public string p_dados { get; set; }

        [DataMember]
        [Output]
        public string p_caminho { get; set; }

        #endregion

    }
}
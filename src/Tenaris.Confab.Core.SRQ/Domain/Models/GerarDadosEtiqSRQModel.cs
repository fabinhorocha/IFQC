using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class GerarDadosEtiqSRQModel : BaseModel
    {
        #region Entrada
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
        public int p_dtaa { get; set; }
        [DataMember]
        [Input]
        public string p_cdfa { get; set; }
        [DataMember]
        [Input]
        public int p_nrse { get; set; }
        [DataMember]
        [Input]
        public double p_peso { get; set; }
        [DataMember]
        [Input]
        public double p_comp { get; set; }
        [DataMember]
        [Input]
        public string p_tume_pe { get; set; }
        [DataMember]
        [Input]
        public string p_tume_co { get; set; }
        [DataMember]
        [Input]
        public DateTime p_dt_rev { get; set; }
        [DataMember]
        [Input]
        public int p_etiq { get; set; }
        #endregion

        #region Saída
        [DataMember]
        [Output]
        public string p_dados { get; set; }
        [DataMember]
        [Output]
        public string p_caminho { get; set; }
        #endregion
    }
}
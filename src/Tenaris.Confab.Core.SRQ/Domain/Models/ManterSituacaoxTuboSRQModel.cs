using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class ManterSituacaoxTuboSRQModel : BaseModel
    {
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
        public int? p_tdca_sit_tubo { get; set; }

        [DataMember]
        [Input]
        public string p_cada_sit_tubo { get; set; }

        [DataMember]
        [Input]
        public string p_codigo_inclusao { get; set; }

        [DataMember]
        [Input]
        public string p_codigo_alteracao { get; set; }
    }
}
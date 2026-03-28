
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class RecuperarDadosInstrumentoModel : BaseModel
    {
        [DataMember]
        [Input]
        public string p_cd_instrum { get; set; }

        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        [DataMember]
        [Output]
        public string p_descr_instrum { get; set; }

        [DataMember]
        [Output]
        public string p_dt_prox_calib { get; set; }
    }
}

using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class AtualizarQualPessoalModel : BaseModel
    {
        [DataMember]
        [Input]
        public string p_cd_qualif { get; set; }

        [DataMember]
        [Input]
        public int? p_codigo { get; set; }

        [DataMember]
        [Input]
        public string p_dt_venc_qual { get; set; }

        [DataMember]
        [Input]
        public string p_orig_qual { get; set; }


    }
}
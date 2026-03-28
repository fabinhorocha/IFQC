
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class ConsultarPostoLiberadoModel : BaseModel
    {

        [DataMember]
        [Input]
        public int? p_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_posto { get; set; }


        [DataMember]
        [Output]
        public string p_liberado { get; set; }
    }
}
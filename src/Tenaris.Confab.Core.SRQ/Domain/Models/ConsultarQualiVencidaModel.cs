using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class ConsultarQualiVencidaModel : BaseModel
    {

        [DataMember]
        [Input]
        public int? p_dtaa { get; set; }

        [DataMember]
        [Input]
        public string p_cdfa { get; set; }

        [DataMember]
        [Input]
        public int? p_nrse { get; set; }

        [DataMember]
        [Input]
        public string p_lopr { get; set; }

        [DataMember]
        [Input]
        public string p_potr { get; set; }

        [DataMember]
        [Input]
        public int? p_codigo { get; set; }

    }
}
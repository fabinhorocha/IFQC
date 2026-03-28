using System.Runtime.Serialization;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.ExternalTraceability
{
    [DataContract]
    public class RetornaPIEExModel : BaseModel
    {
        [DataMember]
        public string p_pie_cd { get; set; }

        [DataMember]
        public int? p_pie_cd_rev { get; set; }
    }
}
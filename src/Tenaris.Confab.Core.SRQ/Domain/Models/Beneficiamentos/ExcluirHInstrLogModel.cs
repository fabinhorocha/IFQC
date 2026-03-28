using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ExcluirHInstrLogModel : BaseModel
    {
        [DataMember]
        [Input]
        public float? p_hinstrlog_seq { get; set; }
    }
}
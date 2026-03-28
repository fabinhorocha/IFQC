using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ExcluirHLogDefeitosModel : BaseModel
    {
        [DataMember]
        [Input]
        public float? p_hdrl_seq { get; set; }
    }
}
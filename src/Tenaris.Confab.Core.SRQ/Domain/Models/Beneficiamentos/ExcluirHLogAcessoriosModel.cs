using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ExcluirHLogAcessoriosModel : BaseModel
    {
        [DataMember]
        [Input]
        public float? p_hal_seq { get; set; }
    }
}
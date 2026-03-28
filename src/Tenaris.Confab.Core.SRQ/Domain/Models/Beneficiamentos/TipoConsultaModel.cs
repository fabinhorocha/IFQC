using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class TipoConsultaModel : BaseModel
    {
        [DataMember]
        [Input]
        public string p_tipo { get; set; }


    }
}
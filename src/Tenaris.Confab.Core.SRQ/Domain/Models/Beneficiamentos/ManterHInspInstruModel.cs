using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterHInspInstruModel : BaseModel
    {

        [DataMember]
        [Input]
        public double p_hiex_seq { get; set; }

        [DataMember]
        [Input]
        public string p_inst_cd_instrument { get; set; }


    }
}
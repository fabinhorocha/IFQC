using System.Runtime.Serialization;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ExisteSituacaoProducaoModel : BaseModel
    {
        [DataMember]
        public string p_empr_cd { get; set; }

        [DataMember]
        public string p_situacao { get; set; }

        [DataMember]
        public string p_declara { get; set; }


    }
}
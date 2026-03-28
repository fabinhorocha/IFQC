
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ExcluirSituacaoModel : BaseModel
    {
        [DataMember]
        [Input]
        public string p_tubo_dt_aa { get;set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_sit_tubo { get; set; }
    }
}
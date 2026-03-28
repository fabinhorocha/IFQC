using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.InspecaoEnsaio
{
    [DataContract]
    public class RemoverSelecaoInspecaoModel : BaseModel
    {
        [DataMember]
        [Input]
        public float? p_sqfi_seq { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_nr_se { get; set; }
    }
}
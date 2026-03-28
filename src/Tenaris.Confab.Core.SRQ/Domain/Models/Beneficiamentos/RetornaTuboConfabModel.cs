using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class RetornaTuboConfabModel : BaseModel
    {

        [DataMember]
        [Input]
        public string p_tubo_nr_tb_terc { get; set; }

        [DataMember]
        [Output]
        public int? p_tubo_dt_aa { get; set; }

        [DataMember]
        [Output]
        public string p_tubo_cd_fa { get; set; }


        [DataMember]
        [Output]
        public int? p_tubo_nr_se { get; set; }

    }
}
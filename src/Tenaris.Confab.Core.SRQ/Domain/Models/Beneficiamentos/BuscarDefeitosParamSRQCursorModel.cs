using System.Runtime.Serialization;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class BuscarDefeitosParamSRQCursorModel : BaseModel
    {

        [DataMember]
        public decimal PADE_ID { get;set; }

        [DataMember]
        public string OTDE_CD { get; set; }

        [DataMember]
        public string OTDE_DESCR { get; set; }

        [DataMember]
        public int TDCA_CD_TP_DEFEITO { get; set; }

        [DataMember]
        public string CADA_CD_TP_DEFEITO { get; set; }

        [DataMember]
        public string PARAMETRIZACAO { get; set; }

    }
}
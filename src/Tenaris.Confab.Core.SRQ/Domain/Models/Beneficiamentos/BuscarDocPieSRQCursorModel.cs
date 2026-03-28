using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class BuscarDocPieSRQCursorModel : BaseModel
    {
        [DataMember]
        public int? LOTE { get; set; }

        [DataMember]
        public string PIE_CD { get; set; }

        [DataMember]
        public int PIE_CD_REV { get; set; }

        [DataMember]
        public string EMPR_CD { get; set; }

        [DataMember]
        public string FABR_CD { get; set; }

        [DataMember]
        public string TIPO_PIE { get; set; }

        [DataMember]
        public string LINK_PIE { get; set; }

        [DataMember]
        public long PIE_SEQ { get; set; }

        [DataMember]
        public string APLI_NR_OBRA { get; set; }

        [DataMember]
        public string APLI_NR_LINHA { get; set; }

        [DataMember]
        public string APLI_CT_ENTRE { get; set; }
        

    }
}

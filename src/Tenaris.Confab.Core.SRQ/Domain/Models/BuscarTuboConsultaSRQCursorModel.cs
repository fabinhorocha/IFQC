using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarTuboConsultaSRQCursorModel
    {
        [DataMember]
        public string TUBO_NR_TB_TERC { get; set; }

        [DataMember]
        public int TUBO_DT_AA { get; set; }

        [DataMember]
        public string TUBO_CD_FA { get; set; }

        [DataMember]
        public int TUBO_NR_SE { get; set; }        


    }
}

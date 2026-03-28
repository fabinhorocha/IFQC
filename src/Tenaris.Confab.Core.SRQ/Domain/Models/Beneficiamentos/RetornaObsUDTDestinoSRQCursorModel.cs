using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class RetornaObsUDTDestinoSRQCursorModel : BaseModel
    {

        [DataMember]
        public DateTime OBSU_DT { get; set; }

        [DataMember]
        public string ORIGEM { get; set; }

        [DataMember]
        public string OBSU_OBSERVACAO { get; set; }

        [DataMember]
        public string POTR_NM { get; set; }



    }
}

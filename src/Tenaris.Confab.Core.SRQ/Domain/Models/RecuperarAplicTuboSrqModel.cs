using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class RecuperarAplicTuboSrqModel : BaseModel
    {

        [DataMember]
        [Input]
        public int P_ANO { get; set; }

        [DataMember]
        [Input]
        public string P_FAB { get; set; }

        [DataMember]
        [Input]
        public int P_SEQ { get; set; }

        [DataMember]
        [Output]
        public string P_OBRA { get; set; }

        [DataMember]
        [Output]
        public string P_LINHA { get; set; }

        [DataMember]
        [Output]
        public string P_ENTREGA { get; set; }

    }
}

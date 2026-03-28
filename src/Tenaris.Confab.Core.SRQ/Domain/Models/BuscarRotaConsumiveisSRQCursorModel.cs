using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.DataContracts;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarRotaConsumiveisSRQCursorModel
    {
        [DataMember]
        public string CADA_CD_TP_CONSUMIVEL { get; set; }

        [DataMember]
        public string CADA_DESCR { get; set;}
    }
}

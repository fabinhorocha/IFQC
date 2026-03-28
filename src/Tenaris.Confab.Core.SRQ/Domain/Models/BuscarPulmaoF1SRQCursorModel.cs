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
    public class BuscarPulmaoF1SRQCursorModel
    {
        [DataMember]
        public string pulm_cd { get; set; }

        [DataMember]
        public string pulm_descr { get; set;}
    }
}

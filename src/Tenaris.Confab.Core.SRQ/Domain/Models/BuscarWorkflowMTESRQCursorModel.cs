using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarWorkflowMTESRQCursorModel
    {
        [DataMember]
        public float MTEW_CD { get; set; }

        [DataMember]
        public int MTEW_REV { get; set; }

        [DataMember]
        public string CADA_DESCR { get; set; }

        [DataMember]
        public string MTEW_PROCESSO_DESCR { get; set; }
      


    }
}

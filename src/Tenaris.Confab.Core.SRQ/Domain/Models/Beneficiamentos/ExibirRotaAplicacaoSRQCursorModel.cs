using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ExibirRotaAplicacaoSRQCursorModel : BaseModel
    {
        [DataMember]
        public int ROPO_SEQ_ORDEM { get; set; }

        [DataMember]
        public string ROPO_IN_OBRIGATORIO { get; set; }

        [DataMember]
        public string POTR_CD { get; set; }

        [DataMember]
        public string POTR_NM { get; set; }

        [DataMember]
        public decimal SEL { get; set; }
        

    }
}

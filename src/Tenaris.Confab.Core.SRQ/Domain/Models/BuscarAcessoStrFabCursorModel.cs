using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarAcessoStrFabCursorModel
    {
        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        public string DESCRICAO { get; set; }
       

    }
}

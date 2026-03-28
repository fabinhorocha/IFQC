using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class RegistrarObsModel
    {
        public string P_POTR_CD { get; set; }

        public string P_OBSU_OBSERVACAO { get; set; }

        public string P_POTR_CD_DESTINO { get; set; }
    }
}

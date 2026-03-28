using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class HabilitarConsumSRQModel
    {
        public string AIS_EMPR_CD { get; set; }

        public string AIS_FABR_CD { get; set; }

        public int AIN_TDCA_CD_TP_FABRICA { get; set; }

        public string AIS_CADA_CD_TP_FABRICA { get; set; }

        public string AIS_TIPR_CD { get; set; }

        public int AIN_TDCA_CD_SUPERFICIE { get; set; }

        public string AIS_CADA_CD_SUPERFICIE { get; set; }

        public string AIS_LOPR_CD { get; set; }

        public string AIS_APLI_NR_OBRA { get; set; }

        public string AIS_APLI_NR_LINHA { get; set; }

        public string AIS_APLI_CT_ENTRE { get; set; }

        public string AIS_POTR_CD { get; set; }
    }
}

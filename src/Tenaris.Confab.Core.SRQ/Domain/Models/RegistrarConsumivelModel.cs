using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class RegistrarConsumivelModel
    {
        public string p_cada_cd_fornec_consumivel { get; set; }
        public string p_cada_cd_tp_consumivel { get; set; }
        public string p_cod_material { get; set; }
        public string p_lpco_lote_material { get; set; }
        public string p_tume_cd { get; set; }
        public float? p_lpco_qtde { get; set; }
    }
}

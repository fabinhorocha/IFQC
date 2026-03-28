using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class DadosPadraoTuboModel
    {
        public string p_usuario { get; set; }
        public int p_tubo_dt_aa { get; set; }
        public string p_tubo_cd_fa { get; set; }
        public int p_tubo_nr_se { get; set; }
        public string p_apli_nr_obra { get; set; }
        public string p_apli_nr_linha { get; set; }
        public string p_apli_ct_entre { get; set; }
        public string p_empr_cd { get; set; }
        public string p_fabr_cd { get; set; }
        public string p_cada_cd_tp_fabrica { get; set; }
        public int p_tdca_cd_tp_fabrica { get; set; }
        public string p_tipr_cd { get; set; }
        public string p_cada_cd_superficie { get; set; }
        public int p_tdca_cd_superficie { get; set; }
        public string p_potr_cd { get; set; }
        public string p_olar_patio { get; set; }
        public int? p_olar_quadra { get; set; }
        public int? p_olar_lote { get; set; }
    }
}

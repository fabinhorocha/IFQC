using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class RegistrarInspecaoModel
    {
        public string p_empr_cd { get; set; }

        public string p_fabr_cd { get; set; }

        public string p_cada_cd_tp_fabrica { get; set; }

        public string p_tipr_cd { get; set; }

        public string p_cada_cd_superficie { get; set; }

        public string p_potr_cd { get; set; }

        public string? p_pie_cd { get; set; }

        public int p_pie_cd_rev { get; set; }

        public long p_inpr_seq { get; set; }

        public long? p_infr_seq { get; set; }

        public float? p_ietu_qt_verificada { get; set; }

        public string? p_ietu_in_result { get; set; }

        public string? p_ignorar_valor { get; set; }

        public string? p_hiex_anexo { get; set; }

        public string? inpr_descr { get; set; }

        public double p_hiex_seq { get; set; }

        public string? p_hiex_anexo_out { get; set; }

        public List<string> p_instrumentos { get; set; }

        public List<RegistrarDefeitoModel> p_defeitos { get; set; }

    }
}

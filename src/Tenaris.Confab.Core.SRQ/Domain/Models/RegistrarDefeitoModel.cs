using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class RegistrarDefeitoModel
    {
        public string p_acao { get; set; }

        public float? p_rpef_seq { get; set; }

        public int? p_seq_defeito { get; set; }

        public string p_sinete { get; set; }

        public string p_operador { get; set; }

        public string p_posto { get; set; }
       
        public int? p_dits_nr { get; set; }       

        public string p_otde_cd { get; set; }

        public int? p_dits_pos_def { get; set; }

        public int? p_dits_ext_def { get; set; }

        public string p_dits_descr_def { get; set; }

        public int? p_dits_prof_def { get; set; }

        public string p_cada_cd_motivo { get; set; }

        public string p_cada_cd_tp_solda { get; set; }

        public int? p_intu_nr { get; set; }

    }
}
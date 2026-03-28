using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterUsuXInspecaoSRQModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_fabr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string p_tipr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_pie_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_pie_cd_rev { get; set; }

        [DataMember]
        [Input]
        public int? p_inpr_seq { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_freq { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_insp { get; set; }

        [DataMember]
        [Input]
        public string p_usuario { get; set; }

        [DataMember]
        [Input]
        public string p_opcao { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_nr_se { get; set; }        



        #endregion

        #region Argumentos de saída
        [DataMember]
        [Output]
        public string p_usuario_retorno { get; set; }


        #endregion

    }
}

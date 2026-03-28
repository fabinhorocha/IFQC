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
    public class GerarMTEModel : BaseModel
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
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_mte { get; set; }

        [DataMember]
        [Input]
        public int? p_mtew_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_pendencia { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_obra_dest { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha_dest { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre_dest { get; set; }        


        #endregion

        #region Argumentos de saída
        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }


        #endregion

    }
}

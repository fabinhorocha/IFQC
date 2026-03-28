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
    public class RegistrarTuboPulmaoModel : BaseModel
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
        public int p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_pulm_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_pendencia { get; set; }

        [DataMember]
        [Input]
        public string p_olar_patio { get; set; }

        [DataMember]
        [Input]
        public int? p_olar_quadra { get; set; }

        [DataMember]
        [Input]
        public int? p_olar_lote { get; set; }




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

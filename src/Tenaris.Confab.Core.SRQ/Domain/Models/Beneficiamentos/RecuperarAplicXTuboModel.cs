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
    public class RecuperarAplicXTuboModel : BaseModel
    {
        #region Argumentos de Entrada

        [DataMember]
        [Input]
        public int p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_nr_se { get; set; }


        #endregion

        #region Argumentos de saída

        [DataMember]
        [Output]
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Output]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        [Output]
        public string p_apli_ct_entre { get; set; }


        #endregion

    }
}

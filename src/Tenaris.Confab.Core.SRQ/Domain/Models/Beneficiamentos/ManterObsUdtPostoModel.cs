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
    public class ManterObsUdtPostoModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public string P_EMPR_CD { get; set; }

        [DataMember]
        [Input]
        public string P_FABR_CD { get; set; }

        [DataMember]
        [Input]
        public string P_CADA_CD_TP_FABRICA { get; set; }

        [DataMember]
        [Input]
        public string P_TIPR_CD { get; set; }

        [DataMember]
        [Input]
        public string P_CADA_CD_SUPERFICIE { get; set; }

        [DataMember]
        [Input]
        public string P_POTR_CD { get; set; }

        [DataMember]
        [Input]
        public string P_OBSU_OBSERVACAO { get; set; }

        [DataMember]
        [Input]
        public int P_TUBO_DT_AA { get; set; }

        [DataMember]
        [Input]
        public string P_TUBO_CD_FA { get; set; }

        [DataMember]
        [Input]
        public int P_TUBO_NR_SE { get; set; }

        [DataMember]
        [Input]
        public string P_OPCAO { get; set; }

        [DataMember]
        [Input]
        public string P_CADA_CD_SERVICO { get; set; }

        [DataMember]
        [Input]
        public float P_ORSE_CD { get; set; }

        [DataMember]
        [Input]
        public float P_ORSE_REV { get; set; }

        #endregion

        #region Argumentos de saída

        [DataMember]
        [Output]
        public float P_OBSU_SEQ { get; set; }

        [DataMember]
        [Output]
        public float? P_RET_COD { get; set; }

        [DataMember]
        [Output]
        public string P_RET_MSG { get; set; }


        #endregion

    }
}

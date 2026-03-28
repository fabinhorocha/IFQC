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
    public class ManterObsUdtPostoDestinoModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public float P_OBSU_SEQ { get; set; }

        [DataMember]
        [Input]
        public string P_POTR_CD_DESTINO { get; set; }

        [DataMember]
        [Input]
        public string P_OPCAO { get; set; }
        

        #endregion

        #region Argumentos de saída

        [DataMember]
        [Output]
        public float? P_RET_COD { get; set; }

        [DataMember]
        [Output]
        public string P_RET_MSG { get; set; }


        #endregion

    }
}

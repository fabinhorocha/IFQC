using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class RecuperarTuboConfabModel : BaseModel
    {
        #region Argumentos de Entrada

        [DataMember]
        [Input]
        public string P_URC_VALIDAR { get; set; }

        #endregion

        #region Argumentos de Saída

        [DataMember]
        [Output]
        public int? PO_TUBO_DT_AA { get; set; }

        [DataMember]
        [Output]
        public string PO_TUBO_CD_FA { get; set; }

        [DataMember]
        [Output]
        public int? PO_TUBO_NR_SE { get; set; }

        [DataMember]
        [Output]
        public string P_URC_VALIDADO { get; set; }

        [DataMember]
        [Output]
        public double? P_RETORNO { get; set; }

        [DataMember]
        [Output]
        public string P_TIPO { get; set; }

        #endregion

    }
}
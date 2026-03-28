using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterHInspAnexoModel : BaseModel
    {

        #region Argumentos de Entrada

        [DataMember]
        [Input]
        public string p_hiex_anexo { get; set; }

        [DataMember]
        [Input]
        public float? p_hiex_seq { get; set; }

        #endregion

        #region Argumentos de Saída

        [DataMember]
        [Output]
        public string p_hiex_anexo_out { get; set; }

        #endregion
    }
}
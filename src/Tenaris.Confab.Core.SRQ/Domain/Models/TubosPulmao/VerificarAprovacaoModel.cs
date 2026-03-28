using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.TubosPulmao
{
    [DataContract]
    public class VerificarAprovacaoModel : BaseModel
    {
        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public float? p_tp_seq { get; set; }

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

    }
}
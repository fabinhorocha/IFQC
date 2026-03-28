using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ValidarbalancaITAutm : BaseModel
    {

        #region Argumentos de Entrada
        [DataMember]
        [Input]
        public string ais_empr_cd { get; set; }

        [DataMember]
        [Input]
        public string ais_fabr_cd { get; set; }

        [DataMember]
        [Input]
        public string ais_cada_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string ais_tipr_cd { get; set; }

        [DataMember]
        [Input]
        public string ais_cada_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public int ain_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string ais_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int ain_tubo_nr_se { get; set; }

        #endregion

        #region Argumentos de saída
        [DataMember]
        [Output]
        public float? aon_ret { get; set; }

        [DataMember]
        [Output]
        public string aos_msg { get; set; }


        #endregion

    }
}
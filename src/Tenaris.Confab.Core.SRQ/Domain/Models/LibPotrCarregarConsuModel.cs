using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class LibPotrCarregarConsuModel : BaseModel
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
        public int? ain_tdca_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string ais_cada_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string ais_tipr_cd { get; set; }

        [DataMember]
        [Input]
        public int? ain_tdca_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public string ais_cada_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public string ais_lopr_cd { get; set; }

        [DataMember]
        [Input]
        public string ais_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string ais_apli_nr_linha { get; set; }

        [DataMember]
        [Input]
        public string ais_apli_ct_entre { get; set; }

        [DataMember]
        [Input]
        public string ais_potr_cd { get; set; }
       

        [DataMember]
        [Input]
        public string ais_cama_cd_srq { get; set; }

        [DataMember]
        [Input]
        public int? ain_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string ais_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? ain_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public DateTime? aid_liberacao { get; set; }

        #endregion

        #region Argumentos de Saida

        [DataMember]
        [Output]
        public float? ain_retcod { get; set; }

        [DataMember]
        [Output]
        public string ais_retmsg { get; set; }

        #endregion

    }
}
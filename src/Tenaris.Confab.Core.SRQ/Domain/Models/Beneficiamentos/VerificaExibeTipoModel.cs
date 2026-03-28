
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class VerificaExibeTipoModel : BaseModel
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
        public int? p_exibe { get; set; }

        [DataMember]
        [Output]
        public string p_descricao { get; set; }

        [DataMember]
        [Output]
        public string p_cada_cd_tp_udt { get; set; }

        [DataMember]
        [Output]
        public string p_cada_cd_subtipo { get; set; }


        #endregion

    }
}
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ValidarListaAcessorioModel : BaseModel
    {

        #region Argumentos de entrada

        [DataMember]
        [Input]
        public int? p_udt_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_udt_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_udt_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_fabr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string p_tipr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }

        [DataMember]
        [Input]
        public string p_contorno { get; set; }

        [DataMember]
        [Input]
        public string p_ignorar_posto { get; set; }



        #endregion

        #region Argumentos de saída

        [DataMember]
        [Input]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Input]
        public string p_ret_msg { get; set; }
        #endregion

    }
}
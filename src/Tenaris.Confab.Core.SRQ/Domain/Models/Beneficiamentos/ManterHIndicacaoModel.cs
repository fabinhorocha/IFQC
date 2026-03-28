using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ManterHIndicacaoModel : BaseModel
    {
        #region Argumentos de Entrada


        [DataMember]
        [Input]
        public float ? p_hiex_seq { get; set; }

        [DataMember]
        [Input]
        public int? p_hind_posicao { get; set; }

        [DataMember]
        [Input]
        public int? p_hind_extensao { get; set; }

        [DataMember]
        [Input]
        public int? p_hind_profundidade { get; set; }

        [DataMember]
        [Input]
        public int? p_hind_amplitude { get; set; }

        [DataMember]
        [Input]
        public string p_hind_laudo { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_provavel { get; set; }

        [DataMember]
        [Input]
        public string p_hind_laudo_exec_insp { get; set; }

        [DataMember]
        [Input]
        public string p_hind_codigo_exec_insp { get; set; }

        [DataMember]
        [Input]
        public string p_hind_laudo_verif_insp { get; set; }

        [DataMember]
        [Input]
        public string p_hind_codigo_verif_insp { get; set; }

        [DataMember]
        [Input]
        public string p_hind_laudo_n3_insp { get; set; }

        [DataMember]
        [Input]
        public string p_hind_codigo_n3_insp { get; set; }

        [DataMember]
        [Input]
        public int? p_dits_nr { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_motivo { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_solda { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_reclas { get; set; }

        [DataMember]
        [Input]
        public string p_hind_moti_cd { get; set; }

        [DataMember]
        [Input]
        public string p_hind_descr_nconf { get; set; }

        [DataMember]
        [Input]
        public string p_hind_disp_prod_nok { get; set; }

        [DataMember]
        [Input]
        public string p_hind_acao_corretiva { get; set; }


        #endregion

        #region Argumentos de saída        

        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }


        #endregion
    }
}
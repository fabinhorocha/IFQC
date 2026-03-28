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
    public class ConsitirUdtBeneficiamentoSRQModel : BaseModel
    {

        #region Argumentos de Entrada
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
        public int p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_qt_kg { get; set; } = null;

        [DataMember]
        [Input]
        public int? p_tubo_qt_mm_co { get; set; } = null;

        [DataMember]
        [Input]
        public string p_tipo_acao { get; set; }

        [DataMember]
        [Input]
        public float p_resposta_operador { get; set; } = 0;

        [DataMember]
        [Input]
        public float p_matricula_contorno { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_senha_contorno { get; set; } = "";

        [DataMember]
        [Input]
        public float p_matricula_contorno_dimens { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_senha_contorno_dimens { get; set; }

        [DataMember]
        [Input]
        public int? p_udt_dt_aa_principal { get; set; } = null;

        [DataMember]
        [Input]
        public string p_udt_cd_fa_principal { get; set; } = null;

        [DataMember]
        [Input]
        public int? p_udt_nr_se_principal { get; set; } = null;

        #endregion

        #region Argumentos de saída
        [DataMember]
        [Output]
        public string p_erro_dimensional { get; set; }

        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }

        [DataMember]
        [Output]
        public float? p_question { get; set; }

        [DataMember]
        [Output]
        public float? p_numero_resposta { get; set; }

        #endregion

    }
}

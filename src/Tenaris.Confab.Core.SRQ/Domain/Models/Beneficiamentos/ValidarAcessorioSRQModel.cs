using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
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
    public class ValidarAcessorioSRQModel : BaseModel
    {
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
        public string p_cada_cd_tp_udt { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_extrem_aplic { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_subtipo_aplic { get; set; }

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
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }


        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }


        [DataMember]
        [Input]
        public float p_opcao { get; set; }


        [DataMember]
        [Input]
        public string p_contorno { get; set; }


        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }


        [DataMember]
        [Output]
        public string p_tubo_nr_tb_terc { get; set; }

        [DataMember]
        [Output]
        public float p_tubo_qt_diam { get; set; }

        [DataMember]
        [Output]
        public float p_tubo_qt_mm_espes { get; set; }

        [DataMember]
        [Output]
        public string p_gctu_cd { get; set; }

        [DataMember]
        [Output]
        public float p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }

    }
}

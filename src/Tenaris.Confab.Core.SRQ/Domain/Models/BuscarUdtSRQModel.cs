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

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarUdtSRQModel : BaseModel
    {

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
        public string p_empr_cd_atual { get; set; }

        [DataMember]
        [Input]
        public string p_centro_cd_atual { get; set; }

        [DataMember]
        [Input]
        public string p_deposito_cd_atual { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_qt_kg { get; set; } = -1;

        [DataMember]
        [Input]
        public int p_tubo_qt_mm_co { get; set; } = -1;

        [DataMember]
        [Input]
        public float p_tubo_qt_diam { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_tume_cd1_diam { get; set; }

        [DataMember]
        [Input]
        public float p_tubo_qt_mm_espes { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_tume_cd2_espes { get; set; }

        [DataMember]
        [Input]
        public string p_olar_patio { get; set; }

        [DataMember]
        [Input]
        public int p_olar_quadra { get; set; } = -1;

        [DataMember]
        [Input]
        public int p_olar_lote { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_tubo_org_fabric { get; set; }

        [DataMember]
        [Input]
        public float p_pali_nr { get; set; } = -1;

        [DataMember]
        [Input]
        public int p_pali_rev { get; set; } = -1;

        [DataMember]
        [Input]
        public int p_tdca_cd_tp_udt { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_cada_cd_tp_udt { get; set; }

        [DataMember]
        [Input]
        public int p_tdca_cd_subtipo { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_cada_cd_subtipo { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_nr_tb_terc { get; set; }

        [DataMember]
        [Input]
        public string p_nctu_cd { get; set; }

        [DataMember]
        [Input]
        public string p_gctu_cd { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_ordem_fabric_terc { get; set; }

        [DataMember]
        [Input]
        public string p_dt_emissao_nf_inicio { get; set; }

        [DataMember]
        [Input]
        public string p_dt_emissao_nf_final { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_nr_nf { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_dt_recebe_inicio { get; set; }

        [DataMember]
        [Input]
        public string p_dt_recebe_final { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_lote_sap { get; set; }

        [DataMember]
        [Input]
        public string p_cod_material_sap { get; set; }

        [DataMember]
        [Input]
        public string p_pali_nr_terc { get; set; }

        [DataMember]
        [Input]
        public string p_pali_rev_terc { get; set; }

        [DataMember]
        [Input]
        public string p_cequ_cd_terc { get; set; }

        [DataMember]
        [Input]
        public string p_cequ_rev_terc { get; set; }

        [DataMember]
        [Input]
        public string p_corr_cd_terc { get; set; }

        [DataMember]
        [Input]
        public string p_usin_cd_terc { get; set; }

        [DataMember]
        [Input]
        public string p_dt_nasc_inicio { get; set; }

        [DataMember]
        [Input]
        public string p_dt_nasc_final { get; set; }

        [DataMember]
        [Input]
        public string p_codigo_operacao_tipo { get; set; }

        [DataMember]
        [Input]
        public string p_codigo_operacao { get; set; }

        [DataMember]
        [Input]
        public string p_dt_operacao_tipo { get; set; }

        [DataMember]
        [Input]
        public string p_dt_operacao_inicio { get; set; }

        [DataMember]
        [Input]
        public string p_dt_operacao_final { get; set; }

        [DataMember]
        [Input]
        public int p_tdca_cd_caixa { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_cada_cd_caixa { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_dt_aa_orig { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_tubo_cd_fa_orig { get; set; }

        [DataMember]
        [Input]
        public int p_tubo_nr_se_orig { get; set; } = -1;

        [DataMember]
        [Input]
        public float p_tubo_qt_diam_coup { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_tume_cd3_diam_coup { get; set; }

        [DataMember]
        [Input]
        public float p_tubo_qt_espes_coup { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_tume_cd4_espes_coup { get; set; }

        [DataMember]
        [Input]
        public int p_tdca_cd_tp_extremi { get; set; } = -1;

        [DataMember]
        [Input]
        public string p_cada_cd_tp_extremi { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_sit_tubo { get; set; }

        [DataMember]
        [Input]
        public float p_opcao_ret { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<BuscarUdtSRQCursorModel> CursorResult { get; set; }


        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                CursorResult = new List<BuscarUdtSRQCursorModel>();
                OracleDataReader reader = p_cursor_out.GetDataReader();
                while (reader.Read())
                {
                    var model = new BuscarUdtSRQCursorModel();
                    foreach (var p in model.GetType().GetProperties())
                    {
                        p.SetValue(model, reader[p.Name] == null || reader[p.Name].ToString() == "" ? null : reader[p.Name], null);
                    }

                    CursorResult.Add(model);
                }
            }

        }
    }
}

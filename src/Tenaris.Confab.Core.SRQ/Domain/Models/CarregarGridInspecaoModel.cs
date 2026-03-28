using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class CarregarGridInspecaoModel :BaseModel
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
        public string p_pie_cd { get; set; }

        [DataMember]
        [Input]
        public int? p_pie_cd_rev { get; set; }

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


        #endregion

        #region Argumentos de saída

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<CarregarGridInspecaoCursorModel> CursorResult { get; set; }


        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                CursorResult = new List<CarregarGridInspecaoCursorModel>();
                OracleDataReader reader = p_cursor_out.GetDataReader();
                while (reader.Read())
                {
                    var model = new CarregarGridInspecaoCursorModel();
                    foreach (var p in model.GetType().GetProperties())
                    {
                        p.SetValue(model, reader[p.Name] == null || reader[p.Name].ToString() == "" ? null : reader[p.Name], null);
                    }

                    CursorResult.Add(model);
                }
            }

        }


        [DataMember]
        [Output]
        public float? p_ret_cod { get; set; }

        [DataMember]
        [Output]
        public string p_ret_msg { get; set; }


        #endregion

    }
}
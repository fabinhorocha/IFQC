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
    public class RecuperarAcessorioSRQModel : BaseModel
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



        #endregion

        #region Argumentos de saída

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }

        [DataMember]
        public List<RecuperarAcessorioSRQCursorModel> CursorResult { get; set; }

        public override void PopulateCursor()
        {

            if (p_cursor_out != null)
            {
                CursorResult = new List<RecuperarAcessorioSRQCursorModel>();
                OracleDataReader reader = p_cursor_out.GetDataReader();
                while (reader.Read())
                {

                    var model = new RecuperarAcessorioSRQCursorModel();
                    foreach (var p in model.GetType().GetProperties())
                    {
                        p.SetValue(model, reader[p.Name] == null || reader[p.Name].ToString() == "" ? null : reader[p.Name], null);
                    }

                    CursorResult.Add(model);
                }
            }
        }



        #endregion

    }
}

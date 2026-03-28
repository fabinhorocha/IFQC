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
    public class BuscarTrackingSRQModel : BaseModel
    {
        [DataMember]
        [Input]
        public int? p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_obra { get; set; }

        [DataMember]
        [Input]
        public string p_linha { get; set; }

        [DataMember]
        [Input]
        public string p_entrega { get; set; }

        [DataMember]
        [Input]
        public string p_lopr_cd { get; set; }

        [DataMember]
        [Input]
        public float? p_pali { get; set; }

        [DataMember]
        [Input]
        public float? p_aviso_lib { get; set; }

        [DataMember]
        [Input]
        public float? p_certi_qual { get; set; }

        [DataMember]
        [Input]
        public float? p_tipo { get; set; }

        [DataMember]
        [Input]
        public string p_data_inicio { get; set; }

        [DataMember]
        [Input]
        public string p_data_fim { get; set; }


        [DataMember]
        [Input]
        public float? p_opcao_ret { get; set; }


        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }

        [DataMember]
        public List<BuscarTrackingSRQCursorModel> CursorResult { get; set; }


        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                string objectName = "";
                try
                {
                    CursorResult = new List<BuscarTrackingSRQCursorModel>();
                    OracleDataReader reader = p_cursor_out.GetDataReader();
                    while (reader.Read())
                    {
                        var model = new BuscarTrackingSRQCursorModel();
                        foreach (var p in model.GetType().GetProperties())
                        {
                            objectName = p.Name;
                            p.SetValue(model, reader[p.Name] == null || reader[p.Name].ToString() == "" ? null : reader[p.Name], null);
                        }

                        CursorResult.Add(model);
                    }
                }
                catch (Exception ex)
                {

                    throw new Exception(objectName, ex);

                }
            }

        }
    }
}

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
    public class BuscarPulmaoF1SRQModel : BaseModel
    {
        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_fabr_cd { get; set; }

        [DataMember]
        [Input]
        public float? p_opcao_ret { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }

        [DataMember]
        public List<BuscarPulmaoF1SRQCursorModel> CursorResult { get; set; }


        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                string objectName = "";
                try
                {
                    CursorResult = new List<BuscarPulmaoF1SRQCursorModel>();
                    OracleDataReader reader = p_cursor_out.GetDataReader();
                    while (reader.Read())
                    {
                        var model = new BuscarPulmaoF1SRQCursorModel();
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

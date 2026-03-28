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
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class ManterInspXInstBenefModel : BaseModel
    {

        [DataMember]
        [Input]
        public string p_pie_cd { get; set; }

        [DataMember]
        [Input]
        public string p_usuario { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }

        [DataMember]
        [Input]
        public long p_inpr_seq { get; set; }

        [DataMember]
        [Input]
        public string p_instr_cd { get; set; }

        [DataMember]
        [Input]
        public long? p_infr_seq { get; set; }

        [DataMember]
        [Input]
        public string p_opcao { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<ManterInspXInstBenefCursorModel> CursorResult { get; set; }

        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                CursorResult = new List<ManterInspXInstBenefCursorModel>();
                OracleDataReader reader = p_cursor_out.GetDataReader();
                while (reader.Read())
                {
                    var model = new ManterInspXInstBenefCursorModel();
                    foreach (var p in model.GetType().GetProperties())
                    {
                        p.SetValue(model, reader[p.Name] is DBNull ? null : reader[p.Name], null);
                    }

                    CursorResult.Add(model);
                }
            }

        }
    }
}

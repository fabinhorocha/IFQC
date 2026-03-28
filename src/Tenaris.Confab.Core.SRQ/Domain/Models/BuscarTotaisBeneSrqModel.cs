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
    public class BuscarTotaisBeneSrqModel : BaseModel
    {

        [DataMember]
        [Input]
        public string P_OBRA { get; set; }

        [DataMember]
        [Input]
        public string P_LINHA { get; set; }

        [DataMember]
        [Input]
        public string P_ENTREGA { get; set; }

        [DataMember]
        [Input]
        public string P_EMPR_CD { get; set; }

        [DataMember]
        [Input]
        public string P_FABR_CD { get; set; }

        [DataMember]
        [Input]
        public string P_CADA_CD_TP_FABRICA { get; set; }

        [DataMember]
        [Input]
        public string P_TIPR_CD { get; set; }

        [DataMember]
        [Input]
        public string P_SUPERFICIE { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<BuscarTotaisBeneSrqCursorModel> CursorResult { get; set; }

        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                string objectName = "";
                try
                {

                    CursorResult = new List<BuscarTotaisBeneSrqCursorModel>();
                    OracleDataReader reader = p_cursor_out.GetDataReader();
                    while (reader.Read())
                    {
                        var model = new BuscarTotaisBeneSrqCursorModel();
                        foreach (var p in model.GetType().GetProperties())
                        {
                            objectName = p.Name;
                            p.SetValue(model, reader[p.Name] is DBNull ? null : reader[p.Name], null);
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

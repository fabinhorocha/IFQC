using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class BuscarDefeitosParamSRQModel : BaseModel
    {


        [DataMember]
        [Input]
        public decimal P_PADE_ID { get; set; }

        [DataMember]
        [Input]
        public string P_TIPD_CD { get; set; }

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
        public string P_CADA_CD_SUPERFICIE { get; set; }

        [DataMember]
        [Input]
        public string P_POTR_CD { get; set; }

        [DataMember]
        [Input]
        public int? P_INTU_NR { get; set; }

        [DataMember]
        [Input]
        public string P_VALIDOS { get; set; }

        [DataMember]
        [Input]
        public float P_OPCAO_RET { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<BuscarDefeitosParamSRQCursorModel> CursorResult { get; set; }

        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                string objectName = "";
                try
                {

                    CursorResult = new List<BuscarDefeitosParamSRQCursorModel>();
                    OracleDataReader reader = p_cursor_out.GetDataReader();
                    while (reader.Read())
                    {
                        var model = new BuscarDefeitosParamSRQCursorModel();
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
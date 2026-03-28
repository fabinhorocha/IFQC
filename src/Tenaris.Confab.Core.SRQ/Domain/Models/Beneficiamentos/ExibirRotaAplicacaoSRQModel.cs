using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ExibirRotaAplicacaoSRQModel : BaseModel
    {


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
        public string P_APLI_NR_OBRA { get; set; }

        [DataMember]
        [Input]
        public string P_APLI_NR_LINHA { get; set; }

        [DataMember]
        [Input]
        public string P_APLI_CT_ENTRE { get; set; }


        [DataMember]
        [Input]
        public string P_LOPR_CD { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<ExibirRotaAplicacaoSRQCursorModel> CursorResult { get; set; }

        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                string objectName = "";
                try
                {

                    CursorResult = new List<ExibirRotaAplicacaoSRQCursorModel>();
                    OracleDataReader reader = p_cursor_out.GetDataReader();
                    while (reader.Read())
                    {
                        var model = new ExibirRotaAplicacaoSRQCursorModel();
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
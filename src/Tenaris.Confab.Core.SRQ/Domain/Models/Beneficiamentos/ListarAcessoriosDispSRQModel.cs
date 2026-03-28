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
    public class ListarAcessoriosDispSRQModel : BaseModel
    {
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
        public string p_apli_nr_obra { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre { get; set; }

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
        public string p_codigo_inclusao { get; set; }

        [DataMember]
        [Input]
        public string p_tipo_acao { get; set; }

        [DataMember]
        [Input]
        public string p_contorno { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_subtipo { get; set; }

        [DataMember]
        [Input]
        public string p_ignorar_posto { get; set; }


        [DataMember]
        [Input]
        public float p_opcao_ret { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<ListarAcessoriosDispSRQCursorModel> CursorResult { get; set; }

        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                string objectName = "";
                try
                {

                    CursorResult = new List<ListarAcessoriosDispSRQCursorModel>();
                    OracleDataReader reader = p_cursor_out.GetDataReader();
                    while (reader.Read())
                    {
                        var model = new ListarAcessoriosDispSRQCursorModel();
                        foreach (var p in model.GetType().GetProperties())
                        {
                            objectName = p.Name;
                            p.SetValue(model, reader[p.Name] is DBNull ? null : reader[p.Name], null);
                        }

                        CursorResult.Add(model);
                    }
                }
                catch(Exception ex)
                {

                    throw new Exception(objectName, ex);
                    
                }
            }

        }


    }
}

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
    public class BuscaAcessorioXFabricaSRQModel : BaseModel
    {
        [DataMember]
        [Input]
        public string p_obra { get; set; }

        [DataMember]
        [Input]
        public string p_linha { get; set; }

        [DataMember]
        [Input]
        public string p_entre { get; set; }

        [DataMember]
        [Input]
        public string p_empr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_fabr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_tipr_cd { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_tp_fabrica { get; set; }

        [DataMember]
        [Input]
        public string p_cada_cd_superficie { get; set; }

        [DataMember]
        [Input]
        public float p_opcao_ret { get; set; }

        public ListarAcessoriosDispSRQModel p_listar_acessorios_disp { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        [OutputCursor]
        public OracleRefCursor p_cursor_out { get; set; }


        [DataMember]
        public List<BuscaAcessorioXFabricaSRQCursorModel> CursorResult { get; set; }

        public override void PopulateCursor()
        {
            if (p_cursor_out != null)
            {
                CursorResult = new List<BuscaAcessorioXFabricaSRQCursorModel>();
                OracleDataReader reader = p_cursor_out.GetDataReader();
                while (reader.Read())
                {
                    var model = new BuscaAcessorioXFabricaSRQCursorModel();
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class RecuperarAcessorioSRQCursorModel
    {

        [DataMember]
        public int udt_dt_aa { get; set; }

        [DataMember]
        public string udt_cd_fa { get; set; }

        [DataMember]
        public int udt_nr_se { get; set; }

        [DataMember]
        public string cada_cd_tp_acessorio { get; set; }

        [DataMember]
        public string cada_cd_sub_tp_acessorio { get; set; }

        [DataMember]
        public string cada_descr { get; set; }

        [DataMember]
        public string cada_descr_subtipo { get; set; }

        [DataMember]
        public long? lpac_id { get; set; }

        [DataMember]
        public long? lipo_id { get; set; }


    }
}

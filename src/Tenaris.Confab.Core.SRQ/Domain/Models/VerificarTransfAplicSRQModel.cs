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
    public class VerificarTransfAplicSRQModel : BaseModel
    {

        [DataMember]
        [Input]
        public string p_apli_nr_obra_orig { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha_orig { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre_orig { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_obra_dest { get; set; }

        [DataMember]
        [Input]
        public string p_apli_nr_linha_dest { get; set; }

        [DataMember]
        [Input]
        public string p_apli_ct_entre_dest { get; set; }


        [DataMember]
        [Output]
        public float? p_retorno { get; set; }

        [DataMember]
        [Output]
        public string p_divergencia { get; set; }


    }
}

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
    public class ManterInspXInstBenefCursorModel : BaseModel
    {               

        [DataMember]        
        public int? inpr_seq { get; set; }

        [DataMember]        
        public string inst_cd_instrument { get; set; }

        [DataMember]        
        public int? infr_seq { get; set; }

       

       
    }
}

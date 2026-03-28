using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class BuscaAcessorioXFabricaSRQCursorModel : BaseModel
    {
        [DataMember]
        public string EMPR_CD { get; set; }
        [DataMember]
        public string FABR_CD { get; set; }
        [DataMember]
        public int TDCA_CD_TP_FABRICA { get; set; }
        [DataMember]
        public string CADA_CD_TP_FABRICA { get; set; }
        [DataMember]
        public string TIPR_CD { get; set; }
        [DataMember]
        public int TDCA_CD_SUPERFICIE { get; set; }
        [DataMember]
        public string CADA_CD_SUPERFICIE { get; set; }
        [DataMember]
        public string APLI_NR_OBRA { get; set; }
        [DataMember]
        public string APLI_NR_LINHA { get; set; }
        [DataMember]
        public string APLI_CT_ENTRE { get; set; }
        [DataMember]
        public int TDCA_CD_TP_ACESSORIO { get; set; }
        [DataMember]
        public string CADA_CD_TP_ACESSORIO { get; set; }
        [DataMember]
        public string CADA_DESCR_ACESSORIO { get; set; }
        [DataMember]
        public int TDCA_CD_TP_EXTREMIDADE { get; set; }
        [DataMember]
        public string CADA_CD_TP_EXTREMIDADE { get; set; }
        [DataMember]
        public string CADA_DESCR_EXTREMIDADE { get; set; }
        [DataMember]
        public int TDCA_CD_SUB_TP_ACESS { get; set; }
        [DataMember]
        public string CADA_CD_SUB_TP_ACESS { get; set; }
        [DataMember]
        public int ACFA_QTD_ACESSORIO { get; set; }

    }
}

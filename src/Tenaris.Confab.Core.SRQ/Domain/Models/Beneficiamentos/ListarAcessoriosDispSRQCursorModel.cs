using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class ListarAcessoriosDispSRQCursorModel : BaseModel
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
        public string POTR_CD { get; set; }

        [DataMember]
        public string APLI_NR_OBRA { get; set; }

        [DataMember]
        public string APLI_NR_LINHA { get; set; }

        [DataMember]
        public string APLI_CT_ENTRE { get; set; }

        [DataMember]
        public int TUBO_DT_AA { get; set; }

        [DataMember]
        public string TUBO_CD_FA { get; set; }

        [DataMember]
        public int TUBO_NR_SE { get; set; }

        [DataMember]
        public string TUBO_NR_TB_TERC { get; set; }

        [DataMember]
        public float TUBO_QT_KG { get; set; }

        [DataMember]
        public float TUBO_QT_MM_CO { get; set; }

        [DataMember]
        public float APLI_QT_POL_DIAM { get; set; }

        [DataMember]
        public string TUME_CD1_DIAM { get; set; }

        [DataMember]
        public float? APLI_QT_POL_ESPES { get; set; }

        [DataMember]
        public string TUME_CD2_ESPES { get; set; }

        [DataMember]
        public int TDCA_CD_TP_UDT { get; set; }

        [DataMember]
        public string CADA_CD_TP_UDT { get; set; }

        [DataMember]
        public string TP_UDT { get; set; }
      
        [DataMember] 
        public string CORR_CD_TERC { get; set; }
       
        [DataMember] 
        public decimal PIE_SEQ { get; set; }

        [DataMember] 
        public string PIE_CD { get; set; }

        [DataMember] 
        public int PIE_CD_REV { get; set; }

        [DataMember] 
        public string DESCR_EMPRESA { get; set; }

        [DataMember] 
        public string DESCR_FABRICA { get; set; }

        [DataMember] 
        public string DESCR_TIPO_PROD { get; set; }

        [DataMember] 
        public string DESCR_SUPERFICIE { get; set; }

        [DataMember] 
        public string NORMA { get; set; }

        [DataMember] 
        public string GRAU { get; set; }

        [DataMember] 
        public string OLAR_PATIO { get; set; }

        [DataMember] 
        public int OLAR_QUADRA { get; set; }

        [DataMember] 
        public int OLAR_LOTE { get; set; }      

    }
}

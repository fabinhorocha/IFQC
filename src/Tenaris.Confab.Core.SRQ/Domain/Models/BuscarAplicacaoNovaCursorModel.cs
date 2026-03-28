using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarAplicacaoNovaCursorModel
    {
        [DataMember]
        public float? APLI_QT_PE_TEOR_KG_M_CASING { get; set; }

        [DataMember]
        public float? APLI_TA_TOL_PE_MIN_CASING { get; set; }

        [DataMember]
        public float? APLI_TA_TOL_PE_MAX_CASING { get; set; }

        [DataMember]
        public int? APLI_QT_CO_NOM_CASING { get; set; }

        [DataMember]
        public int? APLI_QT_CO_MIN_CASING { get; set; }

        [DataMember]
        public int? APLI_QT_CO_MAX_CASING { get; set; }

        [DataMember]
        public int? APLI_QT_CO_NOM_TB { get; set; }

        [DataMember]
        public string NCTU_CD { get; set; }

        [DataMember]
        public string GCTU_CD { get; set; }

        [DataMember]
        public float? APLI_QT_POL_DIAM { get; set; }

        [DataMember]
        public float? APLI_QT_POL_ESPES { get; set; }

        [DataMember]
        public string CLI_RAZAO_SOCIAL { get; set; }

        [DataMember]
        public string TUME_CD1_DIAM { get; set; }

        [DataMember]
        public string TUME_CD2_ESPES { get; set; }


    }
}

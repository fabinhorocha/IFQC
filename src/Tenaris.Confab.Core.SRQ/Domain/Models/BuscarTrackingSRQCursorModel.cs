using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.DataContracts;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarTrackingSRQCursorModel
    {
        [DataMember]
        public string EMPR_CD { get; set; }

        [DataMember]
        public string DESCR_EMPRESA { get; set;}

        [DataMember]
        public string FABR_CD { get; set; }

        [DataMember]
        public string DESCR_FABRICA { get; set; }

        [DataMember]
        public int TDCA_CD_TP_FABRICA { get; set; }

        [DataMember]
        public string CADA_CD_TP_FABRICA { get; set; }

        [DataMember]
        public string TIPR_CD { get; set; }

        [DataMember]
        public string DESCR_TIPO_PROD { get; set; }

        [DataMember]
        public int TDCA_CD_SUPERFICIE { get; set; }

        [DataMember]
        public string CADA_CD_SUPERFICIE { get; set; }

        [DataMember]
        public string DESCR_SUPERFICIE { get; set; }

        [DataMember]
        public string POTR_CD { get; set; }

        [DataMember]
        public string NOME_POSTO { get; set; }

        [DataMember]
        public int TUBO_DT_AA { get; set; }

        [DataMember]
        public string TUBO_CD_FA { get; set; }

        [DataMember]
        public int TUBO_NR_SE { get; set; }

        [DataMember]
        public DateTime? DT_LIBERACAO { get; set; }

        [DataMember]
        public string SITUACAO_UDT { get; set; }

        [DataMember]
        public string MATRI_FUNC { get; set; }

        [DataMember]
        public string NOME_FUNC { get; set; }

        [DataMember]
        public string CODIGO_EXCLUSAO { get; set; }

        [DataMember]
        public DateTime? DATA_EXCLUSAO { get; set; }

        [DataMember]
        public string MTES_CD { get; set; }

        [DataMember]
        public string MTES_REV { get; set; }

        [DataMember]
        public string LOPR_CD2 { get; set; }

        [DataMember]
        public DateTime? DATA_BLOQUEIO { get; set; }

        [DataMember]
        public string NOME_FUNC_EXCLUSAO { get; set; }

        [DataMember]
        public string TUBO_URC { get; set; }
    }
}

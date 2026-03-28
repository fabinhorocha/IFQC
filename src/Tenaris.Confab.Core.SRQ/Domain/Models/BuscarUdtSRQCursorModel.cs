using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarUdtSRQCursorModel
    {
        [DataMember]
        public int TUBO_DT_AA { get; set; }
        [DataMember]
        public string TUBO_CD_FA { get; set; }
        [DataMember]
        public int TUBO_NR_SE { get; set; }
        [DataMember]
        public string EMPR_CD_ATUAL { get; set; }
        [DataMember]
        public string CENTRO_CD_ATUAL { get; set; }
        [DataMember]
        public string CODIGO_INCLUSAO { get; set; }
        [DataMember]
        public DateTime DATA_INCLUSAO { get; set; }
        [DataMember]
        public string CODIGO_ALTERACAO { get; set; }
        [DataMember]
        public DateTime DATA_ALTERACAO { get; set; }
        [DataMember]
        public string CODIGO_EXCLUSAO { get; set; }
        [DataMember]
        public DateTime DATA_EXCLUSAO { get; set; }
        [DataMember]
        public DateTime TUBO_DT_NASC { get; set; }
        [DataMember]
        public int TUBO_QT_KG { get; set; }
        [DataMember]
        public int TUBO_QT_MM_CO { get; set; }
        [DataMember]
        public float TUBO_QT_DIAM { get; set; }
        [DataMember]
        public string TUME_CD1_DIAM { get; set; }
        [DataMember]
        public float TUBO_QT_MM_ESPES { get; set; }
        [DataMember]
        public string TUME_CD2_ESPES { get; set; }
        [DataMember]
        public string OLAR_PATIO { get; set; }
        [DataMember]
        public int OLAR_QUADRA { get; set; }
        [DataMember]
        public int OLAR_LOTE { get; set; }
        [DataMember]
        public string TUBO_ORG_FABRIC { get; set; }
        [DataMember]
        public int PALI_NR { get; set; }
        [DataMember]
        public int PALI_REV { get; set; }
        [DataMember]
        public int TDCA_CD_TP_UDT { get; set; }
        [DataMember]
        public string CADA_CD_TP_UDT { get; set; }
        [DataMember]
        public int TDCA_CD_SUBTIPO { get; set; }
        [DataMember]
        public string CADA_CD_SUBTIPO { get; set; }
        [DataMember]
        public string TUBO_NR_TB_TERC { get; set; }
        [DataMember]
        public string NCTU_CD { get; set; }
        [DataMember]
        public string GCTU_CD { get; set; }
        [DataMember]
        public string TUBO_ORDEM_FABRIC_TERC { get; set; }
        [DataMember]
        public string DEPOSITO_CD_ATUAL { get; set; }
        [DataMember]
        public DateTime TUBO_DT_EMISSAO_NF { get; set; }
        [DataMember]
        public int TUBO_NR_NF { get; set; }
        [DataMember]
        public DateTime TUBO_DT_RECEBE { get; set; }
        [DataMember]
        public string TUBO_LOTE_SAP { get; set; }
        [DataMember]
        public string COD_MATERIAL_SAP { get; set; }
        [DataMember]
        public string PALI_NR_TERC { get; set; }
        [DataMember]
        public string PALI_REV_TERC { get; set; }
        [DataMember]
        public string CEQU_CD_TERC { get; set; }
        [DataMember]
        public string CEQU_REV_TERC { get; set; }
        [DataMember]
        public string CORR_CD_TERC { get; set; }
        [DataMember]
        public string USIN_CD_TERC { get; set; }
        [DataMember]
        public int TDCA_CD_CAIXA { get; set; }
        [DataMember]
        public string CADA_CD_CAIXA { get; set; }
        [DataMember]
        public int TUBO_DT_AA_ORIG { get; set; }
        [DataMember]
        public string TUBO_CD_FA_ORIG { get; set; }
        [DataMember]
        public int TUBO_NR_SE_ORIG { get; set; }
        [DataMember]
        public float TUBO_QT_DIAM_COUP { get; set; }
        [DataMember]
        public string TUME_CD3_DIAM_COUP { get; set; }
        [DataMember]
        public float TUBO_QT_ESPES_COUP { get; set; }
        [DataMember]
        public string TUME_CD4_ESPES_COUP { get; set; }
        [DataMember]
        public int TDCA_CD_TP_EXTREMI { get; set; }
        [DataMember]
        public string CADA_CD_TP_EXTREMI { get; set; }
        [DataMember]
        public decimal QTD { get; set; }
        [DataMember]
        public int TDCA_CD_SIT_TUBO { get; set; }
        [DataMember]
        public string CADA_CD_SIT_TUBO { get; set; }

    }
}

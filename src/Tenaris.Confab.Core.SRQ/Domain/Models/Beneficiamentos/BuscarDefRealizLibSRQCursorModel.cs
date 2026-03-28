using System.Runtime.Serialization;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos
{
    [DataContract]
    public class BuscarDefRealizLibSRQCursorModel : BaseModel
    {

        [DataMember]
        public string POTR_CD_DETEC { get;set; }

        [DataMember]
        public int? DITU_NR { get; set; }

        [DataMember]
        public string DITU_DESC_DEF { get; set; }

        [DataMember]
        public string CADA_CD_MOTIVO { get; set; }

        [DataMember]
        public string DITU_IN_SITU_CORRIG { get; set; }

        [DataMember]
        public string OTDE_CD { get; set; }

        [DataMember]
        public int? DITU_POS_DEF { get; set; }

        [DataMember]
        public int? DITU_EXT_DEF { get; set; }

        [DataMember]
        public string CADA_CD_SIT_REPARO { get; set; }

        [DataMember]
        public string IN_DEFEITO { get; set; }

        [DataMember]
        public string IN_PENDENTE { get; set; }

        [DataMember]
        public int? RETB_ID { get; set; }

        [DataMember]
        public string QUSO_TE_SINETE { get; set; }

        [DataMember]
        public string SITUACAO_ANTERIOR { get; set; }

        [DataMember]
        public string IN_POSTO_REALIZA { get; set; }

        [DataMember]
        public string IN_POSTO_LIBERA { get; set; }

        [DataMember]
        public string NOVO { get; set; }

        [DataMember]
        public int? DITS_PROF_DEF { get; set; }

        [DataMember]
        public string CADA_CD_TP_SOLDA { get; set; }

        [DataMember]
        public int? INTU_NR { get; set; }

        [DataMember]
        public int? TAMANHO_CORTE { get; set; }

        [DataMember]
        public decimal? IND_CORTE { get; set; }

    }
}
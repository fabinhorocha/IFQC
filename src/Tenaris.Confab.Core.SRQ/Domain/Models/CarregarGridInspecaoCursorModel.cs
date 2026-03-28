using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class CarregarGridInspecaoCursorModel : BaseModel
    {
        [DataMember]
        public long? tmpi_seq { get; set; }

        [DataMember]
        public string empr_cd { get; set; }

        [DataMember]
        public string fabr_cd { get; set; }

        [DataMember]
        public int tdca_cd_tp_fabrica { get; set; }

        [DataMember]
        public string cada_cd_tp_fabrica { get; set; }

        [DataMember]
        public string tipr_cd { get; set; }

        [DataMember]
        public int tdca_cd_superficie { get; set; }

        [DataMember]
        public string cada_cd_superficie { get; set; }

        [DataMember]
        public string potr_cd { get; set; }

        [DataMember]
        public string pie_cd { get; set; }

        [DataMember]
        public int pie_cd_rev { get; set; }

        [DataMember]
        public long inpr_seq { get; set; }

        [DataMember]
        public long pie_seq { get; set; }

        [DataMember]
        public int? intu_cd { get; set; }

        [DataMember]
        public int? intu_nr_old_fabrica { get; set; }

        [DataMember]
        public string inpr_descr { get; set; }

        [DataMember]
        public int tdca_cd_tp_insp { get; set; }

        [DataMember]
        public string cada_cd_tp_insp { get; set; }

        [DataMember]
        public string inpr_reg_instr { get; set; }

        [DataMember]
        public string inpr_nok_posto_valida { get; set; }

        [DataMember]
        public string tume_cd { get; set; }

        [DataMember]
        public float? inpr_qt_nominal { get; set; }

        [DataMember]
        public double? inpr_qt_min { get; set; }

        [DataMember]
        public double? inpr_qt_max { get; set; }

        [DataMember]
        public double? inpr_qt_media { get; set; }

        [DataMember]
        public string inpr_regra_inspecao { get; set; }

        [DataMember]
        public string inpr_nota { get; set; }

        [DataMember]
        public long? infr_seq { get; set; }

        [DataMember]
        public string infr_para_toda_peca { get; set; }

        [DataMember]
        public string infr_obrigatoria_pelo_usuario { get; set; }

        [DataMember]
        public string infr_obriga_preenchimento { get; set; }

        [DataMember]
        public int tdca_cd_tp_freq { get; set; }

        [DataMember]
        public string cada_cd_tp_freq { get; set; }

        [DataMember]
        public int infr_qt_insp { get; set; }

        [DataMember]
        public int infr_qt_frequencia { get; set; }

        [DataMember]
        public int infr_qt_desloc { get; set; }

        [DataMember]
        public string potr_cd_controle { get; set; }

        [DataMember]
        public string intu_in_posto { get; set; }

        [DataMember]
        public string codigo_inclusao { get; set; }

        [DataMember]
        public DateTime? data_inclusao { get; set; }

        [DataMember]
        public string codigo_alteracao { get; set; }

        [DataMember]
        public DateTime? data_alteracao { get; set; }

        [DataMember]
        public string codigo_exec_insp { get; set; }

        [DataMember]
        public int tdca_cd_tp_consumivel { get; set; }

        [DataMember]
        public string cada_cd_tp_consumivel { get; set; }

        [DataMember]
        public long sqfi_seq { get; set; }

        [DataMember]
        public string cada_cd_tp_udt { get; set; }

        [DataMember]
        public string cada_cd_subtipo { get; set; }

        [DataMember]
        public string libera_insp_freq { get; set; }

        [DataMember]
        public int flag_nao_retira { get; set; }

    }
}
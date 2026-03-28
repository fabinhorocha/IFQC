using System.Runtime.Serialization;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.InspecaoEnsaio
{
    [DataContract]
    public class RemoverControleFreqModel : BaseModel
    {
        #region Argumentos de Entrada       
       

        [DataMember]
        [Input]
        public int? p_tubo_dt_aa { get; set; }

        [DataMember]
        [Input]
        public string p_tubo_cd_fa { get; set; }

        [DataMember]
        [Input]
        public int? p_tubo_nr_se { get; set; }

        [DataMember]
        [Input]
        public string p_materia_prima { get; set; }

        [DataMember]
        [Input]
        public string p_usin_cd { get; set; }

        [DataMember]
        [Input]
        public string p_potr_cd { get; set; }


        [DataMember]
        [Input]
        public string p_acao { get; set; }


        #endregion
        


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.DataContracts;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarConsuParamSRQCursorModel
    {
        [DataMember]
        public float ROTA_ID { get; set; }

        [DataMember]
        public float ROTA_SEQ { get; set;}

        [DataMember]
        public float ROCO_ID { get; set; }

        [DataMember]
        public string CADA_CD_FORNEC_CONSUMIVEL { get; set; }

        [DataMember]
        public string FORNECEDOR { get; set; }

        [DataMember]
        public string CADA_CD_TP_CONSUMIVEL { get; set; }

        [DataMember]
        public string TIPO_CONSUMIVEL { get; set; }

        [DataMember]
        public string COD_MATERIAL { get; set; }

        [DataMember]
        public string LOTE_MATERIAL { get; set; }

        [DataMember]
        public string ROCO_OBS { get; set; }

        [DataMember]
        public string TUME_CD { get; set; }

        [DataMember]
        public double ROCO_QTDE { get; set; }

        [DataMember]
        public string POTR_CD { get; set; }
    }
}

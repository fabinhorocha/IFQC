using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BuscarTotaisBeneSrqCursorModel
    {
        [DataMember]
        public long? TOTAL_PEDIDO { get; set; }


        [DataMember]
        public decimal? PESO { get; set; }


        [DataMember]
        public decimal? COMP { get; set; }


        [DataMember]
        public decimal? PCS { get; set; }


        [DataMember]
        public string UNID_PESO { get; set; }


        [DataMember]
        public string UNID_COMP { get; set; }


        [DataMember]
        public string UNID_PEDIDO { get; set; }

        [DataMember]
        public double? PESO_TEOR { get; set; }

        [DataMember]
        public float? APLI_TA_TOL_MAX_CO { get; set; }



    }
}

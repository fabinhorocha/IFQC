using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponseTrackingDTO
    {
        public string Business { get; set; }
        public string DescBusiness { get; set; }
        public string Plant { get; set; }
        public string DescPlant { get; set; }
        public int? IdPlant { get; set; }
        public string TypePlant { get; set; }
        public string ProductType { get; set; }
        public string DescProductType { get; set; }
        public int? IdSurface { get; set; }
        public string Surface { get; set; }
        public string DescSurface { get; set; }
        public string Station { get; set; }
        public string NameStation { get; set; }
        public string PipeNumber { get; set; }

        public DateTime? DateRelease { get; set; }

        public string StatusUDT { get; set; }

        public string IdFunc { get; set; }

        public string NameFunc { get; set; }

        public string CodeDelete { get; set; }

        public DateTime? DateDelete { get; set; }

        public string MtesCd { get; set; }

        public string MtesRev { get; set; }

        public string Batch { get; set; }

        public DateTime? DateBlock { get; set; }

        public string NameFuncDelete { get; set; }

        public string PipeURC { get; set; }

        public ErrorDTO Error { get; set; }
    }
}

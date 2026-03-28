using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RegisterInspectionDTO
    {               
       
        public string? PieCd { get; set; }
       
        public int PieCdRev { get; set; }
       
        public long InprSeq { get; set; }

        public long? InfrSeq { get; set; }
          
        public float? QtyVerify { get; set; }

        public string? InResult { get; set; }

        public string? IgnoreValue { get; set; }

        public string? AttachFile { get; set; }

        public string? Description { get; set; }

        public float? Seq { get; set; }

        public string? AttachFileOut { get; set; }

        public List<string> Tools { get; set; }

        public List<RegisterDefectDTO> Defects { get;set; }

    }
}

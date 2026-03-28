using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ErrorDTO
    {
        public string context { get; set; }
        public string description { get; set; }
        public string type { get; set; }
        public int codresponse { get; set; }
        public object request { get; set; }
    }

}

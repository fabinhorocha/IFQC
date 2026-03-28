using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.Log.Domain.Models
{
    public class Error
    {
        public string context { get; set; }
        public string description { get; set; }
        public string type { get; set; }
        public object request { get; set; }
    }

}

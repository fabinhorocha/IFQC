using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RegisterConsumableDTO
    {
        public string Supplier { get; set; }
        public string Type { get; set; }
        public string CodeMaterial { get; set; }
        public string BatchMaterial { get; set; }
        public float Qty { get; set; }
        public string TumeCd { get; set; }
    }
}

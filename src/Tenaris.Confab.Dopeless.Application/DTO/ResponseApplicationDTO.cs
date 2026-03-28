using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponseApplicationDTO
    {
        public string ApplicationWork { get; set; }
        public string ApplicationLine { get; set; }
        public string ApplicationBetween { get; set; }
        public ErrorDTO Error { get; set; }
    }
}

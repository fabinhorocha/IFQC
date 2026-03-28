using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public  class ToolDTO
    {
        public string Code { get; set; }
        public DateTime NextCalibDate { get; set; }
        public string Description { get; set; }
        public ErrorDTO Error { get; set; }

    }
}

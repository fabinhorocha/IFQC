using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponsePositionStationDTO
    {
        public string LastStation { get; set; }
        public string NextStation { get; set; }

        public ErrorDTO Error { get; set; }
    }
}

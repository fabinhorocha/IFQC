using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponseDefectsDoneDTO
    {
        public List<DefectsDoneDTO> DefectsDone { get; set; }
        public ErrorDTO Error { get; set; }
    }
}

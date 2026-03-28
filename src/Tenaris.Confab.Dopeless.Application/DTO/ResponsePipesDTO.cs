using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponsePipesDTO
    {
        public List<PipesDTO> Pipes { get; set; }
        public ErrorDTO Error { get; set; }
    }
}

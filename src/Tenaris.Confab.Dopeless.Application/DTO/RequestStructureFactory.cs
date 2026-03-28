using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RequestStructureFactory
    {
        public string Plant { get; set; }
        public string PlantType { get; set; }
        public int IdProductType { get; set; }
        public string ProductType { get; set; }
        public string Station { get; set; }
        public int IdSurface { get; set; }
        public string Surface { get; set; }
        public string PieceNumber { get; set; }
        public string OrderName { get; set; }

    }
}

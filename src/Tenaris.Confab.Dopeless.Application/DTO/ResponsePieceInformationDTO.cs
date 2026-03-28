using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponsePieceInformationDTO
    {
        public string PieceNumber { get; set; }
        public string OrderName { get; set; }
        public string Plant { get; set; }
        public string PlantType { get; set; }
        public string ProductType { get; set; }
        public string Surface { get; set; }
        public int IdTracking { get; set; }
        public int IdUnit { get; set; }

        public ErrorDTO Error { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RequestAddPipeDTO
    {
        public string FireTag { get; set; }
        public string OrderNumber { get; set; }
        public string PipeName { get; set; }
        public bool Srq { get; set; }
        public bool Torno { get; set; }
        public bool Inspection { get; set; }
        public bool PM { get; set; }
        public bool Phosphate { get; set; }
        public bool Balance { get; set; }
        //public int Len { get; set; }
        //public int Weigth { get; set; }
        //public string Patio { get; set; }
        //public int Lote { get; set; }
        //public int Quadra { get; set; }
        //public double Diametro { get; set; }
        //public double Espessura { get; set; }
        //public string Corrida { get; set; }
        //public int IdTracking { get; set; }
        public string Plant { get; set; }
        public string PlantType { get; set; }
        public string ProductType { get; set; }
        public string Surface { get; set; }
        public string Libera { get; set; }
    }
}

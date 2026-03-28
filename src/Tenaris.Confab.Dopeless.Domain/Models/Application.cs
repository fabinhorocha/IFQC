using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Domain.Models
{
    public class Application
    {
        public int IdBatch { get; set; }
        public string OrderNumber { get; set; }
        public double Diameter { get; set; }
        public double Thickness { get; set; }
        public string Norm { get; set; }
        public string SteelGrade { get; set; }
        public string Customer { get; set; }
        public string HeatTreatmentType { get; set; }
        public string PipeType { get; set; }
        public double Length { get; set; }
    }
}

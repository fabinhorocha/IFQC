using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponseApplicationDataDTO
    {
        public int IdBatch { get; set; }
        public string OrderName { get; set; }
        public double? Diameter { get; set; }
        public double? Thickness { get; set; }
        public string Norm { get; set; }
        public string Grade { get; set; }
        public string Customer { get; set; }
        public string HeatTreatmentType { get; set; }
        public string PipeType { get; set; }
        public string Courtyard { get; set; }
        public int? Court { get; set; }
        public int? Part { get; set; }
        public string Run { get; set; }
        public long? TotalOrder { get; set; }
        public decimal? TotalWeight { get; set; }
        public decimal? TotalLength { get; set; }
        public decimal? TotalParts { get; set; }
        public double? WeightTheory { get; set; }
        public double? TolMaxLengthAplic { get; set; }
        public double? Length { get; set; }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponsePieceTrackingDTO
    {
        public string PipeName { get; set; }
        public string PipeApplication { get; set; }
        public int PipeApplicationCode { get; set; }
        public int pipeApplicationCodeUnit { get; set; }
        public int iIdTracking_Ds_Content { get; set; }
        public int iIdTracking { get; set; }
        public int idMachine { get; set; }
        public double diameter { get; set; }
        public double Thickness { get; set; }
        public string SteelGrade { get; set; }
        public string Customer { get; set; }
        public string Norm { get; set; }
        public string NameMachine { get; set; }
        public int Process { get; set; }
        public string PipeExtreme { get; set; }
        public string Note { get; set; }
        public int Frequency { get; set; }
        public int idUnit { get; set; }

        public ErrorDTO Error { get; set; }
        public List<StructureDTO> StructureFactory { get; set; }
    }
}

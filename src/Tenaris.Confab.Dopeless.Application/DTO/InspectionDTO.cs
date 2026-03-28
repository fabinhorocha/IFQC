using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class InspectionDTO
    {
       
        public long? TmpiSeq { get; set; }
       
        public string Business { get; set; }
       
        public string Plant { get; set; }
       
        public int IdProductType { get; set; }
       
        public string ProductType { get; set; }
       
        public string Thread { get; set; }
       
        public int IdSurface { get; set; }
       
        public string Surface { get; set; }
       
        public string Station { get; set; }
       
        public string PieCd { get; set; }
       
        public int PieCdRev { get; set; }
       
        public long InprSeq { get; set; }
       
        public long PieSeq { get; set; }
       
        public int? IntuCd { get; set; }
       
        public int? IntuOldPlant { get; set; }
       
        public string Description { get; set; }
       
        public int IdTypeInsp { get; set; }
       
        public string TypeInsp { get; set; }
       
        public string Tool { get; set; }
       
        public string NOkStationValid { get; set; }
       
        public string TumeCd { get; set; }
       
        public float? QtyNom { get; set; }
       
        public double? QtyMin { get; set; }
       
        public double? QtyMax { get; set; }
       
        public double? QtyAvg { get; set; }
       
        public string RoleInspection { get; set; }
       
        public string Note { get; set; }
       
        public long? InfrSeq { get; set; }
       
        public string InfrAllPiece { get; set; }
       
        public string InfrRequiredUser { get; set; }
       
        public string InfrRequired { get; set; }
       
        public int IdTypeFreq { get; set; }
       
        public string TypeFreq { get; set; }
       
        public int InfrQtyInsp { get; set; }
       
        public int InfrQtyFreq { get; set; }
       
        public int InfrQtyDisplac { get; set; }
       
        public string StationControl { get; set; }
       
        public string IntuStation { get; set; }
       
        public string CodeAdd { get; set; }
       
        public DateTime? DateAdd { get; set; }
       
        public string CodeUpdate { get; set; }
       
        public DateTime? DateUpdate { get; set; }
       
        public string CodeExecInsp { get; set; }
       
        public int IdTypeConsumable { get; set; }
       
        public string TypeConsumable { get; set; }
       
        public int SqfiSeq { get; set; }
       
        public string TypeUDT { get; set; }
       
        public string SubType { get; set; }
       
        public string ReleaseInspFreq { get; set; }
       
        public int FlagNotRemove { get; set; }

    }
}

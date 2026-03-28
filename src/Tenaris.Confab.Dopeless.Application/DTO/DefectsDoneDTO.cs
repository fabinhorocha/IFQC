using System.Runtime.Serialization;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class DefectsDoneDTO
    {

        public string StationDetect { get; set; }

        public int? DituNr { get; set; }

        public string Description { get; set; }

        public string Reason { get; set; }

        public string StatusDone { get; set; }

        public string Code { get; set; }

        public int? DituDefectPos { get; set; }

        public int? DituDefectExt { get; set; }

        public string StatusRepair { get; set; }

        public string InDefect { get; set; }

        public string InPendent { get; set; }

        public int? RetID { get; set; }

        public string Sinete { get; set; }

        public string StatusOld { get; set; }

        public string StationToDo { get; set; }

        public string StationRelease { get; set; }

        public string New { get; set; }

        public int? DitsDefectProf { get; set; }

        public string TypeSolder { get; set; }

        public int? IntuNr { get; set; }

        public int? CutSize { get; set; }

        public float? CutId { get; set; }

    }
}
namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RegisterDefectDTO
    {
        public string Action { get; set; }

        public float? RepairSeq { get; set; }

        public int? DefectSeq { get; set; }

        public string Mark { get; set; }

        public string UserCode { get; set; }

        public string Station { get; set; }

        public int? DitsNr { get; set; }        

        public string DefectCod { get; set; }

        public int? DitsDefectPos { get; set; }

        public int? DitsDefectExt { get; set; }

        public string DitsDefectDescr { get; set; }

        public int? DitsDefectProf { get; set; }        

        public string Reason { get; set; }

        public string TypeSolder { get; set; }

        public int? IntuNr { get; set; }
    }
}
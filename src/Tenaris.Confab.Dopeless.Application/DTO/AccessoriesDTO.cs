using System.Runtime.Serialization;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class AccessoriesDTO
    {
        public string Business { get; set; }

        public string Plant { get; set; }

        public int IdProductType { get; set; }

        public string ProductType { get; set; }

        public string Thread { get; set; }

        public int IdSurface { get; set; }

        public string Surface { get; set; }

        public string Station { get; set; }

        public string ApplicationWork { get; set; }

        public string ApplicationLine { get; set; }

        public string ApplicationBetween { get; set; }

        public int? PieceYear { get; set; }

        public string? PiecePlant { get; set; }

        public int? PieceSequence { get; set; }

        public string PieceThird { get; set; }

        public float QtyKG { get; set; }

        public float QtyMMlength { get; set; }

        public float ApplQtyInchDiam { get; set; }

        public string CdDiameter { get; set; }

        public float? ApplQtyInchThickness { get; set; }

        public string CdThickness { get; set; }

        public int IdTypeUDT { get; set; }

        public string DescTypeUDT { get; set; }

        public string TypeUDT { get; set; }

        public string RunThird { get; set; }

        public decimal PieSEQ { get; set; }

        public string PieCD { get; set; }

        public int PieCdRev { get; set; }

        public string DescBusiness { get; set; }

        public string DescPlant { get; set; }

        public string DescProductType { get; set; }

        public string DescSurface { get; set; }

        public string Norm { get; set; }

        public string Grade { get; set; }

        public string Courtyard { get; set; }

        public string Court { get; set; }

        public string Part { get; set; }

        public string Type { get; set; }

        public string SubType { get; set; }
    }
}
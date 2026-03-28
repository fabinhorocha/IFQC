using System.Runtime.Serialization;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class DefectsDTO
    {

        public int Id { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public int TypeCd { get; set; }

        public string Type { get; set; }

        public string Paramns { get; set; }
    }
}
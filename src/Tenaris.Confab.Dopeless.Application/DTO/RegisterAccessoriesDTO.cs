using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RegisterAccessoriesDTO
    {
        public string? Tip { get; set; }

        public string? Type { get; set; }

        public string? SubType { get; set; }

        public int? PieceYear { get; set; }

        public string? PiecePlant { get; set; }

        public int? PieceSequence { get; set; }

    }
}

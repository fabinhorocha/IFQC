using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;
using Tenaris.Confab.Core.SRQ.Domain.Models;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class PieceConfabDTO
    {
        public int? PieceYear { get; set; }

        public string? PiecePlant { get; set; }

        public int? PieceSequence { get; set; }

        public ErrorDTO Error { get; set; }
    }

   
}

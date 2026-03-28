using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RegisterPulmaoDTO
    {
        public string Code { get; set; }

        public string Courtyard { get; set; }

        public int Court { get; set; }

        public float Part { get; set; }
    }
}

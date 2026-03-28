using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class MteDTO
    {
        public string TypeMTE { get; set; }

        public int? CodeWorkflow { get; set; }

        public string CodePendency { get; set; }

        public string ApplicationWorkTo { get; set; }

        public string ApplicationLineTo { get; set; }

        public string ApplicationBetweenTo { get; set; }
    }
}

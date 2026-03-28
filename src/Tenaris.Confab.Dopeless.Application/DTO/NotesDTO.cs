using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class NotesDTO
    {
        
        public string Date { get; set; }
        
        public string StationOrigin { get; set; }
        
        public string Note { get; set; }
        
        public string StationName { get; set; }
    }
}

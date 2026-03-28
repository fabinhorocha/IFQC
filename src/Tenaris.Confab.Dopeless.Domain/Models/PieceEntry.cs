using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Domain.Models
{
    public class PieceEntry
    {
            public string idUnit { get; set; }
            public string tubeName { get; set; }
            public int idTracking { get; set; }
            public int idBatch { get; set; }
            public int status { get; set; }
            public bool srqEntry { get; set; }
            public string orderContent { get; set; }
            public bool srqEntryCutter { get; set; }
            public bool srqExitCutter { get; set; }
            public int stationCreated { get; set; }
            public bool srqExit { get; set; }
            public string PieceLocation { get; set; }
        
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RequestPieceDTO
    {
        public string PieceNumber { get; set; }
        public string OrderName { get; set; }
        public string Plant { get; set; }
        public string PlantType { get; set; }
        public string ProductType { get; set; }
        public string Surface { get; set; }
        public string Station { get; set; }
        public string Courtyard { get; set; }
        public string Court { get; set; }
        public string Part { get; set; }
        public bool ConfirmNewInput { get; set; }
        public bool AskForConfirmation { get; set; }
        public bool AskForConfirmationReturn { get; set; }
        public bool askForConfirmationMTE { get; set; }
        public List<RegisterInspectionDTO> Inspections { get; set; }
        public List<RegisterAccessoriesDTO> Accessories { get; set; }
        public List<RegisterNotesDTO> Notes { get; set; }
        public List<RegisterConsumableDTO> Consumables { get; set; }
        public MteDTO RegisterMTEData { get; set; }
        public RegisterPulmaoDTO RegisterPulmaoData { get; set; }
        public bool AskConfirmTransfAplic { get; set; }
        public bool AskConfirmTransfTuboXAplic { get; set; }
        public  bool AskForConfirmationPulmaoD { get; set; }
        public bool AskForConfirmationPulmaoG { get; set; }
    }
}

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponsePieceDTO
    {
        public bool Status { get; set; }
        public string PieceNumber { get; set; }
        public bool AskForConfirmation { get; set; }
        
        public bool AskForConfirmationMTE { get; set; }
        public bool AskForConfirmationReturn { get; set; }
        public string ContextError { get; set; }
        public string MsgError { get; set; }
        public string TypeError { get; set; }
        public object RequestError { get; set; }
        public List<InspectionDTO> Inspections { get; set; }
        public List<AccessoriesDTO> Accessories { get; set; }
        public List<NotesDTO> Notes { get; set; }
        public List<GenericDTO> Consumables { get; set; }
        public bool RegisterMTE { get; set; }
        public bool TransferMTE { get; set; }
        public bool RegisterPulmao { get; set; }
        public bool AskConfirmTransfAplic { get; set; }
        public bool AskConfirmTransfTuboXAplic { get; set; }
        public bool AskForConfirmationPulmaoD { get; set; }
        public bool AskForConfirmationPulmaoG { get; set; }


    }
}

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class ResponseUserDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int QtyRetry { get; set; }
        public float? CodeError { get; set; }
        public string MsgError { get; set; }
        public bool IsAuthenticate { get; set; }
        public string Token { get; set; }
    }
}

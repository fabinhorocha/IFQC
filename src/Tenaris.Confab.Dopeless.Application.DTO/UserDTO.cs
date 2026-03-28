using System;
using System.IO;
using System.Runtime.Serialization;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int QtyRetry { get; set; }
        public float? CodeError { get; set; }
        public string MsgError { get; set; }
        public bool IsAuthenticate { get; set; }
        public string Token { get; set; }
    }
}

using System;
using System.IO;
using System.Runtime.Serialization;

namespace Tenaris.Confab.Dopeless.Application.DTO
{
    public class RequestUserDTO
    {
        public int Id { get; set; }
        public string Password { get; set; }
        public int QtyRetry { get; set; }

    }
}

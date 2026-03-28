using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace Tenaris.Confab.Dopeless.Domain.Models
{
    public class User
    {
        
        public int idUser;
        
        public string Identification;
        
        public string Password;
        
        public string LastName;
        
        public string FirstName;
        
        public SRQUser SrqUser;
        
        public List<Group> Groups;

    }
}

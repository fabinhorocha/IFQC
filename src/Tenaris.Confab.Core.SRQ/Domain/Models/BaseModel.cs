using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    [DataContract]
    public class BaseModel
    {
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var p in GetType().GetProperties())
            {
                sb.Append($" - {p.Name}: {p.GetValue(this, null)}");
            }

            return sb.ToString();
        }

        public virtual void PopulateCursor()
        {

        }
    }
}

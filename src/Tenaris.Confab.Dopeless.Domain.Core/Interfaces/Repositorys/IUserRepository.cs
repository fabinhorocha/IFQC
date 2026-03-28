using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Repositorys
{
    public interface IUserRepository
    {
        User CheckLogin(string identification, string password);

        User GetSrqUser(int idUserN2);
    }
}

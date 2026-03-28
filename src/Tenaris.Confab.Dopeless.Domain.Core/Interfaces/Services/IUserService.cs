using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services
{
    public interface IUserService
    {
        User CheckLogin(string identification, string password, ref Error error);

        User GetSrqUser(int idUserN2, ref Error error);
    }
}

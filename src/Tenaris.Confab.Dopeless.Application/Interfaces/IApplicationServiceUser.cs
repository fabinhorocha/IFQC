using Tenaris.Confab.Dopeless.Application.DTO;

namespace Tenaris.Confab.Dopeless.Application.Interfaces
{
    public interface IApplicationServiceUser
    {
        ResponseUserDTO Login(RequestUserDTO userDTO);
    }
}

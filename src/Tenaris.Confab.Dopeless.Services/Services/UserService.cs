using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Repositorys;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Domain.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly ILogService logService;
        public UserService(IUserRepository userRepository, ILogService logService)
        {
            this.userRepository = userRepository;
            this.logService = logService;

        }

        public User CheckLogin(string identification, string password, ref Error error)
        {
            try
            {
                return userRepository.CheckLogin(identification, password);
            }
            catch (Exception ex)
            {
                logService.RegistrarExcecao("CheckLogin", ex, new { identification }, ref error);
                return null;
            }
        }

        public User GetSrqUser(int idUserN2, ref Error error)
        {
            try
            {
                return userRepository.GetSrqUser(idUserN2);
            }
            catch (Exception ex)
            {
                logService.RegistrarExcecao("CheckLogin", ex, new { idUserN2 }, ref error);
                return null;
            }
        }
    }
}

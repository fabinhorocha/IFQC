using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Application.Service
{
    public class ApplicationServiceUser : IApplicationServiceUser
    {       
        private readonly IAuthenticationService authenticationService;
        private readonly IUserService userService;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;
        public ApplicationServiceUser(IAuthenticationService authenticationService,  IMapper mapper, IUserService userService, IConfiguration configuration)
        {
            this.authenticationService = authenticationService;
            this.mapper = mapper;
            this.userService = userService;
            this.configuration = configuration;
        }
        public ResponseUserDTO Login(RequestUserDTO userDTO)
        {
            //Error erro = null;
            //var user = userService.GetSrqUser(4, ref erro);

            var loginModelSRQ = mapper.Map<VerificarLoginSRQModel>(userDTO);
            loginModelSRQ = authenticationService.Valida_Login(loginModelSRQ);
            
            var responseUserDTO = mapper.Map<ResponseUserDTO>(loginModelSRQ);

            if (responseUserDTO.IsAuthenticate)
                responseUserDTO.Token = GenerateToken(userDTO.Id, responseUserDTO.UserName, userDTO.Password, responseUserDTO.IsAuthenticate);


            return responseUserDTO;
        }

        private string GenerateToken(int id, string userName, string password, bool isAuthenticate)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(configuration["jwt:key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                    new Claim(ClaimTypes.Name, userName),
                    new Claim(ClaimTypes.Hash, password),
                    new Claim(ClaimTypes.Authentication, isAuthenticate.ToString())

                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

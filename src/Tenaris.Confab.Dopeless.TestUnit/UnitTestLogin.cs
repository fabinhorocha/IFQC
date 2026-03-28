using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Tenaris.Confab.Dopeless.Domain;
using Microsoft.Extensions.Logging;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Application.Interfaces;
using Tenaris.Confab.Dopeless.Application.Service;
using Autofac.Builder;
using Autofac;
using Tenaris.Confab.Dopeless.Infrastructure.CrossCutting.IOC;
using System.Configuration;
using Autofac.Extensions.DependencyInjection;

namespace Tenaris.Confab.Dopeless.TestUnit
{
    public class UnitTestLogin
    {
        private IContainer container;
        private IConfiguration iconfiguration;
        private IApplicationServiceUser applicationServiceUser;        

        [SetUp]
        public void Setup()
        {

            GetAppSettingsFile();

            //Inicializa a injeção de dependências
            var serviceCollection = new ServiceCollection()                   
                    .AddSingleton(iconfiguration) //Adiciona a configuração a injeção de dependências
                    .AddLogging(loggingBuilder =>
                     {
                         loggingBuilder
                             .AddFilter("Microsoft", LogLevel.Warning)
                             .AddFilter("System", LogLevel.Warning)
                             .AddFilter("ConsoleAppNetCore.Program", LogLevel.Debug);

                     });

            var containerBuilder = new ContainerBuilder();

            //Registrar o módulo Autofac
            containerBuilder.RegisterModule<ModuleIOC>();

            //Combina Autofac com DI
            containerBuilder.Populate(serviceCollection);

            this.container = containerBuilder.Build(
                ContainerBuildOptions.IgnoreStartableComponents);

            applicationServiceUser = container.Resolve<IApplicationServiceUser>();
        }

        [Test]
        public void TestLoginAuthenticateOK()
        {

            var model = new RequestUserDTO
            {
                Id = 2000,
                Password = "tst2022",                
                QtyRetry = 0
            };

            var userDto = applicationServiceUser.Login(model);            


            Assert.IsTrue(userDto.IsAuthenticate);
        }

        [Test]
        public void TestLoginUserNOK()
        {

            var model = new RequestUserDTO
            {
                Id = 2000,
                Password = "tst2021",               
                QtyRetry = 0
            };

            var userDto = applicationServiceUser.Login(model);



            Assert.IsFalse(userDto.IsAuthenticate);
        }

        [Test]
        public void TestLoginPasswordNOK()
        {

            var model = new RequestUserDTO
            {
                Id = 2000,
                Password = "tst202",                
                QtyRetry = 0
            };

            var userDto = applicationServiceUser.Login(model);



            Assert.IsFalse(userDto.IsAuthenticate);
        }

        void GetAppSettingsFile()
        {

            //Faz com que a aplicação reconheça o arquivo de configuração e disponibilize para a injeção de dependências
            var builder = new ConfigurationBuilder()
                                 .SetBasePath(Directory.GetCurrentDirectory())
                                 .AddJsonFile("appsettings.json")
                                 .AddEnvironmentVariables();
            iconfiguration = builder.Build();

        }
    }
}
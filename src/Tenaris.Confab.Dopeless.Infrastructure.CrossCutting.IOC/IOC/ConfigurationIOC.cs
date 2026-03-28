
using Autofac;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Infrastrucuture.CrossCutting.Adapter.Map;
using Tenaris.Confab.Dopeless.Application.Interfaces;
using Tenaris.Confab.Dopeless.Application.Service;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Repositorys;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Dopeless.Domain.Services.Services;
using Tenaris.Confab.Dopeless.Infrastructure.CrossCutting.Adapter.Map;
using Tenaris.Confab.Dopeless.Infrastructure.Repository.Data.Repositorys;

namespace Tenaris.Confab.Dopeless.Infrastructure.CrossCutting.IOC
{
    public class ConfigurationIOC
    {

        public static void Load(ContainerBuilder builder)
        {
            #region Registra IOC


            #region IOC Mapper

            builder.Register(ctx => new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MapperUser>();
                cfg.AddProfile<MappingProfiles>();
            }));

            builder.Register(ctx => ctx.Resolve<MapperConfiguration>().CreateMapper()).As<IMapper>().InstancePerLifetimeScope();
            #endregion

            #region IOC Application
            builder.RegisterType<ApplicationServiceUser>().As<IApplicationServiceUser>();
            builder.RegisterType<ApplicationServiceInOut>().As<IApplicationServiceInOut>();
            builder.RegisterType<ApplicationServicePipe>().As<IApplicationServicePipe>();
            builder.RegisterType<ApplicationServiceOrder>().As<IApplicationServiceOrder>();
            builder.RegisterType<ApplicationServiceInspection>().As<IApplicationServiceInspection>();
            #endregion

            #region IOC Services
            builder.RegisterType<UserService>().As<IUserService>();
            builder.RegisterType<TrackingService>().As<ITrackingService>();
            #endregion

            #region IOC Services
            builder.RegisterType<UserRepository>().As<IUserRepository>();
            builder.RegisterType<TrackingRepository>().As<ITrackingRepository>();
            #endregion

            #endregion


            #region Registra IOC Externo

            builder.RegisterModule(new Core.Log.Infrastructure.CrossCutting.IOC.ModuleIOC());
            builder.RegisterModule(new Core.SRQ.Infrastrucuture.CrossCutting.IOC.ModuleIOC());

            #endregion
        }
    }
}


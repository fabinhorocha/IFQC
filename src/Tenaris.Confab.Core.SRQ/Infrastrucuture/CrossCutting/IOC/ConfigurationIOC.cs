using Autofac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Services;
using Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.CrossCutting.IOC
{
    public class ConfigurationIOC
    {

        public static void Load(ContainerBuilder builder)
        {


            #region IOC Services
            builder.RegisterType<AuthenticationService>().As<IAuthenticationService>();
            builder.RegisterType<SRQF1_BeneficiamentosService>().As<ISRQF1_BeneficiamentosService>();
            builder.RegisterType<SRQF1Service>().As<ISRQF1Service>();
            #endregion

            #region IOC Repositorys SQL
            builder.RegisterType<BaseRepository>().As<IBaseRepository>();
            builder.RegisterType<AuthenticationRepository>().As<IAuthenticationRepository>();
            builder.RegisterType<SRQF1_BeneficiamentosRepository>().As<ISRQF1_BeneficiamentosRepository>();
            builder.RegisterType<SRQF1Repository>().As<ISRQF1Repository>();
            builder.RegisterType<SRQF1_ControlarInspEnsaioRepository>().As<ISRQF1_ControlarInspEnsaioRepository>();
            builder.RegisterType<SRQF1_ControlarTubosPulmaoRepository>().As<ISRQF1_ControlarTubosPulmaoRepository>();
            builder.RegisterType<SRQF1_ExternalTraceabilityRepository>().As<ISRQF1_ExternalTraceabilityRepository>();
            builder.RegisterType<SRQF1_ServicosRepository>().As<ISRQF1_ServicosRepository>();
            #endregion


        }
    }
}

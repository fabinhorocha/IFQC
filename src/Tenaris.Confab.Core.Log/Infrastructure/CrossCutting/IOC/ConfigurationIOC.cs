
using Autofac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Services;

namespace Tenaris.Confab.Core.Log.Infrastructure.CrossCutting.IOC
{
    public class ConfigurationIOC
    {

        public static void Load(ContainerBuilder builder)
        {
            #region IOC Services
            builder.RegisterType<LogService>().As<ILogService>();
            #endregion

            


        }
    }
}

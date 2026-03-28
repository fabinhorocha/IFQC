using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Services;

namespace Tenaris.Confab.Core.Log.Infrastructure.CrossCutting.IOC
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServiceLog(this IServiceCollection services)
        {
            services.AddSingleton<ILogService, LogService>();
                   

            return services;

        }
    }
}

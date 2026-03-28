
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;

namespace Tenaris.Confab.Core.Log.Services
{
    public class LogService : ILogService
    {
        private readonly ILogger<LogService> logger;
        public LogService(ILogger<LogService> logger)
        {

            this.logger = logger;
        }

        public void RegistrarErro(string pContext, string pType, string pDescription, object pRequest, ref Error pErrorMessage)
        {           

            if (pRequest == null)
                logger.LogError($"{pContext} {pDescription}");
            else
            {
                JsonSerializerSettings jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented
                };

                var modelJson = JsonConvert.SerializeObject(pRequest, jsonSettings);
                logger.LogError($"{pContext}: {modelJson}. {pDescription}");
            }

            pErrorMessage = new Error {context = pContext, description = pDescription, type = pType, request = pRequest };
        }

        public void RegistrarExcecao(string pContext, Exception pException, object pRequest, ref Error pErrorMessage)
        {

            if (pRequest == null)
                logger.LogError(pException, $"{pContext}");
            else
            {
                JsonSerializerSettings jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented
                };

                var modelJson = JsonConvert.SerializeObject(pRequest, jsonSettings);
                logger.LogError(pException, $"{pContext}: {modelJson}");
            }

            pErrorMessage = new Error { context = pContext, description = pException.Message, type = "EXCEPTION", request = pRequest };
        }

        public void RegistrarInfo(string pContext,  string pDescription, object pRequest)
        {

            if (pRequest == null)
                logger.LogInformation($"{pContext} {pDescription}");
            else
            {
                JsonSerializerSettings jsonSettings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented
                };

                var modelJson = JsonConvert.SerializeObject(pRequest, jsonSettings);
                logger.LogInformation($"{pContext}: {modelJson}. {pDescription}");
            }
        }

    }
}

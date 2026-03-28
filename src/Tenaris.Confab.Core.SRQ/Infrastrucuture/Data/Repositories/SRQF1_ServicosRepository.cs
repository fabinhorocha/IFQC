using AutoMapper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Models.Servicos;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys
{
    public class SRQF1_ServicosRepository : ISRQF1_ServicosRepository
    {

        private readonly IBaseRepository baseRepository;
        private readonly ILogService logger;
        private readonly IMapper mapper;

        public SRQF1_ServicosRepository(IConfiguration configuration, IBaseRepository baseRepository, ILogService logger, IMapper mapper)
        {
            this.baseRepository = baseRepository;
            this.logger = logger;
            this.mapper = mapper;
        }

        public bool PR_CALCULA_DIFERENCA_COMPR(CalculaDiferencaComprModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_SERVICOS_SRQ.PR_CALCULA_DIFERENCA_COMPR", model);
        }

        public bool PR_ASSOCIAR_TUBO_PFO(AssociarTuboPFOModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_SERVICOS_SRQ.PR_ASSOCIAR_TUBO_PFO", model);
        }

        public bool PR_GRAVA_MEDICOES(GravaMedicoesModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_SERVICOS_SRQ.PR_GRAVA_MEDICOES", model);
        }

        public bool PR_MANTER_COMPR_TUBO_SRQ(ManterComprTuboModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_SERVICOS_SRQ.PR_MANTER_COMPR_TUBO_SRQ", model);
        }

        public bool PR_GERA_ETIQUETA_TUBO_OS(GeraEtiquetaTuboOsModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_SERVICOS_SRQ.PR_GERA_ETIQUETA_TUBO_OS", model);

        }

    }
}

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
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.TubosPulmao;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys
{
    public class SRQF1_ControlarTubosPulmaoRepository : ISRQF1_ControlarTubosPulmaoRepository
    {

        private readonly IBaseRepository baseRepository;
        private readonly ILogService logger;
        private readonly IMapper mapper;

        public SRQF1_ControlarTubosPulmaoRepository(IConfiguration configuration, IBaseRepository baseRepository, ILogService logger, IMapper mapper)
        {
            this.baseRepository = baseRepository;
            this.logger = logger;
            this.mapper = mapper;
        }

        public bool PR_VERIFICAR_TUBO_PULMAO(VerificarTuboPulmaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_CONTROLAR_TUBOS_PULMAO_SRQ.PR_VERIFICAR_TUBO_PULMAO", model);
        }

        public bool PR_APROVAR_TUBO_PULMAO(AprovarTuboPulmaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_CONTROLAR_TUBOS_PULMAO_SRQ.PR_APROVAR_TUBO_PULMAO", model);
        }

        public bool PR_VERIFICAR_APROVACAO(VerificarAprovacaoModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PKG_CONTROLAR_TUBOS_PULMAO_SRQ.PR_VERIFICAR_APROVACAO", model);
        }

       

    }
}

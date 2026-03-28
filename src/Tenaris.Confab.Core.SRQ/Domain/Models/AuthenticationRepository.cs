using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Reflection;
using System.Text;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using System.Data.Common;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly IBaseRepository baseRepository;
        private readonly ILogService logger;


        public AuthenticationRepository(IBaseRepository baseRepository, ILogService logger)
        {
            this.baseRepository = baseRepository;
            this.logger = logger;
        }

        public bool Pr_Gravar_Usuario_Logado_Srq(string UserCode, OracleConnection dbConn, ref float ErrorCode, ref string ErrorMessage)
        {
            try
            {

                OracleCommand cmd = dbConn.CreateCommand();
                cmd.CommandText = "SRQF1.PR_GRAVAR_USUARIO_LOGADO_SRQ";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;

                cmd.Parameters.Add("p_codigo_usuario", OracleDbType.Int32, UserCode, ParameterDirection.Input);
                cmd.Parameters.Add("p_cod_erro", OracleDbType.Single, 22, null, ParameterDirection.Output);
                cmd.Parameters.Add("p_msg_erro", OracleDbType.Varchar2, 254, null, ParameterDirection.Output);

                cmd.ExecuteNonQuery();

                ErrorCode = Convert.ToSingle(cmd.Parameters["p_cod_erro"].Value.ToString());
                ErrorMessage = cmd.Parameters["p_msg_erro"].Value.ToString();

                return true;

            }
            catch (Exception ex)
            {
                Error errorModel = null;
                logger.RegistrarExcecao("Pr_Gravar_Usuario_Logado_Srq", ex, UserCode, ref errorModel);
                ErrorMessage = errorModel.description;

                return false;
            }


        }

        public int Retorna_Usuario_Logado(OracleConnection dbConn)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM GTT_USUARIO_LOGADO_SRQ";
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                var codigo = 0;

                while (reader.Read())
                {
                    codigo = reader.GetInt32(0);

                }

                reader.Close();


                // ErrorCode = Convert.ToSingle(cmd.Parameters["p_cod_erro"].Value.ToString());
                //  ErrorMessage = cmd.Parameters["p_msg_erro"].Value.ToString();

                return codigo;

            }

        }

        public bool Pr_Verificar_Login(VerificarLoginSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_VERIFICAR_LOGIN", model);
        }

        public bool Pr_Atualizar_Senha(AtualizarSenhaSRQModel model)
        {
            return baseRepository.GenericProcExecutator("SRQF1.PR_ATUALIZAR_SENHA_F1", model);
        }

        public bool Pr_Atualizar_Status_Usuario(AtualizarStatusUsuarioSRQModel model, OracleConnection dbConn)
        {
            return baseRepository.GenericProcExecutator(dbConn, "SRQF1.PR_ATUALIZAR_STATUS_USUARIO", model);

        }

        public string Retorna_Senha(OracleConnection dbConn, int userCode)
        {
            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = $"SELECT usua_senha FROM srqf1.usuario where codigo = { userCode }";
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var reader = cmd.ExecuteReader();

                var pwd = "";

                while (reader.Read())
                {
                    pwd = reader.GetString(0);

                }

                reader.Close();


                return pwd;

            }

        }
    }
}

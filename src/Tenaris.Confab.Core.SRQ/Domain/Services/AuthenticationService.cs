using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;
using Tenaris.Confab.Core.SRQ.Domain.Core.Services;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Core.SRQ.Domain.Models.Exceptions;

namespace Tenaris.Confab.Core.SRQ.Domain.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IAuthenticationRepository authenticationRepository;
        private readonly IConfiguration configuration;
        private readonly ILogService logger;

        public AuthenticationService(IAuthenticationRepository authenticationRepository, IConfiguration configuration, ILogService logger)
        {
            this.authenticationRepository = authenticationRepository;
            this.configuration = configuration;
            this.logger = logger;
        }

        public VerificarLoginSRQModel Valida_Login(VerificarLoginSRQModel model)
        {
            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {
                try
                {
                    dbConn.Open();

                    model.p_senha = this.authenticationRepository.Retorna_Senha(dbConn, model.p_usuario);

                    //model.p_senha = Encrypt_Senha(model.p_senha);

                    int result = 0;
                    result = Check_Senha(model, dbConn);

                    if (result == LoginReturnEnum.INVALIDPASS)
                    {

                        if (model.p_num_tentativas > 3)
                            Bloqueia_Login(model, dbConn);

                        model.p_senha = "";
                        throw new BusinessException("Valida_Login", TIPO_ERRO.EXCLAMATION, model.p_msg_erro, model);

                    }

                    if (result == LoginReturnEnum.OK)
                    {
                        float codErro = 0;
                        string msgErro = "";

                        authenticationRepository.Pr_Gravar_Usuario_Logado_Srq(model.p_usuario.ToString(), dbConn, ref codErro, ref msgErro);
                        model.p_cod_erro = codErro;
                        model.p_msg_erro = msgErro;

                    }

                    logger.RegistrarInfo("Valida_Login", "", new { Cod = model.p_cod_erro, Msg = model.p_msg_erro });

                    return model;
                }
                catch (BusinessException be)
                {
                    Error errorMessage = null;
                    logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                    return model;
                }
                catch (Exception ex)
                {

                    Error errorMessage = null;
                    logger.RegistrarExcecao("Valida_Login", ex,  model, ref errorMessage);

                    model.p_cod_erro = LoginReturnEnum.DBERROR;
                    model.p_msg_erro = errorMessage.description;

                    return model;
                }
                finally
                {
                    if (dbConn.State == ConnectionState.Open)
                        dbConn.Close();
                }
            }

        }

        public bool Valida_Login_Contorno(VerificarLoginSRQModel model, OracleConnection dbConn)
        {

            try
            {

                model.p_senha = Encrypt_Senha(model.p_senha);

                int result = 0;
                result = Check_Senha(model, dbConn);

                if (result == LoginReturnEnum.INVALIDPASS)
                {

                    if (model.p_num_tentativas > 3)
                        Bloqueia_Login(model, dbConn);

                    model.p_senha = "";
                    throw new BusinessException("Valida_Login_Contorno", TIPO_ERRO.EXCLAMATION, model.p_msg_erro, model);
                }

                if (model.p_cod_erro != null && result != LoginReturnEnum.OK)
                {

                    throw new BusinessException("Valida_Login_Contorno", TIPO_ERRO.EXCLAMATION, model.p_msg_erro, model);
                }

                return true;
            }
            catch (BusinessException be)
            {
                Error errorMessage = null;
                logger.RegistrarErro(be.pContexto, be.pTipoErro, be.pDescricao, be.pRequisicao, ref errorMessage);

                return false;
            }
            catch (Exception ex)
            {
                Error errorModel = null;
                logger.RegistrarExcecao("Valida_Login_Contorno", ex,  model, ref errorModel);

                model.p_cod_erro = LoginReturnEnum.DBERROR;
                model.p_msg_erro = errorModel.description;

                return false;
            }

        }

        public bool Gravar_Usuario_Logado_Srq(string userCode, OracleConnection dbConn, ref float errorCode, ref string errorMessage)
        {
            return authenticationRepository.Pr_Gravar_Usuario_Logado_Srq(userCode, dbConn, ref errorCode, ref errorMessage);
        }

        private string Encrypt_Senha(string p_senha)
        {
            try
            {
                var DictionaryD = "HGFEDCBA0987654321ZYXWVUTSRQPONMLKJI".ToCharArray();
                var DictionaryE = "1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
                var arr_senha = p_senha.ToUpper().ToCharArray();
                var EncodeDict = new Dictionary<char, char>();
                for (var i = 0; i < DictionaryD.Length; i++)
                    EncodeDict.Add(DictionaryD[i], DictionaryE[i]);
                var sb_senha = new StringBuilder();
                for (var i = p_senha.Length - 1; i >= 0; i--)
                {
                    sb_senha.Append(EncodeDict[arr_senha[i]]);
                }
                return sb_senha.ToString();
            }
            catch (Exception ex)
            {

                return "";
            }
        }

        private int Check_Senha(VerificarLoginSRQModel model, OracleConnection dbConn)
        {

            authenticationRepository.Pr_Verificar_Login(model, dbConn);

            return model.p_cod_erro == null ? LoginReturnEnum.OK : Convert.ToInt32(model.p_cod_erro);
        }

        private int Bloqueia_Login(VerificarLoginSRQModel model, OracleConnection dbConn)
        {
            int num = 0;

            var modelStatus = new AtualizarStatusUsuarioSRQModel
            {
                p_usuario = model.p_usuario,
                p_status = "B"
            };

            if (!authenticationRepository.Pr_Atualizar_Status_Usuario(modelStatus, dbConn))
            {
                num = -2;
            }

            return num;
        }
    }
}

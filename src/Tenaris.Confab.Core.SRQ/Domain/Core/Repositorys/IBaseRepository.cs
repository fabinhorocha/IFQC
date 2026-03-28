using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys
{
    public interface IBaseRepository
    {
        OracleDbType GetOracleDbType(Type t);
        int GetSize(Type t);
        void GenerateParameters(OracleCommand cmd, BaseModel model);
        void GetOutputParameters(OracleCommand cmd, BaseModel model);
        bool GenericProcExecutator(string procname, BaseModel model, bool withCursor = false);
        bool GenericProcExecutator(string procname, BaseModel model, OracleTransaction trans, bool withCursor = false);
        bool GenericProcExecutator(OracleConnection dbConn, string procname, BaseModel model, bool withCursor = false);
        OracleConnection ConnectDB();
        bool DisconnectDB(OracleConnection dbConn);

        bool RUN_FUNC_IN_ONLY(string p_procedure, object[,] p_arr, OracleConnection dbConn, ref bool p_retorno);
        bool RUN_FUNC_IN_ONLY(string p_procedure, object[,] p_arr, OracleConnection dbConn, ref string p_retorno);

    }
}

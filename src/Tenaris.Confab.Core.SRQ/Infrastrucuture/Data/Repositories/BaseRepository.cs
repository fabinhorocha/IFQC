using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Configuration.Internal;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using Tenaris.Confab.Core.SRQ.Domain.Models.Attributes;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Core.Repositorys;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.Data.Repositorys
{
    public class BaseRepository : IBaseRepository
    {
        private readonly IConfiguration configuration;

        public BaseRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public OracleDbType GetOracleDbType(Type t)
        {
            if (t == typeof(string)) return OracleDbType.Varchar2;
            if (t == typeof(DateTime)) return OracleDbType.Date;
            if (t == typeof(long)) return OracleDbType.Int64;
            if (t == typeof(int)) return OracleDbType.Int32;
            if (t == typeof(int?)) return OracleDbType.Int32;
            if (t == typeof(short)) return OracleDbType.Int16;
            if (t == typeof(sbyte)) return OracleDbType.Byte;
            if (t == typeof(byte)) return OracleDbType.Int16;
            if (t == typeof(decimal)) return OracleDbType.Decimal;
            if (t == typeof(float)) return OracleDbType.Single;
            if (t == typeof(float?)) return OracleDbType.Single;
            if (t == typeof(double)) return OracleDbType.Double;
            if (t == typeof(byte[])) return OracleDbType.Blob;
            if (t == typeof(OracleRefCursor)) return OracleDbType.RefCursor;

            return OracleDbType.Varchar2;
        }

        public int GetSize(Type t)
        {
            if (t == typeof(string)) return 2000;
            if (t == typeof(long)) return 22;
            if (t == typeof(int)) return 22;
            if (t == typeof(short)) return 22;
            if (t == typeof(sbyte)) return 22;
            if (t == typeof(byte)) return 22;
            if (t == typeof(decimal)) return 22;
            if (t == typeof(float)) return 22;
            if (t == typeof(double)) return 22;
            if (t == typeof(byte[])) return 22;
            return 254;
        }

        public void GenerateParameters(OracleCommand cmd, BaseModel model)
        {
            foreach (var p in model.GetType().GetProperties())
            {
                if (Attribute.GetCustomAttributes(p).Count(a => a is InputAttribute) > 0)
                    cmd.Parameters.Add(p.Name, GetOracleDbType(p.PropertyType), p.GetValue(model, null), ParameterDirection.Input);
                else if (Attribute.GetCustomAttributes(p).Count(a => a is OutputAttribute) > 0)
                    cmd.Parameters.Add(p.Name, GetOracleDbType(p.PropertyType), GetSize(p.PropertyType), null, ParameterDirection.Output);
                else if (Attribute.GetCustomAttributes(p).Count(a => a is OutputCursorAttribute) > 0)
                    cmd.Parameters.Add(p.Name, GetOracleDbType(p.PropertyType), ParameterDirection.Output);
                else if (Attribute.GetCustomAttributes(p).Count(a => a is InputOutputAttribute) > 0)
                    cmd.Parameters.Add(p.Name, GetOracleDbType(p.PropertyType), ParameterDirection.InputOutput);
            }
        }

        public void GetOutputParameters(OracleCommand cmd, BaseModel model)
        {
            foreach (var p in model.GetType().GetProperties())
            {
                if (Attribute.GetCustomAttributes(p).Count(a => a is OutputAttribute) > 0 || Attribute.GetCustomAttributes(p).Count(a => a is InputOutputAttribute) > 0)
                {
                    if (p.PropertyType == typeof(double))
                    {
                        p.SetValue(model, Convert.ToDouble(cmd.Parameters[p.Name]?.Value?.ToString()?.Replace(".", ",")), null);
                    }

                    if (p.PropertyType == typeof(float))
                    {
                        p.SetValue(model, Convert.ToSingle(cmd.Parameters[p.Name].Value.ToString()), null);
                    }
                    else if (p.PropertyType == typeof(float?))
                    {
                        p.SetValue(model, cmd.Parameters[p.Name].Value == null || cmd.Parameters[p.Name].Value.ToString().Contains("null") ? null : (float?)Convert.ToSingle(cmd.Parameters[p.Name].Value.ToString()), null);
                    }
                    else if (p.PropertyType == typeof(string))
                    {
                        p.SetValue(model, cmd.Parameters[p.Name].Value == null || cmd.Parameters[p.Name].Value.ToString().Contains("null") ? null : cmd.Parameters[p.Name].Value.ToString(), null);
                    }
                    else if (p.PropertyType == typeof(int))
                    {
                        p.SetValue(model, Convert.ToInt32(cmd.Parameters[p.Name].Value.ToString()), null);
                    }
                    else if (p.PropertyType == typeof(int?))
                    {
                        p.SetValue(model, cmd.Parameters[p.Name].Value == null || cmd.Parameters[p.Name].Value.ToString().Contains("null") ? null : (int?)Convert.ToInt32(cmd.Parameters[p.Name].Value.ToString()), null);
                    }
                }
                else if (Attribute.GetCustomAttributes(p).Count(a => a is OutputCursorAttribute) > 0)
                {
                    p.SetValue(model, (OracleRefCursor)cmd.Parameters[p.Name].Value, null);

                }

            }
        }

        public bool GenericProcExecutator(string procname, BaseModel model, bool withCursor = false)
        {

            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {

                dbConn.Open();
                using (OracleCommand cmd = dbConn.CreateCommand())
                {
                    cmd.CommandText = procname;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;

                    GenerateParameters(cmd, model);

                    cmd.ExecuteNonQuery();

                    GetOutputParameters(cmd, model);

                    if (withCursor)
                        model.PopulateCursor();

                    dbConn.Close();

                    return true;
                }
            }

        }

        public bool GenericProcExecutator(string procname, BaseModel model, OracleTransaction trans, bool withCursor = false)
        {

            using (var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ")))
            {

                dbConn.Open();
                using (OracleCommand cmd = dbConn.CreateCommand())
                {

                    cmd.CommandText = procname;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;

                    GenerateParameters(cmd, model);

                    cmd.ExecuteNonQuery();

                    GetOutputParameters(cmd, model);

                    if (withCursor)
                        model.PopulateCursor();

                    dbConn.Close();

                    return true;
                }
            }

        }


        public bool GenericProcExecutator(OracleConnection dbConn, string procname, BaseModel model, bool withCursor = false)
        {

            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                cmd.CommandText = procname;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;

                GenerateParameters(cmd, model);

                cmd.ExecuteNonQuery();

                GetOutputParameters(cmd, model);

                if (withCursor)
                    model.PopulateCursor();

                // dbConn.Close();

                return true;
            }

        }


        public OracleConnection ConnectDB()
        {
            var dbConn = new OracleConnection(configuration.GetConnectionString("SRQ"));
            dbConn.Open();

            return dbConn;
        }

        public bool DisconnectDB(OracleConnection dbConn)
        {
            dbConn.Close();
            dbConn.Dispose();
            return true;
        }

        public bool RUN_FUNC_IN_ONLY(string p_procedure, object[,] p_arr, OracleConnection dbConn, ref bool p_retorno)
        {

            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                string str1 = "SELECT " + p_procedure + " (";

                for (int index = 0; (long)index < p_arr.GetLongLength(0); ++index)
                {
                    switch (p_arr[index, 1].ToString().ToUpper())
                    {
                        case "VARCHAR2":
                            str1 = str1 + "'" + p_arr[index, 3] + "',";
                            break;
                        case "DATE":
                            str1 = str1 + "TO_DATE('" + p_arr[index, 3] + "','DD/MM/YYYY'),";
                            break;
                        default:
                            str1 = str1 + p_arr[index, 3] + ",";
                            break;
                    }
                }
                string str2 = str1.Substring(0, str1.Length - 1) + ")" + " FN FROM DUAL";


                cmd.CommandText = str2;
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                OracleDataReader oracleDataReader = cmd.ExecuteReader();

                p_retorno = (oracleDataReader.Read() ? (int?)Convert.ToInt32(oracleDataReader["FN"].ToString()) : 0) == 1;

                return true;
            }
        }

        public bool RUN_FUNC_IN_ONLY(string p_procedure, object[,] p_arr, OracleConnection dbConn, ref string p_retorno)
        {

            using (OracleCommand cmd = dbConn.CreateCommand())
            {
                string str1 = "SELECT " + p_procedure + " (";

                for (int index = 0; (long)index < p_arr.GetLongLength(0); ++index)
                {
                    switch (p_arr[index, 1].ToString().ToUpper())
                    {
                        case "VARCHAR2":
                            str1 = str1 + "'" + p_arr[index, 3] + "',";
                            break;
                        case "DATE":
                            str1 = str1 + "TO_DATE('" + p_arr[index, 3] + "','DD/MM/YYYY'),";
                            break;
                        default:
                            str1 = str1 + p_arr[index, 3] + ",";
                            break;
                    }
                }
                string str2 = str1.Substring(0, str1.Length - 1) + ")" + " FN FROM DUAL";


                cmd.CommandText = str2;
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                OracleDataReader oracleDataReader = cmd.ExecuteReader();

                p_retorno = oracleDataReader.Read() ? oracleDataReader["FN"].ToString() : "";

                return true;
            }
        }
    }
}


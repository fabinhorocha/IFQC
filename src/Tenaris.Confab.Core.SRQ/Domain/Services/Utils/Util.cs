using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Services.Utils
{
    public class Util
    {

        /// <summary>
        /// True quando o valor é nulo, False caso contrario
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool isNull(object value)
        {
            if (value is OracleString)
            {
                if ((OracleString)value == OracleString.Null || value == DBNull.Value)
                    return true;
            }
            else if (value is OracleDecimal)
            {
                if ((OracleDecimal)value == OracleDecimal.Null || value == DBNull.Value)
                    return true;
            }
            else if (value is OracleDate)
            {
                OracleDate valueDate = OracleDate.Null;
                if ((OracleDate)value == OracleDate.Null || value == DBNull.Value)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Mesma funcionalidade que o if-then-else
        /// </summary>
        /// <param name="value"></param>
        /// <param name="valueIfIsEmptyOrNull"></param>
        /// <returns></returns>
        public static string ifEmptyOrNull(object value, object valueIfIsEmptyOrNull)
        {

            if (value is OracleString)
            {
                if (isNull(value) || (OracleString)value == string.Empty)
                    return valueIfIsEmptyOrNull.ToString();
            }
            else if (value is OracleDecimal)
            {
                if (isNull(value))
                    return valueIfIsEmptyOrNull.ToString();

                if (!value.ToString().Contains(Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator))
                {
                    if (value.ToString().Contains(",") && !value.ToString().Contains("."))
                        return value.ToString().Replace(",", Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
                    else if (value.ToString().Contains(".") && !value.ToString().Contains(","))
                        return value.ToString().Replace(".", Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencyDecimalSeparator);
                }
            }
            else if (value is OracleDate)
            {
                OracleDate valueDate = OracleDate.Null;
                if (isNull(value))
                {
                    try
                    {
                        valueDate = (OracleDate)valueIfIsEmptyOrNull;
                    }
                    catch
                    {
                        try
                        {
                            return valueIfIsEmptyOrNull.ToString();
                        }
                        catch
                        {
                            return "";
                        }
                    }
                }
                else
                    valueDate = (OracleDate)value;

                var culture = new CultureInfo("pt-BR");
                return ((DateTime)valueDate).ToString(culture);
            }

            return value.ToString();
        }


        public static string[] GetOrderParts(string pOrderName)
        {
            string[] strArray = pOrderName.Split(' ');
            try
            {
                string str = strArray[2];
            }
            catch
            {
                throw new Exception("Nome de Aplicação inválido.");
            }
            return strArray;
        }

        public static string[] GetPieceParts(string pPieceName)
        {
            string[] strArray = (string[])null;
            if (pPieceName.Contains(" "))
                strArray = pPieceName.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries);
            else if (pPieceName.Contains("<->"))
                strArray = pPieceName.Split(new string[1] { "<->" }, StringSplitOptions.RemoveEmptyEntries);
            if (strArray != null && strArray.Length != 3 && strArray.Length != 4)
                throw new Exception("Nome de Peça inválido.");
            try
            {
                int int32 = Convert.ToInt32(strArray[0]);
                int32 = Convert.ToInt32(strArray[2]);
            }
            catch
            {
                throw new Exception("Nome de Peça inválido.");
            }
            return strArray;
        }

    }
}

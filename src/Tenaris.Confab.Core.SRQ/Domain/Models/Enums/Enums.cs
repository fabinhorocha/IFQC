using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Tenaris.Confab.Core.SRQ.Domain.Models.Enums
{
    /// <summary>
    /// CÓDIGO EMPRESA
    /// </summary>
    public static class P_EMPR_CD_ENUM
    {
        public const string COIN = "COIN";
    }
    /// <summary>
    /// CÓDIGO DE FÁBRICA
    /// </summary>
    public static class P_FABR_CD_ENUM
    {
        public const string F1 = "A";
        public const string F6_ROSCAS = "F";
        public const string F4 = "D";
        public const string F6_LUVAS = "M";
        public const string CONECTORES_BOX = "EU";
        public const string CONECTORES_PIN = "BU";
    }
    /// <summary>
    /// TIPO DE FÁBRICA
    /// </summary>
    public static class P_CADA_CD_TP_FABRICA_ENUM
    {
        public const string C = "C";
        public const string F = "F";
    }

    /// <summary>
    /// TIPO DE POSTO
    /// </summary>
    public static class P_TIPR_CD_ENUM
    {
        public const string ROTBL = "ROTBL";
    }

    /// <summary>
    /// CÓDIGO DO POSTO
    /// </summary>
    public static class POTR_CD_ENUM
    {
        public const string TORQ = "TORQ";
        public const string ENTFB = "ENTFB";
        public const string SAIFB = "SAIFB";
        public const string SAIF6 = "SAIF6";
    }


    public static class TIPO_ERRO
    {
        public const string QUESTION = "Question";
        public const string EXCLAMATION = "Exclamation";
        public const string INFORMATION = "Information";
        public const string EXCEPTION = "Exception";
    }

    public static class P_STATUS_UDT_ENUM
    {
        public const string LI = "LI";
        public const string SAMTE = "SAMTE";
        public const string SIPUL = "SIPUL";
        public const string RETAU = "RETAU";
        public const string RJ = "RJ";
        public const string CURA = "CURA";
    }

    public static class P_TIPO_ACAO_ENUM
    {
        public const string SA = "SA";
        public const string EN = "EN";
        public const string IN = "IN";
        public const string REPARO = "REPARO";
        public const string REALIZADO = "REALIZADO";
        public const string REPROVADO = "REPROVADO";
        public const string APROVADO = "APROVADO";
    }

    public static class P_TIPO_ENUM
    {
        public const string I = "I";
        public const string PTDET = "PTDET";
    }

    public static class P_CODIGO_MAQUINA_ENUM
    {
        public const int TORQUEADEIRA = 31;
    }
    public static class P_CADA_CD_SUPERFICIE_ENUM
    {
        public const string SAIFB = "SAIFB";
        public const string N = "N";
    }

    public static class LoginReturnEnum
    {
        public const int USERLOCKED = 20003;
        public const int INVALIDPASS = 20004;
        public const int DBERROR = -1;
        public const int INVALIDUSER = 20002;
        public const int OK = 20000;
        public const int CHANGEPASS = 1;
        public const int CANNOTSTORELOGGEDINUSERINSRQ = -4;
    }


    public static class P_TIPO_MARCACAO_ENUM
    {
        public const string EX = "EX";
        public const string DATASET = "D";
        public const string URC = "U";
    }

    public static class P_SOLICITACAO_ENUM
    {
        public const string AUTM = "AUTM";
    }

    public static class P_LOCAL_ENUM
    {
        public const string F = "F";
    }

    public static class P_CADA_CD_MARCACAO_ENUM
    {
        public const string EX_P1 = "EX_P1";
    }

    public static class P_PORTICO_SOLDA_ENUM
    {
        public const string F = "F";
        public const string N = "N";
    }

    public static class P_RESULTADO
    {
        public const string OK = "OK";
        public const string NOK = "NOK";
    }

    public static class P_RESPONSAVEL
    {
        public const string AUTM = "AUTM";
    }
    public static class P_CADA_PENDENCIA_ENUM
    {
        public const string MARCA = "MARCA";
    }

    public static class P_OPCAO_ENUM
    {
        public const string I = "I";

        public const string D = "D";

        public const string C = "C";
    }

    public static class P_TRA_CD
    {
        public const int BENEFICIAMENTO = 10019;       
    }

    public static class P_TIPO_PULMAO_ENUM
    {
        public const string D = "DEF";

        public const string G = "GERAL";

        public const string S = "SECA";

    }

}

using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;

namespace Tenaris.Confab.Core.SRQ.Domain.Core.Services
{
    public interface ISRQF1Service
    {
        RecuperarTuboConfabModel? GetPieceURC(string urcPiece, ref Error errorMessage);

        RecuperarDadosInstrumentoModel? GetTool(string code, ref Error errorMessage);

        bool GetTool(RecuperarDadosInstrumentoModel recuperarDadosInstrumentoModel, OracleConnection dbConn, ref Error errorMessage);

        AplicacaoDadosModel? GetApplicationData(string pApplication, string pPlant, string pProductType, string pThread, string pSuperficie, string pPieceName, ref Error errorMessage);

        List<BuscarTuboConsultaSRQCursorModel> GetPipes(string pOrderNumber, ref Error errorMessage);

        List<CadastroSRQModel> GetCadastro(int id, ref Error errorMessage);

        RecuperarDadosBeneSRQModel GetDataBene(string pApplication, string pPlant, string pProductType, string pThread, string pSuperficie, string pPieceName, ref Error errorMessage);

        List<BuscarWorkflowMTESRQCursorModel> GetWorkflowMTE(int idUser, string typeMTE, ref Error errorMessage);

        List<BuscarPulmaoF1SRQCursorModel> GetPulmao(string idPlant, ref Error errorMessage);

        List<BuscarPatioSRQCursorModel> GetPatio(ref Error errorMessage);

        List<BuscarQuadraSRQCursorModel> GetQuadra(string courtyard, ref Error errorMessage);

        List<BuscarLoteSRQCursorModel> GetLote(string courtyard, int court, ref Error errorMessage);

        List<BuscarAcessoStrFabCursorModel> GetBusiness(int pUser, string pStation, ref Error errorMessage);

        List<BuscarAcessoStrFabCursorModel> GetPlant(int pUser, string pBusiness, string pStation, ref Error errorMessage);

        string GetPlantType(string pBusiness, string pPlant, string pProductType, string pSurface, ref Error errorMessage);

        List<BuscarAcessoStrFabCursorModel> GetProductType(int pUser, string pBusiness, string pPlant, string pStation, ref Error errorMessage);

        List<BuscarAcessoStrFabCursorModel> GetSurface(int pUser, string pBusiness, string pPlant, string pProductType, string pStation, ref Error errorMessage);

        List<BuscarAcessoStrFabCursorModel> GetStation(int pUser, string pBusiness, string pPlant, string pPlantType, string pProductType, ref Error errorMessage);

        List<BuscarFornecTpConsSRQCursorModel> GetSuppliersByConsumable(string pTypeConsumable, DadosPadraoTuboModel dataModel, ref Error errorMessage);

        List<BuscarConsuParamSRQCursorModel> GetCodesMaterialBySupplier(string pTypeConsumable, string pSupplier, DadosPadraoTuboModel dataModel, ref Error errorMessage);

        List<BuscarConsuParamSRQCursorModel> GetBatchesMaterialBySupplier(string pTypeConsumable, string pSupplier, string pCodeMaterial, DadosPadraoTuboModel dataModel, ref Error errorMessage);

        RotaConsumivelSRQModel GetRouteConsumable(string pTypeConsumable, DadosPadraoTuboModel dataModel, ref Error errorMessage);

        List<BuscarTrackingSRQCursorModel> GetTracking(DadosPadraoTuboModel dataModel, ref Error errorMessage);

        PosicaoPostoModel GetPositionStation(DadosPadraoTuboModel dataModel, ref Error errorMessage);
    }
}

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
    public interface ISRQF1_BeneficiamentosService
    {
        bool ConfirmPieceReaded(DadosPadraoTuboModel dataPieceModel, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askForConfirmationPulmaoD, ref bool askForConfirmationPulmaoG, ref BuscaAcessorioXFabricaSRQModel buscaAcessorioXFabricaSRQModel, ref List<CarregarGridInspecaoCursorModel> carregarGridInspecoesCursorModel, ref List<RetornaObsUDTDestinoSRQCursorModel> notesModel, ref List<BuscarRotaConsumiveisSRQCursorModel> buscarRotaConsumiveisSRQCursorModel, ref Error errorMessage);
        bool ConfirmPieceEntry(DadosPadraoTuboModel dataPieceModel, List<ManterTuboXAcessSRQModel> pAccessories, List<RegistrarInspecaoModel> pInspections, List<RegistrarObsModel> pNotes, List<RegistrarConsumivelModel> pConsumables, GerarMTEModel pGerarMTE, RegistrarTuboPulmaoModel pRegisterPulmao, bool confirmNewInput, ref SituacaoLiberacaoModel situacaoLiberacao, ref bool askForConfirmation, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askConfirmTransfAplic, ref bool askConfirmTransfTuboXAplic, ref Error errorMessage);
        RetornaTuboConfabModel? GetPieceConfab(string thirdPiece, ref Error errorMessage);
        RecuperarAplicXTuboModel GetApplication(string piecenumber, ref Error errorMessage);
        bool GetAccessories(DadosPadraoTuboModel dataPieceModel, ref BuscaAcessorioXFabricaSRQModel buscaAcessorioXFabricaSRQModel, ref Error errorMessage);
        List<BuscarDefeitosParamSRQCursorModel> GetDefects(DadosPadraoTuboModel dataPieceModel, ref Error errorMessage);
        List<ExibirRotaAplicacaoSRQCursorModel> GetRoute(DadosPadraoTuboModel dataPieceModel, ref Error errorMessage);
        List<BuscarDefRealizLibSRQCursorModel> GetDefectsDone(DadosPadraoTuboModel dataModel, ref Error errorMessage);
    }
}

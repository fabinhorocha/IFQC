using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services
{
    public interface ITrackingService
    {
        Piece GetPieceByTag(string tag, ref Error errorMessage);

        Application GetApplicationInformation(string OrderNumber, ref Error errorMessage);

        bool CreateOrder(int machine, string orderNumber, string customer, string norm, double? diameter, double? thickness, double? len, string grade, string thread, string heatTreatmentType, ref Error errorMessage);

        bool AddPipe(string orderNumber, string pipeName, bool srq, bool torno, bool inspection, bool pm, bool phosphate, bool balance, int? len, int? weight, string patio, int? lote, int? quadra, double? diametro, double? espessura, string corrida, int idTracking, string plant, string plantType, string productType, string libera, string surface, ref Error errorMessage);

        int? GetTrackingByTag(string tag, ref Error errorMessage);
        int? GetStationByTag(string tag, ref Error errorMessage);

        PieceEntry ValidatePieceEntry(string pieceName, ref Error errorMessage);

        bool UpdatePipe(int idTrackingUnit, bool srq, bool torno, bool inspection, bool pm, bool phosphate, bool balance, string plant, string plantType, string productType, string surface, bool srqExit, int pieceWeight, int pieceLength, ref Error errorMessage);

        bool SetStationId(int id, int idStation, ref Error errorMessage);

        PieceInformation GetPieceInformation(int idTracking, ref Error errorMessage);

    }
}

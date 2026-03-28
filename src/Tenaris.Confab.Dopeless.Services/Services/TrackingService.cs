using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Repositorys;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Domain.Services.Services
{
    public class TrackingService : ITrackingService
    {

        private readonly ITrackingRepository trackingRepository;

        public TrackingService(ITrackingRepository trackingRepository) { 
            this.trackingRepository = trackingRepository;
        }
        public Piece GetPieceByTag(string tag, ref Error errorMessage)
        {
 
            var idStation = trackingRepository.GetMachinesByTag(tag, ref errorMessage);
            if (idStation == null) return null;

            var piece =  trackingRepository.GetPieceByStation((int)idStation, ref errorMessage);
            
            if(piece == null) return null;

            piece.StructureFactory = trackingRepository.GetActualStructure(piece.idUnit, ref errorMessage);


            return piece;
        }


        public Application GetApplicationInformation(string OrderNumber, ref Error errorMessage)
        {

            return this.trackingRepository.GetApplicationInformation(OrderNumber, ref errorMessage);
            
        }

        public bool CreateOrder(int machine, string orderNumber, string customer, string norm, double? diameter, double? thickness, double? len, string grade, string thread, string heatTreatmentType, ref Error errorMessage)
        {

            return this.trackingRepository.CreateOrder(machine, orderNumber, customer, norm, diameter, thickness, len, grade, thread, heatTreatmentType, ref errorMessage);

        }

        public bool AddPipe(string orderNumber, string pipeName, bool srq, bool torno, bool inspection, bool pm, bool phosphate, bool balance, int? len, int? weight, string patio, int? lote, int? quadra, double? diametro, double? espessura, string corrida, int idTracking, string plant, string plantType, string productType, string libera, string surface, ref Error errorMessage)
        {
            var result = this.trackingRepository.AddPipe(orderNumber, pipeName, srq, torno, inspection, pm, phosphate, balance, len, weight, patio, lote, quadra, diametro, espessura, corrida, idTracking, plant, plantType, productType, libera, surface, ref errorMessage);

            return result;
        }

        public int? GetTrackingByTag(string tag, ref Error errorMessage)
        {
            return this.trackingRepository.GetTrackingByTag(tag, ref errorMessage);
        }

        public PieceEntry ValidatePieceEntry(string pieceName, ref Error errorMessage)
        {
            return this.trackingRepository.ValidatePieceEntry(pieceName, ref errorMessage);            
        }

        public bool UpdatePipe(int idTrackingUnit, bool srq, bool torno, bool inspection, bool pm, bool phosphate, bool balance, string plant, string plantType, string productType, string surface, bool srqExit, int pieceWeight, int pieceLength, ref Error errorMessage)
        {
            var result = this.trackingRepository.UpdatePipe(idTrackingUnit, srq, torno, inspection, pm, phosphate, balance, plant, plantType, productType, surface, srqExit, pieceWeight, pieceLength, ref errorMessage); 
            
            return result;
        }

        public bool SetStationId(int id, int idStation, ref Error errorMessage)
        {
            return this.trackingRepository.SetStationId(id, idStation, ref errorMessage);
        }

        public int? GetStationByTag(string tag, ref Error errorMessage)
        {
            return this.trackingRepository.GetStationByTag(tag, ref errorMessage);
        }

        public PieceInformation GetPieceInformation(int idTracking, ref Error errorMessage)
        {
            return this.trackingRepository.GetPieceInformation(idTracking, ref errorMessage);
        }
    }
}

using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Core.Interfaces.Services;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Dopeless.Domain.Core.Interfaces.Repositorys;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Infrastructure.Repository.Data.Repositorys
{
    public class TrackingRepository : ITrackingRepository
    {

        private readonly IConfiguration configuration;
        private readonly ILogService logger;
        public TrackingRepository(IConfiguration configuration, ILogService logger)
        {
            this.configuration = configuration;
            this.logger = logger;
        }


        public int? GetTrackingByTag(string tag, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    return conn.Query<int?>(@"TRACKING.GetTrackingByTag", new { tag }, commandType: System.Data.CommandType.StoredProcedure).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("GetTrackingByTag -> TRACKING.GetTrackingByTag", ex, new { tag }, ref errorMessage);
                    return null;
                }
            }
        }

        public int? GetStationByTag(string tag, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {

                    return conn.Query<int?>(@"TRACKING.GetStationByTag", new { tag }, commandType: System.Data.CommandType.StoredProcedure).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("GetStationByTag -> TRACKING.GetStationByTag", ex, new { tag }, ref errorMessage);
                    return null;
                }
            }
        }


        public int? GetMachinesByTag(string tag, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    return conn.Query<int?>(@"TRACKING.GetMachinesByTag", new { tag }, commandType: System.Data.CommandType.StoredProcedure).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("GetMachinesByTag -> TRACKING.GetMachinesByTag]", ex, new { tag }, ref errorMessage);
                    return null;
                }
            }
        }

        public Piece GetPieceByStation(int idStation, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    return conn.Query<Piece>(@"Vdi.GetUnitByStation", new { idStation }, commandType: System.Data.CommandType.StoredProcedure).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("GetPieceByStation -> Vdi.GetUnitByStation", ex, new { idStation }, ref errorMessage);
                    return null;
                }

            }
        }


        public List<Structure> GetActualStructure(int idunit, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    return conn.Query<Structure>(@"UNITPRODUCTION.getActualStructure", new { idunit }, commandType: System.Data.CommandType.StoredProcedure).ToList();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("GetActualStructure -> UNITPRODUCTION.getActualStructure", ex, new { idunit }, ref errorMessage);
                    return null;
                }
            }
        }

        public bool AddPipe(string orderNumber, string pipeName, bool srq, bool torno, bool inspection, bool pm, bool phosphate, bool balance, int? len, int? weight, string patio, int? lote, int? quadra, double? diametro, double? espessura, string corrida, int idTracking, string plant, string plantType, string productType, string libera, string surface, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    conn.Query(@"UNITPRODUCTION.AddPipe", new { 
                        orderNumber, 
                        pipeName, 
                        srq, 
                        torno, 
                        inspection, 
                        pm, 
                        phosphate, 
                        balance ,
                        len,
                        weight,
                        patio,
                        lote,
                        quadra,
                        diametro,
                        espessura,
                        corrida,
                        idTracking,
                        plant,
                        productType = plantType,
                        thread = productType,
                        libera,
                        surface
                    }, commandType: System.Data.CommandType.StoredProcedure);

                    return true;
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("AddPipe -> UNITPRODUCTION.AddPipe", ex, new
                    {
                        orderNumber,
                        pipeName,
                        srq,
                        torno,
                        inspection,
                        pm,
                        phosphate,
                        balance,
                        len,
                        weight,
                        patio,
                        lote,
                        quadra,
                        diametro,
                        espessura,
                        corrida,
                        idTracking,
                        plant,
                        plantType,
                        productType,
                        libera,
                        surface
                    }, ref errorMessage);

                    return false;
                }
            }
        }

        public bool CreateOrder(int machine, string orderNumber, string customer, string norm, double? diameter, double? thickness, double? len, string grade, string thread, string heatTreatmentType,  ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                DateTime referDate = DateTime.Now;
                int product = 2;
                var steelCode = "";
                var steelGrade = grade;
                var subNorm = "";

                diameter = diameter ?? 0;
                var maximumDiameter = diameter;
                var minimumDiameter = diameter;

                thickness = thickness ?? 0;
                var minimumthickness = thickness;
                var maximumthickness = thickness;

                len = len ?? 0;
                var minimumlen = len;
                var maximumlen = len;

                var program = 0;
                string observation = null;
                string pipeType = thread;

                customer = customer ?? "";

                try
                {
                    

                    conn.Query(@"[PRODUCTION].[CreateOrder]", 
                            new { 
                                referDate,
                                machine,
                                orderNumber,
                                product,
                                steelCode,
                                steelGrade,
                                customer,
                                norm,
                                subNorm,
                                diameter,
                                minimumDiameter,
                                maximumDiameter,
                                thickness,
                                minimumthickness,
                                maximumthickness,
                                len,
                                minimumlen,
                                maximumlen,
                                program,
                                observation,
                                pipeType,
                                heatTreatmentType

                            }, commandType: System.Data.CommandType.StoredProcedure).ToList();

                    return true;
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("CreateOrder -> [PRODUCTION].[CreateOrder]", ex, new
                    {
                        referDate,
                        machine,
                        orderNumber,
                        product,
                        steelCode,
                        steelGrade,
                        customer,
                        norm,
                        subNorm,
                        diameter,
                        minimumDiameter,
                        maximumDiameter,
                        thickness,
                        minimumthickness,
                        maximumthickness,
                        len,
                        minimumlen,
                        maximumlen,
                        program,
                        observation,
                        pipeType,
                        heatTreatmentType

                    }, ref errorMessage);

                    return false;
                }
            }
        }

        public Application GetApplicationInformation(string orderNumber, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    return conn.Query<Application>(@"[UNITPRODUCTION].[GetApplicationInformation]", new { orderNumber }, commandType: System.Data.CommandType.StoredProcedure).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("GetApplicationInformation -> UNITPRODUCTION.GetApplicationInformation]", ex, new { orderNumber }, ref errorMessage);
                    return null;
                }
            }
        }

        public PieceEntry ValidatePieceEntry(string pieceName, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    return conn.Query<PieceEntry>(@"[UNITPRODUCTION].[ValidatePieceEntry]", new { pieceName }, commandType: System.Data.CommandType.StoredProcedure).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("ValidatePieceEntry -> [UNITPRODUCTION].[ValidatePieceEntry]", ex, new { pieceName }, ref errorMessage);
                    return null;
                }
            }
        }

        public bool UpdatePipe(int idTrackingUnit, bool srq, bool torno, bool inspection, bool pm, bool phosphate, bool balance, string plant, string plantType, string productType, string surface, bool srqExit, int pieceWeight, int pieceLength, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    conn.Query(@"[UNITPRODUCTION].[UpdatePieceStatus]", new
                    {
                        idTrackingUnit,
                        srq,
                        torno,
                        inspection,
                        pm,
                        phosphate,
                        balance,
                        factory = plant,
                        productType = plantType,
                        product = productType,
                        srqExit,
                        pieceWeight,
                        pieceLength,
                        surface
                    }, commandType: System.Data.CommandType.StoredProcedure);

                    return true;
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("UpdatePipe -> [UNITPRODUCTION].[UpdatePieceStatus]", ex, new
                    {
                        idTrackingUnit,
                        srq,
                        torno,
                        inspection,
                        pm,
                        phosphate,
                        balance,
                        plant,
                        plantType,
                        productType,
                        srqExit,
                        pieceWeight,
                        pieceLength,
                        surface
                    }, ref errorMessage);

                    return false;
                }
            }
        }

        public bool SetStationId(int id, int idStation, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    conn.Query(@"[TRACKING].[setStationId]", new { id, idStation }, commandType: System.Data.CommandType.StoredProcedure);

                    return true;
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("SetStationId -> [TRACKING].[setStationId]", ex, new { id, idStation }, ref errorMessage);
                    return false;
                }
            }
        }

        public PieceInformation GetPieceInformation(int idTracking, ref Error errorMessage)
        {
            using (var conn = new SqlConnection(configuration.GetConnectionString("Level2")))
            {
                try
                {
                    return conn.Query<PieceInformation>(@"[UNITPRODUCTION].[GetPieceInformation]", new { idTracking }, commandType: System.Data.CommandType.StoredProcedure).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    logger.RegistrarExcecao("GetPieceInformation -> [UNITPRODUCTION].[GetPieceInformation]", ex, new { idTracking }, ref errorMessage);
                    return null;
                }
            }
        }


    }
}

using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Services;
using Tenaris.Confab.Dopeless.Application.DTO;

namespace Tenaris.Confab.Dopeless.Application.Interfaces
{
    public interface IApplicationServiceInOut
    {
        bool PieceEntry(string userCode, RequestPieceDTO pieceDto, bool confirmNewInput, ref bool askForConfirmation, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askConfirmTransfAplic, ref bool askConfirmTransfTuboXAplic, ref bool registerMTE, ref bool transferMTE, ref bool registerPulmao, ref ErrorDTO errorMessageDto);

        bool PieceReaded(string userCode, RequestPieceDTO pieceDto, ref bool askForConfirmationReturn, ref bool askForConfirmationMTE, ref bool askForConfirmationPulmaoD, ref bool askForConfirmationPulmaoG, ref List<AccessoriesDTO> accessories, ref List<InspectionDTO> inspections, ref List<NotesDTO> notes, ref List<GenericDTO> consumables, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetBusiness(int idUser, string station, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetPlant(int idUser, string business, string station, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetPlantType(string business, string plant, string productType, string surface, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetProductType(int idUser, string business, string plant, string station, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetSurface(int idUser, string business, string plant, string productType, string station, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetStation(int idUser, string business, string plant, string plantType, string productType, ref ErrorDTO errorMessageDto);



    }
}

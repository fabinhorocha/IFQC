using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Dopeless.Application.DTO;

namespace Tenaris.Confab.Dopeless.Application.Interfaces
{
    public interface IApplicationServiceInspection
    {
        ToolDTO GetTool(string code, ref ErrorDTO errorMessageDto);

        List<DefectsDTO> GetDefects(RequestDefectsDTO request, ref ErrorDTO errorMessageDto);

        List<DefectsDoneDTO> GetDefectsDone(RequestDefectsDoneDTO request, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetReasons(ref ErrorDTO errorMessageDto);      

        List<GenericDTO> GetTypesSolder(ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetTypesMTE(ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetPendenciesMTE(ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetWorkflowsMTE(int idUser, string typeMTE, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetPulmao(string idPlant, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetCourtyard(ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetCourt(string courtyard, ref ErrorDTO errorMessageDto);

        List<GenericDTO> GetPart(string courtyard, int court, ref ErrorDTO errorMessageDto);

    }
}

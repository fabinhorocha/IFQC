using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Dopeless.Application.DTO;

namespace Tenaris.Confab.Dopeless.Application.Interfaces
{
    public interface IApplicationServicePipe
    {
        PieceConfabDTO GetPieceConfab(string pieceThird, ref ErrorDTO errorMessageDto);

        PieceConfabDTO GetPieceURC(string pieceThird, ref ErrorDTO errorMessageDto);

        ResponsePipesDTO GetPipes(string ordernumber);

        bool GetAcessories(string userCode, RequestAccessoriesDTO request, ref List<AccessoriesDTO> accessories, ref ErrorDTO errorMessageDto);

        ResponsePieceTrackingDTO GetPieceByTag(string tag, ref ErrorDTO errorMessageDto);

        ResponseCreateDTO AddPipe(RequestAddPipeDTO requestAddPipeDTO);

        ResponsePieceInformationDTO GetPieceInformation(string tag, ref ErrorDTO errorMessageDto);

        ResponsePositionStationDTO GetPositionStation(RequestStructureFactory request, ref ErrorDTO errorMessageDto);

        List<ResponseTrackingDTO> GetTracking(string pipeNumber, string orderNumber, ref ErrorDTO errorMessageDto);

    }
}

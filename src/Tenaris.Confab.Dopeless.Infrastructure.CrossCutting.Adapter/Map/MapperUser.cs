using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Dopeless.Application.DTO.DTO;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Infrastructure.CrossCutting.Adapter.Map
{
    public class MapperUser : Profile
    {
        public MapperUser()
        {
            CreateMap<UserDTO, VerificarLoginSRQModel>()
                .ForMember(
                    dest => dest.p_usuario,
                    map => map.MapFrom(src => src.Id)
                ).ForMember(
                    dest => dest.p_senha,
                    map => map.MapFrom(src => src.Password)
                ).ForMember(
                    dest => dest.p_num_tentativas,
                    map => map.MapFrom(src => src.QtyRetry)
                );

            CreateMap<VerificarLoginSRQModel, UserDTO>()
                .ForMember(
                    dest => dest.Id,
                    map => map.MapFrom(src => src.p_usuario)
                ).ForMember(
                    dest => dest.Password,
                    map => map.MapFrom(src => src.p_senha)
                ).ForMember(
                    dest => dest.UserName,
                    map => map.MapFrom(src => src.p_nome == null || src.p_nome == "null" ? null : src.p_nome)
                ).ForMember(
                    dest => dest.MsgError,
                    map => map.MapFrom(src => src.p_msg_erro == null || src.p_msg_erro == "null" ? null : src.p_msg_erro)
                ).ForMember(
                    dest => dest.CodeError,
                    map => map.MapFrom(src => src.p_cod_erro)
                ).ForMember(
                    dest => dest.QtyRetry,
                    map => map.MapFrom(src => src.p_num_tentativas)
                ).ForMember(
                    dest => dest.IsAuthenticate,
                    map => map.MapFrom(src => src.p_cod_erro == null || src.p_cod_erro == LoginReturnEnum.OK)
                );


            CreateMap<ErrorModel, ErrorDTO>()
                .ForMember(
                    dest => dest.context,
                    map => map.MapFrom(src => src.p_contexto)
                ).ForMember(
                    dest => dest.description,
                    map => map.MapFrom(src => src.p_descricao)
                ).ForMember(
                    dest => dest.type,
                    map => map.MapFrom(src => src.p_tipo)
                ).ForMember(
                    dest => dest.codresponse,
                    map => map.MapFrom(src => src.p_cod_resposta)
                ).ForMember(
                    dest => dest.request,
                    map => map.MapFrom(src => src.p_requisicao)
                );
        }
    }
}

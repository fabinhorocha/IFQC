using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;

namespace Tenaris.Confab.Core.SRQ.Infrastrucuture.CrossCutting.Adapter.Map
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<RecuperarAplicXTuboModel, ConsitirUdtBeneficiamentoSRQModel>()
                .ForMember(
                    dest => dest.p_empr_cd,
                    map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
                );

            CreateMap<RecuperarAplicXTuboModel, VerificarRotaFabricaSRQModel>()
                .ForMember(
                    dest => dest.p_empr_cd,
                    map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
                );

            CreateMap<RecuperarAplicXTuboModel, BuscarDocPieSRQModel>()
               .ForMember(
                   dest => dest.p_empr_cd,
                   map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
               );

            CreateMap<RecuperarAplicXTuboModel, CarregarGridInspecaoModel>()
               .ForMember(
                   dest => dest.p_empr_cd,
                   map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
               );


            CreateMap<RecuperarAplicXTuboModel, RetornaTuboLinhaBenefModel>()
                .ForMember(
                    dest => dest.p_empr_cd,
                    map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
                );

            CreateMap<RecuperarAplicXTuboModel, VerificaPassagemComMTEModel>()
                .ForMember(
                    dest => dest.p_empr_cd,
                    map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
                );

            CreateMap<RecuperarAplicXTuboModel, VerificaNovaEntradaModel>()
              .ForMember(
                  dest => dest.p_empr_cd,
                  map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
              );

            CreateMap<RecuperarAplicXTuboModel, BuscarUdtSRQModel>();

            CreateMap<RecuperarAplicXTuboModel, RegistrarPassagemModel>()
              .ForMember(
                  dest => dest.p_empr_cd,
                  map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
              );

            CreateMap<Tuple<RecuperarAplicXTuboModel, RegistrarInspecaoModel>, MaterHInspExecModel>()
              .ForMember(
                  dest => dest.p_empr_cd,
                  map => map.MapFrom(src => src.Item2.p_empr_cd)
              ).ForMember(
                  dest => dest.p_fabr_cd,
                  map => map.MapFrom(src => src.Item2.p_fabr_cd)
              ).ForMember(
                  dest => dest.p_cada_cd_tp_fabrica,
                  map => map.MapFrom(src => src.Item2.p_cada_cd_tp_fabrica)
              ).ForMember(
                  dest => dest.p_tipr_cd,
                  map => map.MapFrom(src => src.Item2.p_tipr_cd)
              ).ForMember(
                  dest => dest.p_cada_cd_superficie,
                  map => map.MapFrom(src => src.Item2.p_cada_cd_superficie)
              ).ForMember(
                  dest => dest.p_potr_cd,
                  map => map.MapFrom(src => src.Item2.p_potr_cd)
              ).ForMember(
                  dest => dest.p_pie_cd,
                  map => map.MapFrom(src => src.Item2.p_pie_cd)
              ).ForMember(
                  dest => dest.p_pie_cd_rev,
                  map => map.MapFrom(src => src.Item2.p_pie_cd_rev)
              ).ForMember(
                  dest => dest.p_inpr_seq,
                  map => map.MapFrom(src => src.Item2.p_inpr_seq)
              ).ForMember(
                  dest => dest.p_infr_seq,
                  map => map.MapFrom(src => src.Item2.p_infr_seq)
              ).ForMember(
                  dest => dest.p_ietu_qt_verificada,
                  map => map.MapFrom(src => src.Item2.p_ietu_qt_verificada)
              ).ForMember(
                  dest => dest.p_ietu_in_result,
                  map => map.MapFrom(src => src.Item2.p_ietu_in_result)
              ).ForMember(
                  dest => dest.p_pie_cd,
                  map => map.MapFrom(src => src.Item2.p_pie_cd)
              ).ForMember(
                  dest => dest.p_ignorar_valor,
                  map => map.MapFrom(src => src.Item2.p_ignorar_valor)
              ).ForMember(
                  dest => dest.p_hiex_anexo,
                  map => map.MapFrom(src => src.Item2.p_hiex_anexo)
              ).ForMember(
                  dest => dest.p_apli_ct_entre,
                  map => map.MapFrom(src => src.Item1.p_apli_ct_entre)
              ).ForMember(
                  dest => dest.p_apli_nr_obra,
                  map => map.MapFrom(src => src.Item1.p_apli_nr_obra)
              ).ForMember(
                  dest => dest.p_apli_nr_linha,
                  map => map.MapFrom(src => src.Item1.p_apli_nr_linha)
              ).ForMember(
                  dest => dest.p_tubo_cd_fa,
                  map => map.MapFrom(src => src.Item1.p_tubo_cd_fa)
              ).ForMember(
                  dest => dest.p_tubo_dt_aa,
                  map => map.MapFrom(src => src.Item1.p_tubo_dt_aa)
              ).ForMember(
                  dest => dest.p_tubo_nr_se,
                  map => map.MapFrom(src => src.Item1.p_tubo_nr_se)
              );


            CreateMap<RegistrarPassagemModel, RegistrarPassagemUDT_E_LipoIDModel>();

            CreateMap<RecuperarAplicXTuboModel, RecuperarAcessorioSRQModel>()
             .ForMember(
                 dest => dest.p_empr_cd,
                 map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
             );

            CreateMap<RecuperarAplicXTuboModel, BuscaAcessorioXFabricaSRQModel>()
            .ForMember(
                dest => dest.p_empr_cd,
                map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
            );

            CreateMap<RecuperarDadosBeneSRQModel, BuscarTotaisBeneSrqModel>()
            .ForMember(
                dest => dest.P_EMPR_CD,
                map => map.MapFrom(src => src.p_empr_cd)
            ).ForMember(
                dest => dest.P_FABR_CD,
                map => map.MapFrom(src => src.p_fabr_cd)
            ).ForMember(
                dest => dest.P_CADA_CD_TP_FABRICA,
                map => map.MapFrom(src => src.p_cada_cd_tp_fabrica)
            ).ForMember(
                dest => dest.P_TIPR_CD,
                map => map.MapFrom(src => src.p_tipr_cd)
            ).ForMember(
                dest => dest.P_SUPERFICIE,
                map => map.MapFrom(src => src.p_cada_cd_superficie)
            ).ForMember(
                dest => dest.P_OBRA,
                map => map.MapFrom(src => src.p_apli_nr_obra)
            ).ForMember(
                dest => dest.P_LINHA,
                map => map.MapFrom(src => src.p_apli_nr_linha)
            ).ForMember(
                dest => dest.P_ENTREGA,
                map => map.MapFrom(src => src.p_apli_ct_entre)
            );


            CreateMap<RecuperarDadosBeneSRQModel, RecuperarAplicTuboSrqModel>()
            .ForMember(
                dest => dest.P_ANO,
                map => map.MapFrom(src => src.p_tubo_dt_aa)
            ).ForMember(
                dest => dest.P_FAB,
                map => map.MapFrom(src => src.p_tubo_cd_fa)
            ).ForMember(
                dest => dest.P_SEQ,
                map => map.MapFrom(src => src.p_tubo_nr_se)
            );

            CreateMap<ManterDefeitoIdentModel, RegistrarDefeitoModel>().ReverseMap();

            CreateMap<ManterDefInspModel, RegistrarDefeitoModel>().ReverseMap();

            CreateMap<Tuple<GerarMTEModel, RecuperarAplicXTuboModel, SituacaoLiberacaoModel>, GerarMTEModel>()
            .ForMember(
                dest => dest.p_mtew_cd,
                map => map.MapFrom(src => src.Item1.p_mtew_cd)
            )
            .ForMember(
                dest => dest.p_cada_cd_pendencia,
                map => map.MapFrom(src => src.Item1.p_cada_cd_pendencia)
            )
            .ForMember(
                dest => dest.p_cada_cd_tp_mte,
                map => map.MapFrom(src => src.Item1.p_cada_cd_tp_mte)
            )
            .ForMember(
                dest => dest.p_apli_nr_obra_dest,
                map => map.MapFrom(src => src.Item1.p_apli_nr_obra_dest)
            )
            .ForMember(
                dest => dest.p_apli_nr_linha_dest,
                map => map.MapFrom(src => src.Item1.p_apli_nr_linha_dest)
            )
            .ForMember(
                dest => dest.p_apli_ct_entre_dest,
                map => map.MapFrom(src => src.Item1.p_apli_ct_entre_dest)
            )
            .ForMember(
                dest => dest.p_empr_cd,
                map => map.MapFrom(src => src.Item3.p_empr_cd)
            ).ForMember(
                dest => dest.p_fabr_cd,
                map => map.MapFrom(src => src.Item3.p_fabr_cd)
            ).ForMember(
                dest => dest.p_cada_cd_tp_fabrica,
                map => map.MapFrom(src => src.Item3.p_cada_cd_tp_fabrica)
            ).ForMember(
                dest => dest.p_cada_cd_superficie,
                map => map.MapFrom(src => src.Item3.p_cada_cd_superficie)
            ).ForMember(
                dest => dest.p_tipr_cd,
                map => map.MapFrom(src => src.Item3.p_tipr_cd)
            ).ForMember(
                dest => dest.p_potr_cd,
                map => map.MapFrom(src => src.Item3.p_potr_cd)
            ).ForMember(
                dest => dest.p_tubo_cd_fa,
                map => map.MapFrom(src => src.Item3.p_tubo_cd_fa)
            ).ForMember(
                dest => dest.p_tubo_dt_aa,
                map => map.MapFrom(src => src.Item3.p_tubo_dt_aa)
            ).ForMember(
                dest => dest.p_tubo_nr_se,
                map => map.MapFrom(src => src.Item3.p_tubo_nr_se)
            ).ForMember(
                dest => dest.p_apli_nr_obra,
                map => map.MapFrom(src => src.Item2.p_apli_nr_obra)
            ).ForMember(
                dest => dest.p_apli_ct_entre,
                map => map.MapFrom(src => src.Item2.p_apli_ct_entre)
            ).ForMember(
                dest => dest.p_apli_nr_linha,
                map => map.MapFrom(src => src.Item2.p_apli_nr_linha)
            );

            CreateMap<GerarMTEModel, VerificarTransfAplicSRQModel>()
                .ForMember(
                dest => dest.p_apli_nr_obra_orig,
                map => map.MapFrom(src => src.p_apli_nr_obra)
            ).ForMember(
                dest => dest.p_apli_nr_linha_orig,
                map => map.MapFrom(src => src.p_apli_nr_linha)
            ).ForMember(
                dest => dest.p_apli_ct_entre_orig,
                map => map.MapFrom(src => src.p_apli_ct_entre)
            ).ForMember(
                dest => dest.p_apli_nr_obra_dest,
                map => map.MapFrom(src => src.p_apli_nr_obra_dest)
            ).ForMember(
                dest => dest.p_apli_nr_linha_dest,
                map => map.MapFrom(src => src.p_apli_nr_linha_dest)
            ).ForMember(
                dest => dest.p_apli_ct_entre_dest,
                map => map.MapFrom(src => src.p_apli_ct_entre_dest)
            );


            CreateMap<GerarMTEModel, VerificarTransfTuboXAplicSRQModel>()
            .ForMember(
                dest => dest.p_apli_nr_obra_orig,
                map => map.MapFrom(src => src.p_apli_nr_obra)
            ).ForMember(
                dest => dest.p_apli_nr_linha_orig,
                map => map.MapFrom(src => src.p_apli_nr_linha)
            ).ForMember(
                dest => dest.p_apli_ct_entre_orig,
                map => map.MapFrom(src => src.p_apli_ct_entre)
            ).ForMember(
                dest => dest.p_apli_nr_obra_dest,
                map => map.MapFrom(src => src.p_apli_nr_obra_dest)
            ).ForMember(
                dest => dest.p_apli_nr_linha_dest,
                map => map.MapFrom(src => src.p_apli_nr_linha_dest)
            ).ForMember(
                dest => dest.p_apli_ct_entre_dest,
                map => map.MapFrom(src => src.p_apli_ct_entre_dest)
            ).ForMember(
                dest => dest.p_tubo_cd_fa,
                map => map.MapFrom(src => src.p_tubo_cd_fa)
            ).ForMember(
                dest => dest.p_tubo_dt_aa,
                map => map.MapFrom(src => src.p_tubo_dt_aa)
            ).ForMember(
                dest => dest.p_tubo_nr_se,
                map => map.MapFrom(src => src.p_tubo_nr_se)
            );

            CreateMap<GerarMTEModel, AprovarDefeitosModel>().ReverseMap();

            CreateMap<RecuperarAplicXTuboModel, ExistePulmaoModel>().ReverseMap();

            CreateMap<RecuperarAplicXTuboModel, GerarDadosEtiquetaSRQModel>()
                .ForMember(
                    dest => dest.p_obra,
                    map => map.MapFrom(src => src.p_apli_nr_obra)
                    )
                 .ForMember(
                    dest => dest.p_linha,
                    map => map.MapFrom(src => src.p_apli_nr_linha)
                    )
                  .ForMember(
                    dest => dest.p_entre,
                    map => map.MapFrom(src => src.p_apli_ct_entre)
                    )
                   .ForMember(
                    dest => dest.p_dtaa,
                    map => map.MapFrom(src => src.p_tubo_dt_aa)
                    )
                    .ForMember(
                    dest => dest.p_cdfa,
                    map => map.MapFrom(src => src.p_tubo_cd_fa)
                    )
                     .ForMember(
                    dest => dest.p_nrse,
                    map => map.MapFrom(src => src.p_tubo_nr_se)
                    );


            CreateMap<Tuple<RecuperarAplicXTuboModel, SituacaoLiberacaoModel>, VerificaParamRetauModel>()
          .ForMember(
              dest => dest.p_apli_nr_obra,
              map => map.MapFrom(src => src.Item1.p_apli_nr_obra)
          )
          .ForMember(
              dest => dest.p_apli_nr_linha,
              map => map.MapFrom(src => src.Item1.p_apli_nr_linha)
          )
          .ForMember(
              dest => dest.p_apli_ct_entre,
              map => map.MapFrom(src => src.Item1.p_apli_ct_entre)
          )
          .ForMember(
              dest => dest.p_empr_cd,
              map => map.MapFrom(src => src.Item2.p_empr_cd)
          ).ForMember(
              dest => dest.p_fabr_cd,
              map => map.MapFrom(src => src.Item2.p_fabr_cd)
          ).ForMember(
              dest => dest.p_cada_cd_tp_fabrica,
              map => map.MapFrom(src => src.Item2.p_cada_cd_tp_fabrica)
          ).ForMember(
              dest => dest.p_cada_cd_superficie,
              map => map.MapFrom(src => src.Item2.p_cada_cd_superficie)
          ).ForMember(
              dest => dest.p_tipr_cd,
              map => map.MapFrom(src => src.Item2.p_tipr_cd)
          ).ForMember(
              dest => dest.p_potr_cd,
              map => map.MapFrom(src => src.Item2.p_potr_cd)
          ).ForMember(
              dest => dest.p_tubo_cd_fa,
              map => map.MapFrom(src => src.Item2.p_tubo_cd_fa)
          ).ForMember(
              dest => dest.p_tubo_dt_aa,
              map => map.MapFrom(src => src.Item2.p_tubo_dt_aa)
          ).ForMember(
              dest => dest.p_tubo_nr_se,
              map => map.MapFrom(src => src.Item2.p_tubo_nr_se)
          ).ForMember(
              dest => dest.p_tipo,
              map => map.MapFrom(src => src.Item2.p_situacao)
          );

        CreateMap<RecuperarAplicXTuboModel, RetornaObsUDTDestinoSRQModel>()
            .ForMember(
                dest => dest.P_EMPR_CD,
                map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
            ).ForMember(
              dest => dest.P_TUBO_CD_FA,
              map => map.MapFrom(src => src.p_tubo_cd_fa)
          ).ForMember(
              dest => dest.P_TUBO_DT_AA,
              map => map.MapFrom(src => src.p_tubo_dt_aa)
          ).ForMember(
              dest => dest.P_TUBO_NR_SE,
              map => map.MapFrom(src => src.p_tubo_nr_se)
          );

            CreateMap<RecuperarAplicXTuboModel, ManterObsUdtPostoModel>()
            .ForMember(
                dest => dest.P_EMPR_CD,
                map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
            ).ForMember(
              dest => dest.P_TUBO_CD_FA,
              map => map.MapFrom(src => src.p_tubo_cd_fa)
          ).ForMember(
              dest => dest.P_TUBO_DT_AA,
              map => map.MapFrom(src => src.p_tubo_dt_aa)
          ).ForMember(
              dest => dest.P_TUBO_NR_SE,
              map => map.MapFrom(src => src.p_tubo_nr_se)
          );

            CreateMap<RecuperarAplicXTuboModel, ManterBeneTuboConsumSRQModel>().ReverseMap();
        }
    }
}

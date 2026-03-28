using AutoMapper;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tenaris.Confab.Core.Log.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models;
using Tenaris.Confab.Core.SRQ.Domain.Models.Beneficiamentos;
using Tenaris.Confab.Core.SRQ.Domain.Models.Enums;
using Tenaris.Confab.Dopeless.Application.DTO;
using Tenaris.Confab.Dopeless.Domain.Models;

namespace Tenaris.Confab.Dopeless.Infrastructure.CrossCutting.Adapter.Map
{
    public class MapperUser : Profile
    {
        public MapperUser()
        {
            CreateMap<RequestUserDTO, VerificarLoginSRQModel>()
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

            CreateMap<VerificarLoginSRQModel, ResponseUserDTO>()
                .ForMember(
                    dest => dest.Id,
                    map => map.MapFrom(src => src.p_usuario)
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


            CreateMap<Error, ErrorDTO>()
                .ForMember(
                    dest => dest.context,
                    map => map.MapFrom(src => src.context)
                ).ForMember(
                    dest => dest.description,
                    map => map.MapFrom(src => src.description)
                ).ForMember(
                    dest => dest.type,
                    map => map.MapFrom(src => src.type)
                ).ForMember(
                    dest => dest.request,
                    map => map.MapFrom(src => src.request)
                );

            CreateMap<RetornaTuboConfabModel, PieceConfabDTO>()
                .ForMember(
                    dest => dest.PieceYear,
                    map => map.MapFrom(src => src.p_tubo_dt_aa)
                ).ForMember(
                    dest => dest.PiecePlant,
                    map => map.MapFrom(src => src.p_tubo_cd_fa)
                ).ForMember(
                    dest => dest.PieceSequence,
                    map => map.MapFrom(src => src.p_tubo_nr_se)                
               );

            CreateMap<RecuperarTuboConfabModel, PieceConfabDTO>()
                .ForMember(
                    dest => dest.PieceYear,
                    map => map.MapFrom(src => src.PO_TUBO_DT_AA)
                ).ForMember(
                    dest => dest.PiecePlant,
                    map => map.MapFrom(src => src.PO_TUBO_CD_FA)
                ).ForMember(
                    dest => dest.PieceSequence,
                    map => map.MapFrom(src => src.PO_TUBO_NR_SE)
               );


            CreateMap<RecuperarDadosInstrumentoModel, ToolDTO>()
                .ForMember(
                    dest => dest.Code,
                    map => map.MapFrom(src => src.p_cd_instrum)
                ).ForMember(
                    dest => dest.Description,
                    map => map.MapFrom(src => src.p_descr_instrum)
                ).ForMember(
                    dest => dest.NextCalibDate,
                    map => map.MapFrom(src => src.p_dt_prox_calib == null ? null : (DateTime?)Convert.ToDateTime(src.p_dt_prox_calib))
               );

            CreateMap<CarregarGridInspecaoCursorModel, InspectionDTO>()
                .ForMember(
                    dest => dest.TmpiSeq,
                    map => map.MapFrom(src => src.tmpi_seq)
                ).ForMember(
                    dest => dest.Business,
                    map => map.MapFrom(src => src.empr_cd)
                ).ForMember(
                    dest => dest.Plant,
                    map => map.MapFrom(src => src.fabr_cd)
               ).ForMember(
                    dest => dest.TmpiSeq,
                    map => map.MapFrom(src => src.tmpi_seq)
                ).ForMember(
                    dest => dest.IdProductType,
                    map => map.MapFrom(src => src.tdca_cd_tp_fabrica)
                ).ForMember(
                    dest => dest.ProductType,
                    map => map.MapFrom(src => src.cada_cd_tp_fabrica)
               ).ForMember(
                    dest => dest.Thread,
                    map => map.MapFrom(src => src.tipr_cd)
                ).ForMember(
                    dest => dest.IdSurface,
                    map => map.MapFrom(src => src.tdca_cd_superficie)
                ).ForMember(
                    dest => dest.Surface,
                    map => map.MapFrom(src => src.cada_cd_superficie)
               ).ForMember(
                    dest => dest.Station,
                    map => map.MapFrom(src => src.potr_cd)
                ).ForMember(
                    dest => dest.PieCd,
                    map => map.MapFrom(src => src.pie_cd)
                ).ForMember(
                    dest => dest.PieCdRev,
                    map => map.MapFrom(src => src.pie_cd_rev)
               ).ForMember(
                    dest => dest.InprSeq,
                    map => map.MapFrom(src => src.inpr_seq)
                ).ForMember(
                    dest => dest.PieSeq,
                    map => map.MapFrom(src => src.pie_seq)
                ).ForMember(
                    dest => dest.IntuCd,
                    map => map.MapFrom(src => src.intu_cd)
               ).ForMember(
                    dest => dest.IntuOldPlant,
                    map => map.MapFrom(src => src.intu_nr_old_fabrica)
                ).ForMember(
                    dest => dest.Description,
                    map => map.MapFrom(src => src.inpr_descr)
                ).ForMember(
                    dest => dest.IdTypeInsp,
                    map => map.MapFrom(src => src.tdca_cd_tp_insp)
               ).ForMember(
                    dest => dest.TypeInsp,
                    map => map.MapFrom(src => src.cada_cd_tp_insp)
                ).ForMember(
                    dest => dest.Tool,
                    map => map.MapFrom(src => src.inpr_reg_instr)
                ).ForMember(
                    dest => dest.NOkStationValid,
                    map => map.MapFrom(src => src.inpr_nok_posto_valida)
               ).ForMember(
                    dest => dest.TumeCd,
                    map => map.MapFrom(src => src.tume_cd)
                ).ForMember(
                    dest => dest.QtyNom,
                    map => map.MapFrom(src => src.inpr_qt_nominal)
                ).ForMember(
                    dest => dest.QtyMin,
                    map => map.MapFrom(src => src.inpr_qt_min)
               ).ForMember(
                    dest => dest.QtyMax,
                    map => map.MapFrom(src => src.inpr_qt_max)
                ).ForMember(
                    dest => dest.QtyAvg,
                    map => map.MapFrom(src => src.inpr_qt_media)
               ).ForMember(
                    dest => dest.RoleInspection,
                    map => map.MapFrom(src => src.inpr_regra_inspecao)
                ).ForMember(
                    dest => dest.Note,
                    map => map.MapFrom(src => src.inpr_nota)
                ).ForMember(
                    dest => dest.InfrSeq,
                    map => map.MapFrom(src => src.infr_seq)
               ).ForMember(
                    dest => dest.InfrAllPiece,
                    map => map.MapFrom(src => src.infr_para_toda_peca)
                ).ForMember(
                    dest => dest.InfrRequiredUser,
                    map => map.MapFrom(src => src.infr_obrigatoria_pelo_usuario)
                ).ForMember(
                    dest => dest.InfrRequired,
                    map => map.MapFrom(src => src.infr_obriga_preenchimento)
               ).ForMember(
                    dest => dest.IdTypeFreq,
                    map => map.MapFrom(src => src.tdca_cd_tp_freq)
                ).ForMember(
                    dest => dest.TypeFreq,
                    map => map.MapFrom(src => src.cada_cd_tp_freq)
                ).ForMember(
                    dest => dest.InfrQtyInsp,
                    map => map.MapFrom(src => src.infr_qt_insp)
               ).ForMember(
                    dest => dest.InfrQtyFreq,
                    map => map.MapFrom(src => src.infr_qt_frequencia)
                ).ForMember(
                    dest => dest.InfrQtyDisplac,
                    map => map.MapFrom(src => src.infr_qt_desloc)
                ).ForMember(
                    dest => dest.StationControl,
                    map => map.MapFrom(src => src.potr_cd_controle)
               ).ForMember(
                    dest => dest.IntuStation,
                    map => map.MapFrom(src => src.intu_in_posto)
                ).ForMember(
                    dest => dest.CodeAdd,
                    map => map.MapFrom(src => src.codigo_inclusao)
                ).ForMember(
                    dest => dest.DateAdd,
                    map => map.MapFrom(src => src.data_inclusao)
               ).ForMember(
                    dest => dest.CodeUpdate,
                    map => map.MapFrom(src => src.codigo_alteracao)
                ).ForMember(
                    dest => dest.DateUpdate,
                    map => map.MapFrom(src => src.data_alteracao)
                ).ForMember(
                    dest => dest.CodeExecInsp,
                    map => map.MapFrom(src => src.codigo_exec_insp)
               ).ForMember(
                    dest => dest.IdTypeConsumable,
                    map => map.MapFrom(src => src.tdca_cd_tp_consumivel)
                ).ForMember(
                    dest => dest.TypeConsumable,
                    map => map.MapFrom(src => src.cada_cd_tp_consumivel)
                ).ForMember(
                    dest => dest.SqfiSeq,
                    map => map.MapFrom(src => src.sqfi_seq)
               ).ForMember(
                    dest => dest.TypeUDT,
                    map => map.MapFrom(src => src.cada_cd_tp_udt)
                ).ForMember(
                    dest => dest.SubType,
                    map => map.MapFrom(src => src.cada_cd_subtipo)
                ).ForMember(
                    dest => dest.ReleaseInspFreq,
                    map => map.MapFrom(src => src.libera_insp_freq)
               ).ForMember(
                    dest => dest.FlagNotRemove,
                    map => map.MapFrom(src => src.flag_nao_retira)
               );


            CreateMap<RegisterInspectionDTO, RegistrarInspecaoModel>()
                .ForMember(
                    dest => dest.p_pie_cd,
                    map => map.MapFrom(src => src.PieCd)
                ).ForMember(
                    dest => dest.p_pie_cd_rev,
                    map => map.MapFrom(src => src.PieCdRev)
                ).ForMember(
                    dest => dest.p_inpr_seq,
                    map => map.MapFrom(src => src.InprSeq)
               ).ForMember(
                    dest => dest.p_infr_seq,
                    map => map.MapFrom(src => src.InfrSeq)
               ).ForMember(
                    dest => dest.p_ietu_qt_verificada,
                    map => map.MapFrom(src => src.QtyVerify)
                ).ForMember(
                    dest => dest.p_ietu_in_result,
                    map => map.MapFrom(src => src.InResult)
               ).ForMember(
                    dest => dest.p_ignorar_valor,
                    map => map.MapFrom(src => src.IgnoreValue)
               ).ForMember(
                    dest => dest.p_hiex_anexo,
                    map => map.MapFrom(src => src.AttachFile)
               ).ForMember(
                    dest => dest.p_hiex_seq,
                    map => map.MapFrom(src => src.Seq)
               ).ForMember(
                    dest => dest.p_hiex_anexo_out,
                    map => map.MapFrom(src => src.AttachFileOut)
               ).ForMember(
                    dest => dest.inpr_descr,
                    map => map.MapFrom(src => src.Description)
               ).ForMember(
                    dest => dest.p_instrumentos,
                    map => map.MapFrom(src => src.Tools)
               ).ForMember(
                    dest => dest.p_defeitos,
                    map => map.MapFrom(src => src.Defects)
               ).ReverseMap();


            CreateMap<BuscarRotaConsumiveisSRQCursorModel, GenericDTO>()
                .ForMember(
                   dest => dest.Id,
                   map => map.MapFrom(src => 0)
               ).ForMember(
                   dest => dest.Code,
                   map => map.MapFrom(src => src.CADA_CD_TP_CONSUMIVEL)
               ).ForMember(
                   dest => dest.Description,
                   map => map.MapFrom(src => src.CADA_DESCR)
               );

            CreateMap<ListarAcessoriosDispSRQCursorModel, AccessoriesDTO>()
               .ForMember(
                   dest => dest.Business,
                   map => map.MapFrom(src => P_EMPR_CD_ENUM.COIN)
               ).ForMember(
                   dest => dest.Plant,
                   map => map.MapFrom(src => src.FABR_CD)
               ).ForMember(
                   dest => dest.IdProductType,
                   map => map.MapFrom(src => src.TDCA_CD_TP_FABRICA)
               ).ForMember(
                   dest => dest.ProductType,
                   map => map.MapFrom(src => src.CADA_CD_TP_FABRICA)
               ).ForMember(
                   dest => dest.Thread,
                   map => map.MapFrom(src => src.TIPR_CD)
               ).ForMember(
                   dest => dest.IdSurface,
                   map => map.MapFrom(src => src.TDCA_CD_SUPERFICIE)
               ).ForMember(
                   dest => dest.Surface,
                   map => map.MapFrom(src => src.CADA_CD_SUPERFICIE)
               ).ForMember(
                   dest => dest.Station,
                   map => map.MapFrom(src => src.POTR_CD)
               ).ForMember(
                   dest => dest.ApplicationWork,
                   map => map.MapFrom(src => src.APLI_NR_OBRA)
               ).ForMember(
                   dest => dest.ApplicationLine,
                   map => map.MapFrom(src => src.APLI_NR_LINHA)
               ).ForMember(
                   dest => dest.ApplicationBetween,
                   map => map.MapFrom(src => src.APLI_CT_ENTRE)
               ).ForMember(
                   dest => dest.PieceYear,
                   map => map.MapFrom(src => src.TUBO_DT_AA)
               ).ForMember(
                   dest => dest.PiecePlant,
                   map => map.MapFrom(src => src.TUBO_CD_FA)
               ).ForMember(
                   dest => dest.PieceSequence,
                   map => map.MapFrom(src => src.TUBO_NR_SE)
               ).ForMember(
                   dest => dest.PieceThird,
                   map => map.MapFrom(src => src.TUBO_NR_TB_TERC)
               ).ForMember(
                   dest => dest.QtyKG,
                   map => map.MapFrom(src => src.TUBO_QT_KG)
               ).ForMember(
                   dest => dest.QtyMMlength,
                   map => map.MapFrom(src => src.TUBO_QT_MM_CO)
               ).ForMember(
                   dest => dest.ApplQtyInchDiam,
                   map => map.MapFrom(src => src.APLI_QT_POL_DIAM)
               ).ForMember(
                   dest => dest.CdDiameter,
                   map => map.MapFrom(src => src.TUME_CD1_DIAM)
               ).ForMember(
                   dest => dest.ApplQtyInchThickness,
                   map => map.MapFrom(src => src.APLI_QT_POL_ESPES)
               ).ForMember(
                   dest => dest.CdThickness,
                   map => map.MapFrom(src => src.TUME_CD2_ESPES)
               ).ForMember(
                   dest => dest.IdTypeUDT,
                   map => map.MapFrom(src => src.TDCA_CD_TP_UDT)
               ).ForMember(
                   dest => dest.DescTypeUDT,
                   map => map.MapFrom(src => src.CADA_CD_TP_UDT)
               ).ForMember(
                   dest => dest.TypeUDT,
                   map => map.MapFrom(src => src.TP_UDT)
               ).ForMember(
                   dest => dest.RunThird,
                   map => map.MapFrom(src => src.CORR_CD_TERC)
               ).ForMember(
                   dest => dest.PieSEQ,
                   map => map.MapFrom(src => src.PIE_SEQ)
               ).ForMember(
                   dest => dest.PieCD,
                   map => map.MapFrom(src => src.PIE_CD)
               ).ForMember(
                   dest => dest.PieCdRev,
                   map => map.MapFrom(src => src.PIE_CD_REV)
               ).ForMember(
                   dest => dest.DescBusiness,
                   map => map.MapFrom(src => src.DESCR_EMPRESA)
               ).ForMember(
                   dest => dest.DescPlant,
                   map => map.MapFrom(src => src.DESCR_FABRICA)
               ).ForMember(
                   dest => dest.DescProductType,
                   map => map.MapFrom(src => src.DESCR_TIPO_PROD)
               ).ForMember(
                   dest => dest.DescSurface,
                   map => map.MapFrom(src => src.DESCR_SUPERFICIE)
               ).ForMember(
                   dest => dest.Norm,
                   map => map.MapFrom(src => src.NORMA)
               ).ForMember(
                   dest => dest.Grade,
                   map => map.MapFrom(src => src.GRAU)
               ).ForMember(
                   dest => dest.Courtyard,
                   map => map.MapFrom(src => src.OLAR_PATIO)
               ).ForMember(
                   dest => dest.Court,
                   map => map.MapFrom(src => src.OLAR_QUADRA)
               ).ForMember(
                   dest => dest.Part,
                   map => map.MapFrom(src => src.OLAR_LOTE)
               );


            CreateMap<RegisterAccessoriesDTO, ManterTuboXAcessSRQModel>()
                .ForMember(
                   dest => dest.p_lpac_ponta,
                   map => map.MapFrom(src => src.Tip)
               )
               .ForMember(
                   dest => dest.p_cada_cd_tp_acessorio,
                   map => map.MapFrom(src => src.Type)
               ).ForMember(
                   dest => dest.p_cada_cd_sub_tp_acessorio,
                   map => map.MapFrom(src => src.SubType)
               ).ForMember(
                   dest => dest.p_udt_dt_aa,
                   map => map.MapFrom(src => src.PieceYear)
              ).ForMember(
                   dest => dest.p_udt_cd_fa,
                   map => map.MapFrom(src => src.PiecePlant)
              ).ForMember(
                   dest => dest.p_udt_nr_se,
                   map => map.MapFrom(src => src.PieceSequence)
               );

            CreateMap<RecuperarAplicXTuboModel, ResponseApplicationDTO>()
                .ForMember(
                    dest => dest.ApplicationWork,
                    map => map.MapFrom(src => src.p_apli_nr_obra)
                )
                .ForMember(
                    dest => dest.ApplicationLine,
                    map => map.MapFrom(src => src.p_apli_nr_linha)
                )
                .ForMember(
                    dest => dest.ApplicationBetween,
                    map => map.MapFrom(src => src.p_apli_ct_entre)
                );

            CreateMap<BuscarTuboConsultaSRQCursorModel, PipesDTO>()
                .ForMember(
                    dest => dest.PipeNumber,
                    map => map.MapFrom(src => src.TUBO_DT_AA.ToString().PadLeft(2, '0') + " " + src.TUBO_CD_FA + " " + src.TUBO_NR_SE.ToString().PadLeft(6, '0'))
                ).ForMember(
                    dest => dest.ThirdPipe,
                    map => map.MapFrom(src => src.TUBO_NR_TB_TERC)
                );

            CreateMap<RegisterDefectDTO, RegistrarDefeitoModel>()
                .ForMember(
                    dest => dest.p_acao,
                    map => map.MapFrom(src => src.Action)
                ).ForMember(
                    dest => dest.p_cada_cd_motivo,
                    map => map.MapFrom(src => src.Reason)
                ).ForMember(
                    dest => dest.p_cada_cd_tp_solda,
                    map => map.MapFrom(src => src.TypeSolder)
                ).ForMember(
                    dest => dest.p_dits_descr_def,
                    map => map.MapFrom(src => src.DitsDefectDescr)
                ).ForMember(
                    dest => dest.p_dits_ext_def,
                    map => map.MapFrom(src => src.DitsDefectExt)
                ).ForMember(
                    dest => dest.p_dits_nr,
                    map => map.MapFrom(src => src.DitsNr)
                ).ForMember(
                    dest => dest.p_dits_pos_def,
                    map => map.MapFrom(src => src.DitsDefectPos)
                ).ForMember(
                    dest => dest.p_dits_prof_def,
                    map => map.MapFrom(src => src.DitsDefectProf)
                ).ForMember(
                    dest => dest.p_operador,
                    map => map.MapFrom(src => src.UserCode)
                ).ForMember(
                    dest => dest.p_otde_cd,
                    map => map.MapFrom(src => src.DefectCod)
                ).ForMember(
                    dest => dest.p_posto,
                    map => map.MapFrom(src => src.Station)
                ).ForMember(
                    dest => dest.p_rpef_seq,
                    map => map.MapFrom(src => src.RepairSeq)
                ).ForMember(
                    dest => dest.p_seq_defeito,
                    map => map.MapFrom(src => src.DefectSeq)
                ).ForMember(
                    dest => dest.p_sinete,
                    map => map.MapFrom(src => src.Mark)
                ).ForMember(
                    dest => dest.p_intu_nr,
                    map => map.MapFrom(src => src.IntuNr)
                );

            CreateMap<BuscarDefeitosParamSRQCursorModel, DefectsDTO>()
               .ForMember(
                   dest => dest.Id,
                   map => map.MapFrom(src => src.PADE_ID)
               ).ForMember(
                   dest => dest.Code,
                   map => map.MapFrom(src => src.OTDE_CD)
               ).ForMember(
                   dest => dest.Description,
                   map => map.MapFrom(src => src.OTDE_CD + " - " + src.OTDE_DESCR)
               ).ForMember(
                   dest => dest.TypeCd,
                   map => map.MapFrom(src => src.TDCA_CD_TP_DEFEITO)
               ).ForMember(
                   dest => dest.Type,
                   map => map.MapFrom(src => src.CADA_CD_TP_DEFEITO)
               ).ForMember(
                   dest => dest.Paramns,
                   map => map.MapFrom(src => src.PARAMETRIZACAO)
               );

            CreateMap<BuscarDefRealizLibSRQCursorModel, DefectsDoneDTO>()
              .ForMember(
                  dest => dest.StatusRepair,
                  map => map.MapFrom(src => src.CADA_CD_SIT_REPARO)
              ).ForMember(
                  dest => dest.Code,
                  map => map.MapFrom(src => src.OTDE_CD)
              ).ForMember(
                  dest => dest.Description,
                  map => map.MapFrom(src => src.DITU_DESC_DEF)
              ).ForMember(
                  dest => dest.IntuNr,
                  map => map.MapFrom(src => src.INTU_NR)
              ).ForMember(
                  dest => dest.CutId,
                  map => map.MapFrom(src => src.IND_CORTE)
              ).ForMember(
                  dest => dest.CutSize,
                  map => map.MapFrom(src => src.TAMANHO_CORTE)
              ).ForMember(
                  dest => dest.DitsDefectProf,
                  map => map.MapFrom(src => src.DITS_PROF_DEF)
              ).ForMember(
                  dest => dest.DituDefectExt,
                  map => map.MapFrom(src => src.DITU_EXT_DEF)
              ).ForMember(
                  dest => dest.DituDefectPos,
                  map => map.MapFrom(src => src.DITU_POS_DEF)
              ).ForMember(
                  dest => dest.DituNr,
                  map => map.MapFrom(src => src.DITU_NR)
              ).ForMember(
                  dest => dest.InDefect,
                  map => map.MapFrom(src => src.IN_DEFEITO)
              ).ForMember(
                  dest => dest.InPendent,
                  map => map.MapFrom(src => src.IN_PENDENTE)
              ).ForMember(
                  dest => dest.New,
                  map => map.MapFrom(src => src.NOVO)
              ).ForMember(
                  dest => dest.Reason,
                  map => map.MapFrom(src => src.CADA_CD_MOTIVO)
              ).ForMember(
                  dest => dest.TypeSolder,
                  map => map.MapFrom(src => src.CADA_CD_TP_SOLDA)
              ).ForMember(
                  dest => dest.StatusDone,
                  map => map.MapFrom(src => src.DITU_IN_SITU_CORRIG)
              ).ForMember(
                  dest => dest.StatusOld,
                  map => map.MapFrom(src => src.SITUACAO_ANTERIOR)
              ).ForMember(
                  dest => dest.RetID,
                  map => map.MapFrom(src => src.RETB_ID)
              ).ForMember(
                  dest => dest.StationDetect,
                  map => map.MapFrom(src => src.POTR_CD_DETEC)
              ).ForMember(
                  dest => dest.StationRelease,
                  map => map.MapFrom(src => src.IN_POSTO_LIBERA)
              ).ForMember(
                  dest => dest.StationToDo,
                  map => map.MapFrom(src => src.IN_POSTO_REALIZA)
              ).ForMember(
                  dest => dest.Sinete,
                  map => map.MapFrom(src => src.QUSO_TE_SINETE)
              );

            CreateMap<CadastroSRQModel, GenericDTO>()
               .ForMember(
                   dest => dest.Id,
                   map => map.MapFrom(src => src.tdca_cd)
               ).ForMember(
                   dest => dest.Code,
                   map => map.MapFrom(src => src.cada_cd)
               ).ForMember(
                   dest => dest.Description,
                   map => map.MapFrom(src => src.cada_descr)
               ).ReverseMap();


            CreateMap<BuscarWorkflowMTESRQCursorModel, GenericDTO>()
               .ForMember(
                   dest => dest.Id,
                   map => map.MapFrom(src => Convert.ToInt32(src.MTEW_CD))
               ).ForMember(
                   dest => dest.Code,
                   map => map.MapFrom(src => src.MTEW_CD.ToString())
               ).ForMember(
                   dest => dest.Description,
                   map => map.MapFrom(src => src.MTEW_PROCESSO_DESCR)
               );

            CreateMap<Piece, ResponsePieceTrackingDTO>().ReverseMap();

            CreateMap<Structure, StructureDTO>().ReverseMap();

            CreateMap<MteDTO, GerarMTEModel>()
               .ForMember(
                   dest => dest.p_mtew_cd,
                   map => map.MapFrom(src => src.CodeWorkflow)
               ).ForMember(
                   dest => dest.p_cada_cd_pendencia,
                   map => map.MapFrom(src => src.CodePendency)
               ).ForMember(
                   dest => dest.p_cada_cd_tp_mte,
                   map => map.MapFrom(src => src.TypeMTE)
               ).ForMember(
                   dest => dest.p_apli_nr_obra_dest,
                   map => map.MapFrom(src => src.ApplicationWorkTo)
               ).ForMember(
                   dest => dest.p_apli_ct_entre_dest,
                   map => map.MapFrom(src => src.ApplicationBetweenTo)
               ).ForMember(
                   dest => dest.p_apli_nr_linha_dest,
                   map => map.MapFrom(src => src.ApplicationLineTo)
               );
            

            CreateMap<BuscarFornecTpConsSRQCursorModel, GenericDTO>()
                .ForMember(
                   dest => dest.Id,
                   map => map.MapFrom(src => src.TDCA_CD)
               ).ForMember(
                   dest => dest.Code,
                   map => map.MapFrom(src => src.CADA_CD)
               ).ForMember(
                   dest => dest.Description,
                   map => map.MapFrom(src => src.CADA_DESCR)
               ).ReverseMap();

            CreateMap<BuscarPulmaoF1SRQCursorModel, GenericDTO>()
               .ForMember(
                   dest => dest.Id,
                   map => map.MapFrom(src => 0)
               ).ForMember(
                   dest => dest.Code,
                   map => map.MapFrom(src => src.pulm_cd)
               ).ForMember(
                   dest => dest.Description,
                   map => map.MapFrom(src => src.pulm_descr)
               ).ReverseMap();

            CreateMap<BuscarPatioSRQCursorModel, GenericDTO>()
               .ForMember(
                   dest => dest.Id,
                   map => map.MapFrom(src => 0)
               ).ForMember(
                   dest => dest.Code,
                   map => map.MapFrom(src => src.olar_patio)
               ).ForMember(
                   dest => dest.Description,
                   map => map.MapFrom(src => src.olar_patio)
               ).ReverseMap();


            CreateMap<BuscarQuadraSRQCursorModel, GenericDTO>()
              .ForMember(
                  dest => dest.Id,
                  map => map.MapFrom(src => 0)
              ).ForMember(
                  dest => dest.Code,
                  map => map.MapFrom(src => src.olar_quadra.ToString())
              ).ForMember(
                  dest => dest.Description,
                  map => map.MapFrom(src => src.olar_quadra.ToString())
              ).ReverseMap();

            CreateMap<BuscarLoteSRQCursorModel, GenericDTO>()
             .ForMember(
                 dest => dest.Id,
                 map => map.MapFrom(src => 0)
             ).ForMember(
                 dest => dest.Code,
                 map => map.MapFrom(src => src.olar_lote.ToString())
             ).ForMember(
                 dest => dest.Description,
                 map => map.MapFrom(src => src.olar_lote.ToString())
             ).ReverseMap();


            CreateMap<RotaConsumivelSRQModel, RouteConsumableDTO>()
                .ForMember(
                 dest => dest.Qty,
                 map => map.MapFrom(src => src.ROCO_QTDE)
             )
             .ForMember(
                 dest => dest.TumeCd,
                 map => map.MapFrom(src => src.TUME_CD)
             ).ReverseMap();

            CreateMap<RegisterPulmaoDTO, RegistrarTuboPulmaoModel>()
            .ForMember(
                 dest => dest.p_pulm_cd,
                 map => map.MapFrom(src => src.Code)
             )
             .ForMember(
                 dest => dest.p_olar_patio,
                 map => map.MapFrom(src => src.Courtyard)
             ).ForMember(
                 dest => dest.p_olar_quadra,
                 map => map.MapFrom(src => src.Court)
             ).ForMember(
                 dest => dest.p_olar_lote,
                 map => map.MapFrom(src => src.Part)
             ).ReverseMap();

            CreateMap<BuscarAcessoStrFabCursorModel, GenericDTO>()
            .ForMember(
                dest => dest.Id,
                map => map.MapFrom(src => 0)
            ).ForMember(
                dest => dest.Code,
                map => map.MapFrom(src => src.CODIGO)
            ).ForMember(
                dest => dest.Description,
                map => map.MapFrom(src => src.DESCRICAO)
            ).ReverseMap();


            CreateMap<RetornaObsUDTDestinoSRQCursorModel, NotesDTO>()
               .ForMember(
                   dest => dest.Date,
                   map => map.MapFrom(src => src.OBSU_DT)
               ).ForMember(
                   dest => dest.StationOrigin,
                   map => map.MapFrom(src => src.ORIGEM)
               ).ForMember(
                   dest => dest.Note,
                   map => map.MapFrom(src => src.OBSU_OBSERVACAO)
              ).ForMember(
                   dest => dest.StationName,
                   map => map.MapFrom(src => src.POTR_NM)
               );


            CreateMap<RegisterNotesDTO, RegistrarObsModel>()
               .ForMember(
                   dest => dest.P_POTR_CD,
                   map => map.MapFrom(src => src.StationOrigin)
               ).ForMember(
                   dest => dest.P_POTR_CD_DESTINO,
                   map => map.MapFrom(src => src.StationDest)
               ).ForMember(
                   dest => dest.P_OBSU_OBSERVACAO,
                   map => map.MapFrom(src => src.Note)
              );

            CreateMap<RegisterConsumableDTO, RegistrarConsumivelModel>()
              .ForMember(
                  dest => dest.p_cada_cd_tp_consumivel,
                  map => map.MapFrom(src => src.Type)
              ).ForMember(
                  dest => dest.p_cada_cd_fornec_consumivel,
                  map => map.MapFrom(src => src.Supplier)
              ).ForMember(
                  dest => dest.p_cod_material,
                  map => map.MapFrom(src => src.CodeMaterial)
             ).ForMember(
                  dest => dest.p_lpco_lote_material,
                  map => map.MapFrom(src => src.BatchMaterial)
             ).ForMember(
                  dest => dest.p_lpco_qtde,
                  map => map.MapFrom(src => src.Qty)
             ).ForMember(
                  dest => dest.p_tume_cd,
                  map => map.MapFrom(src => src.TumeCd)
             );

            CreateMap<ExibirRotaAplicacaoSRQCursorModel, GenericDTO>()
              .ForMember(
                  dest => dest.Id,
                  map => map.MapFrom(src => -1)
              ).ForMember(
                  dest => dest.Code,
                  map => map.MapFrom(src => src.POTR_CD)
              ).ForMember(
                  dest => dest.Description,
                  map => map.MapFrom(src => src.POTR_NM)
              );

            CreateMap<PieceInformation, ResponsePieceInformationDTO>()
                .ForMember(
                  dest => dest.PieceNumber,
                  map => map.MapFrom(src => src.TubeName)
              ).ForMember(
                  dest => dest.OrderName,
                  map => map.MapFrom(src => src.OrderNumber)
              ).ForMember(
                  dest => dest.Surface,
                  map => map.MapFrom(src => src.Surface)
              ).ForMember(
                  dest => dest.Plant,
                  map => map.MapFrom(src => src.Plant)
              ).ForMember(
                  dest => dest.PlantType,
                  map => map.MapFrom(src => src.ProductType)
              ).ForMember(
                  dest => dest.ProductType,
                  map => map.MapFrom(src => src.Thread)
              ).ForMember(
                  dest => dest.IdTracking,
                  map => map.MapFrom(src => src.IdTracking)
              ).ForMember(
                  dest => dest.IdUnit,
                  map => map.MapFrom(src => src.IdUnit)
              );


            CreateMap<PosicaoPostoModel, ResponsePositionStationDTO>()
               .ForMember(
                dest => dest.LastStation,
                map => map.MapFrom(src => src.ULTIMO_LIBERADO)
            )
            .ForMember(
                dest => dest.NextStation,
                map => map.MapFrom(src => src.PROXIMO_POSTO)
            ).ReverseMap();


            CreateMap<BuscarTrackingSRQCursorModel, ResponseTrackingDTO>()
               .ForMember(
                dest => dest.Business,
                map => map.MapFrom(src => src.EMPR_CD)
            )
            .ForMember(
                dest => dest.DescBusiness,
                map => map.MapFrom(src => src.DESCR_EMPRESA)
            ).ForMember(
                dest => dest.Plant,
                map => map.MapFrom(src => src.FABR_CD)
            ).ForMember(
                dest => dest.DescPlant,
                map => map.MapFrom(src => src.DESCR_FABRICA)
            ).ForMember(
                dest => dest.IdPlant,
                map => map.MapFrom(src => src.TDCA_CD_TP_FABRICA)
            ).ForMember(
                dest => dest.TypePlant,
                map => map.MapFrom(src => src.CADA_CD_TP_FABRICA)
            ).ForMember(
                dest => dest.ProductType,
                map => map.MapFrom(src => src.TIPR_CD)
            ).ForMember(
                dest => dest.DescProductType,
                map => map.MapFrom(src => src.DESCR_TIPO_PROD)
            ).ForMember(
                dest => dest.IdSurface,
                map => map.MapFrom(src => src.TDCA_CD_SUPERFICIE)
            ).ForMember(
                dest => dest.Surface,
                map => map.MapFrom(src => src.CADA_CD_SUPERFICIE)
            ).ForMember(
                dest => dest.DescSurface,
                map => map.MapFrom(src => src.DESCR_SUPERFICIE)
            ).ForMember(
                dest => dest.Station,
                map => map.MapFrom(src => src.POTR_CD)
            ).ForMember(
                dest => dest.NameStation,
                map => map.MapFrom(src => src.NOME_POSTO)
            ).ForMember(
                dest => dest.PipeNumber,
                map => map.MapFrom(src => src.TUBO_DT_AA.ToString().PadLeft(2, '0') + " " + src.TUBO_CD_FA + " " + src.TUBO_NR_SE.ToString().PadLeft(6, '0'))
            ).ForMember(
                dest => dest.DateRelease,
                map => map.MapFrom(src => src.DT_LIBERACAO)
            ).ForMember(
                dest => dest.StatusUDT,
                map => map.MapFrom(src => src.SITUACAO_UDT)
            ).ForMember(
                dest => dest.IdFunc,
                map => map.MapFrom(src => src.MATRI_FUNC)
            ).ForMember(
                dest => dest.NameFunc,
                map => map.MapFrom(src => src.NOME_FUNC)
            ).ForMember(
                dest => dest.CodeDelete,
                map => map.MapFrom(src => src.CODIGO_EXCLUSAO)
            ).ForMember(
                dest => dest.DateDelete,
                map => map.MapFrom(src => src.DATA_EXCLUSAO)
            ).ForMember(
                dest => dest.MtesCd,
                map => map.MapFrom(src => src.MTES_CD)
            ).ForMember(
                dest => dest.MtesRev,
                map => map.MapFrom(src => src.MTES_REV)
            ).ForMember(
                dest => dest.Batch,
                map => map.MapFrom(src => src.LOPR_CD2)
            ).ForMember(
                dest => dest.DateBlock,
                map => map.MapFrom(src => src.DATA_BLOQUEIO)
            ).ForMember(
                dest => dest.NameFuncDelete,
                map => map.MapFrom(src => src.NOME_FUNC_EXCLUSAO)
            ).ForMember(
                dest => dest.PipeURC,
                map => map.MapFrom(src => src.TUBO_URC)
            ).ReverseMap();
        }
    }
}

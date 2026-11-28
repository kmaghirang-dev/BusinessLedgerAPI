using AutoMapper;
using BusinessLedger.Application.BusinessRecords.Commands.Create;
using BusinessLedger.Application.BusinessRecords.Commands.Toggle;
using BusinessLedger.Application.BusinessRecords.Commands.Update;

namespace BusinessLedger.Application.BusinessRecords.Dtos
{
    public class BusinessRecordsProfile : Profile
    {
        public BusinessRecordsProfile()
        {
            CreateMap<Domain.Entities.BusinessRecord, GetAllBusinessRecordsDto>()
                .ForMember(dest => dest.MoneyIn, opt => opt.Ignore())
                .ForMember(dest => dest.MoneyOut, opt => opt.Ignore())
                .ForMember(dest => dest.NetIncome, opt => opt.Ignore())
                .ForMember(dest => dest.Outstanding, opt => opt.Ignore())
                .ForMember(dest => dest.TransactionCount, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated.ToString("MM-dd-yyyy")))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => src.DateUpdated.ToString("MM-dd-yyyy")));

            CreateMap<Domain.Entities.BusinessRecord, GetByIdBusinessRecordDto>()
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated.ToString("MM-dd-yyyy")))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => src.DateUpdated.ToString("MM-dd-yyyy")));

            CreateMap<CreateBusinessRecordCommand, Domain.Entities.BusinessRecord>()
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            CreateMap<UpdateBusinessRecordCommand, Domain.Entities.BusinessRecord>()
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<ToggleBusinessRecordCommand, Domain.Entities.BusinessRecord>()
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => DateTime.Now));
        }
    }
}

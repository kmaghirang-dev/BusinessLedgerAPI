using AutoMapper;
using BusinessLedger.Application.Transactions.Commands.Create;
using BusinessLedger.Application.Transactions.Commands.Update;
using BusinessLedger.Domain.Constants;

namespace BusinessLedger.Application.Transactions.Dtos
{
    public class TransactionsProfile : Profile
    {
        public TransactionsProfile()
        {
            // A status without a financial effect is treated as outstanding, so it is never shown as cash.
            CreateMap<Domain.Entities.Transaction, GetAllTransactionsDto>()
                .ForMember(dest => dest.FinancialEffectCode, opt => opt.MapFrom(src =>
                    src.TransactionStatus != null && src.TransactionStatus.ParentDropDownDetail != null
                        ? src.TransactionStatus.ParentDropDownDetail.Code
                        : FinancialEffectCodes.Outstanding))
                .ForMember(dest => dest.TransactionDate, opt => opt.MapFrom(src => src.TransactionDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated.ToString("MM-dd-yyyy")))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => src.DateUpdated.ToString("MM-dd-yyyy")));

            CreateMap<Domain.Entities.Transaction, GetByIdTransactionDto>()
                .ForMember(dest => dest.FinancialEffectCode, opt => opt.MapFrom(src =>
                    src.TransactionStatus != null && src.TransactionStatus.ParentDropDownDetail != null
                        ? src.TransactionStatus.ParentDropDownDetail.Code
                        : FinancialEffectCodes.Outstanding))
                .ForMember(dest => dest.TransactionDate, opt => opt.MapFrom(src => src.TransactionDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated.ToString("MM-dd-yyyy")))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => src.DateUpdated.ToString("MM-dd-yyyy")));

            CreateMap<CreateTransactionCommand, Domain.Entities.Transaction>()
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.Remarks) ? null : src.Remarks.Trim()))
                .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            CreateMap<UpdateTransactionCommand, Domain.Entities.Transaction>()
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.Remarks) ? null : src.Remarks.Trim()))
                .ForMember(dest => dest.DateUpdated, opt => opt.MapFrom(src => DateTime.Now));
        }
    }
}

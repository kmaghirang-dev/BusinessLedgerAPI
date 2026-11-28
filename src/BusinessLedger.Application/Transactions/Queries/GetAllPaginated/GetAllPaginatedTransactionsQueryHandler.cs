using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.Common;
using BusinessLedger.Application.Transactions.Dtos;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Models;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.Transactions.Queries.GetAllPaginated
{
    public class GetAllPaginatedTransactionsQueryHandler(
        ILogger<GetAllPaginatedTransactionsQueryHandler> logger,
        IMapper mapper,
        ITransactionsRepository repository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<GetAllPaginatedTransactionsQuery, PagedResult<GetAllTransactionsDto>>
    {
        public async Task<PagedResult<GetAllTransactionsDto>> Handle(GetAllPaginatedTransactionsQuery request, CancellationToken cancellationToken)
        {
            var filter = new TransactionFilter
            {
                OwnerId = ledgerAuthorizationService.GetOwnerScope(request.OwnerId),
                BusinessRecordId = request.BusinessRecordId,
                GeneralOnly = request.GeneralOnly,
                BusinessCategoryId = request.BusinessCategoryId,
                TransactionTypeId = request.TransactionTypeId,
                TransactionCategoryId = request.TransactionCategoryId,
                TransactionStatusId = request.TransactionStatusId,
                Year = request.Year,
                Month = request.Month,
                SearchPhrase = request.SearchPhrase,
                IncludeInactiveRecords = request.BusinessRecordId != null
            };

            var (data, totalCount) = await repository.GetAllMatchingAsync(filter, request.PageSize, request.PageNumber, request.SortBy, request.SortDirection);

            var resultDto = mapper.Map<IEnumerable<GetAllTransactionsDto>>(data);

            return new PagedResult<GetAllTransactionsDto>(resultDto, totalCount, request.PageSize, request.PageNumber);
        }
    }
}
